using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Telemetry.Domain.Interface;
using Telemetry.Domain.Models;

namespace Telemetry.Infrastructure.Persistence
{
    public class TelemetryRepository : ITelemetryRepository
    {
        private readonly string _connectionString;
        public TelemetryRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task InsertBatchAsync(IEnumerable<VehicleTelemetry> telemetryBatch, CancellationToken cancellationToken)
        {
            using var table = new DataTable();
            table.Columns.Add("Id", typeof(Guid));
            table.Columns.Add("Timestamp", typeof(DateTimeOffset));
            table.Columns.Add("EngineRpm", typeof(int));
            table.Columns.Add("EngineTemperature", typeof(double));
            
            foreach (var item in telemetryBatch)
            {
                table.Rows.Add(item.Id, item.Timestamp, item.EngineRpm, item.EngineTemperature);
            }

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            using var bulkCopy = new SqlBulkCopy(connection)
            {
                DestinationTableName = "VehicleTelemetry",
                BatchSize = 5000
            };

            bulkCopy.ColumnMappings.Add("Id", "Id");
            bulkCopy.ColumnMappings.Add("Timestamp", "Timestamp");
            bulkCopy.ColumnMappings.Add("EngineRpm", "EngineRpm");
            bulkCopy.ColumnMappings.Add("EngineTemperature", "EngineTemperature");

            await bulkCopy.WriteToServerAsync(table, cancellationToken);
        }
    }
}
