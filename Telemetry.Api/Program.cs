using Microsoft.AspNetCore.Mvc;
using Telemetry.Domain.Interface;
using Telemetry.Domain.Models;
using Telemetry.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IMessageProducer, RabbitMqProducer>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapPost("/api/telemetry", async ([FromBody] VehicleTelemetry payload, IMessageProducer producer, CancellationToken ct) =>
{
    if (payload.Id == Guid.Empty)
        return Results.BadRequest("Invalid telemetry data: Id is missing.");

    await producer.PublishAsync(payload, ct);

    return Results.Accepted();
})
.WithName("IngestVehicleTelemetry") 
.WithOpenApi() 
.WithDescription("Endpoint de alta vazão para ingestão de dados IoT. Envia para o RabbitMQ.");

app.Run();