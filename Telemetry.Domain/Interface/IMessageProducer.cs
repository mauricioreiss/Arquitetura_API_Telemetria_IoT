using System;
using System.Collections.Generic;
using System.Text;
using Telemetry.Domain.Models;

namespace Telemetry.Domain.Interface
{
    public interface IMessageProducer
    {
        Task PublishAsync(VehicleTelemetry telemetry, CancellationToken cancellationToken);

    }
}
