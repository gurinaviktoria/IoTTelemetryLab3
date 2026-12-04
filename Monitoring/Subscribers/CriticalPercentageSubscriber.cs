using System;
using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Monitoring.Subscribers;

public class CriticalPercentageSubscriber
{
    public int TotalProcessed { get; private set; }
    public int CriticalCount { get; private set; }

    public double CriticalPercentage => TotalProcessed == 0
        ? 0.0
        : ((double)CriticalCount / TotalProcessed) * 100.0;

    public void OnStatusEvaluated(TelemetryReading reading, SafetyStatus status)
    {
        TotalProcessed++;
        if (status == SafetyStatus.Critical)
        {
            CriticalCount++;
        }
    }
}