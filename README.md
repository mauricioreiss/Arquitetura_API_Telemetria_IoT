# 🏎️ High-Performance IoT Telemetry Ingestion System

This project demonstrates a production-ready, event-driven architecture designed to handle high-frequency data ingestion from IoT devices (vehicle telemetry). It focuses on **scalability**, **fault tolerance**, and **database write optimization**.

## 🏗️ Architectural Overview

In high-traffic IoT scenarios, a traditional synchronous "API-to-Database" approach creates bottlenecks. This solution implements an asynchronous pipeline to decouple ingestion from processing:

1.  **Ingestion Layer (Minimal API):** A lightweight .NET endpoint designed for low latency. It validates the payload and offloads it to a message broker immediately, returning an `HTTP 202 Accepted`.
2.  **Messaging Layer (RabbitMQ):** Serves as a buffer to handle traffic spikes and ensures system resilience. If the database is under heavy load, messages stay safely queued.
3.  **Processing Layer (Background Worker):** A decoupled service that consumes messages at a controlled rate.
4.  **Write Optimization (Batching Strategy):** Instead of individual inserts, the worker uses `System.Threading.Channels` to buffer telemetry in memory. Data is flushed to **SQL Server** using `SqlBulkCopy` every 2 seconds or 100 records, drastically reducing I/O overhead.

## 🛠️ Technology Stack

* **Runtime:** .NET 8/9 (C#)
* **API Pattern:** Minimal APIs (for reduced memory footprint and high throughput)
* **Messaging:** RabbitMQ (utilizing the latest v7 Async API)
* **Storage:** SQL Server (optimized with Bulk Operations)
* **Concurrency:** `System.Threading.Channels` for thread-safe in-memory buffering
* **Infrastructure:** Docker & Docker Compose

## 🧠 Senior-Level Engineering Decisions

* **Memory Efficiency:** Used `readonly record structs` for telemetry payloads to minimize Garbage Collector (GC) pressure.
* **Non-Blocking I/O:** Fully asynchronous implementation from the API ingestion to the RabbitMQ publishing and Worker consumption.
* **Resilience:** The system is designed to handle transient failures. The message broker ensures that data is not lost even if the processing worker or the database experiences temporary downtime.
* **Bulk Inserter:** Implemented a batching logic that balances **Latency vs. Throughput**. By grouping writes, we reduce the transaction overhead on the SQL Server.

## 🚀 Getting Started (Zero-Friction Setup)

The entire infrastructure is containerized. You can spin up the environment with a single command:

```bash
docker-compose up -d
```

### How to Test

1.  Start the solution in Visual Studio (Ensure both `Telemetry.Api` and `Telemetry.Worker` are set as Startup Projects).
2.  Navigate to Swagger: `http://localhost:5103/swagger`.
3.  Send a POST request to `/api/telemetry` with the sample payload:

```json
{
  "id": "a1b2c3d4-e5f6-7a8b-9c0d-1e2f3a4b5c6d",
  "timestamp": "2026-04-27T19:58:00Z",
  "engineRpm": 7500,
  "engineTemperature": 105.5
}
```

4.  Verify the `202 Accepted` response and check the `VehicleTelemetry` table in SQL Server after the 2-second batch window.

---
**Developed by Mauricio** | *Senior Software Engineer & Cybersecurity Specialist* 🔗 [LinkedIn](SEU_LINK_AQUI) | 💻 [Portfolio](SEU_LINK_AQUI)
