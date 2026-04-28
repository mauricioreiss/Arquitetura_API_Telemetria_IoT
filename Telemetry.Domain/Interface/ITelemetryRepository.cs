using System;
using System.Collections.Generic;
using System.Text;

namespace Telemetry.Domain.Interface
{
    public interface ITelemetryRepository
    {
        Task InsertBatchAsync(IEnumerable<Models.VehicleTelemetry> telemetryBatch, CancellationToken cancellationToken);
    }
}
