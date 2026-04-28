using System;
using System.Collections.Generic;
using System.Text;

namespace Telemetry.Domain.Models
{
    public readonly record struct VehicleTelemetry
    {
        public Guid Id { get; init; }
        public DateTimeOffset Timestamp { get; init; }
        public int EngineRpm { get; init; }
        public double EngineTemperature { get; init; }
        public enum AlertCode
        {
            None,
            LowOilPressure,
            HighEngineTemperature,
            CheckEngine,
            TirePressureLow
        }
    }
}
