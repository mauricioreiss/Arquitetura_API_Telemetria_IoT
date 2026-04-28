using System;
using System.Collections.Generic;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Threading.Channels;
using Telemetry.Domain.Interface;
using Telemetry.Domain.Models;

namespace Telemetry.Worker
{
    public class TelemetryBatchWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly Channel<VehicleTelemetry> _channel;
        private readonly int _batchSize = 5000; 
        private readonly TimeSpan _maxDelay = TimeSpan.FromSeconds(2);

        public TelemetryBatchWorker(IServiceScopeFactory ScopeFactory, Channel<VehicleTelemetry> channel)
        {
           _scopeFactory = ScopeFactory;

           _channel = channel;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            var factory = new ConnectionFactory { HostName = "localhost" };

            var connection = await factory.CreateConnectionAsync();
            var rabbitChannel = await connection.CreateChannelAsync();

            await rabbitChannel.QueueDeclareAsync(queue: "telemetry_queue", durable: true, exclusive: false, autoDelete: false, arguments: null);

            var consumer = new AsyncEventingBasicConsumer(rabbitChannel);

            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();

                var telemetry = System.Text.Json.JsonSerializer.Deserialize<VehicleTelemetry>(body);

                _channel.Writer.TryWrite(telemetry);

                await Task.CompletedTask;
            };

            await rabbitChannel.BasicConsumeAsync(queue: "telemetry_queue",
                                                  autoAck: true,
                                                  consumer: consumer);


            var batch = new List<VehicleTelemetry>(_batchSize);

            while (!stoppingToken.IsCancellationRequested)
            {
                while (batch.Count < _batchSize && _channel.Reader.TryRead(out var telemetry))
                {
                    batch.Add(telemetry);
                }


                if (batch.Count >= _batchSize)
                {
                    await ProcessBatch(batch, stoppingToken);
                    continue;
                }

                using var cts = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
                cts.CancelAfter(_maxDelay);

                try
                {
                    if (await _channel.Reader.WaitToReadAsync(cts.Token))
                    {
                        continue;
                    }
                }
                catch (OperationCanceledException) when (cts.IsCancellationRequested && !stoppingToken.IsCancellationRequested)
                {
                    if (batch.Any())
                    {
                        await ProcessBatch(batch, stoppingToken);
                    }
                }
            }
        }

        private async Task ProcessBatch(List<VehicleTelemetry> batch, CancellationToken stoppingToken)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var repo = scope.ServiceProvider.GetRequiredService<ITelemetryRepository>();
                await repo.InsertBatchAsync(batch.ToList(), stoppingToken); 
            }
            batch.Clear();
        }
    }
}
