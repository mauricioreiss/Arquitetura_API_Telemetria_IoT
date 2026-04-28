using System.Threading.Channels;
using Telemetry.Domain.Interface;
using Telemetry.Domain.Models;
using Telemetry.Infrastructure.Persistence;
using Telemetry.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton(Channel.CreateUnbounded<VehicleTelemetry>());

var connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=APITelemetria;Integrated Security=True;TrustServerCertificate=True;";
builder.Services.AddScoped<ITelemetryRepository>(sp => new TelemetryRepository(connectionString));

builder.Services.AddHostedService<TelemetryBatchWorker>();

var host = builder.Build();
host.Run();