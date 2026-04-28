using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text.Json;
using Telemetry.Domain.Interface;
using Telemetry.Domain.Models;

namespace Telemetry.Infrastructure.Messaging
{
    public class RabbitMqProducer : IMessageProducer, IDisposable
    {

        private readonly IConnection _connection;
        private readonly IChannel _rabbitChannel;

        public RabbitMqProducer()
        {
            var factory = new ConnectionFactory { HostName = "localhost" };

            _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
            _rabbitChannel = _connection.CreateChannelAsync().GetAwaiter().GetResult();

            _rabbitChannel.QueueDeclareAsync(queue: "telemetry_queue",
                                             durable: true,
                                             exclusive: false,
                                             autoDelete: false,
                                             arguments: null).GetAwaiter().GetResult();
        }
        public async Task PublishAsync(VehicleTelemetry telemetry, CancellationToken cancellationToken)
        {
            byte[] data = JsonSerializer.SerializeToUtf8Bytes(telemetry);

            await _rabbitChannel.BasicPublishAsync(exchange: string.Empty,
                                                               routingKey: "telemetry_queue",
                                                               body: data,
                                                               cancellationToken: cancellationToken);
        }
        public void Dispose()
        {
            _rabbitChannel?.CloseAsync().GetAwaiter().GetResult();
            _connection?.CloseAsync().GetAwaiter().GetResult();
        }
    }
}
