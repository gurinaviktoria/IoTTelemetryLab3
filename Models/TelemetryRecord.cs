// Models/TelemetryRecord.cs
using System;

namespace IoTTelemetryLab.Models;

public class TelemetryRecord
{
    public int Id { get; set; }
    public double Value { get; set; }
    public DateTime Timestamp { get; set; }
    public string Circuit { get; set; } = string.Empty;//¬¿–≤¿Õ“ 4
    public int DeviceId { get; set; }
    public Device Device { get; set; } = null!;
}