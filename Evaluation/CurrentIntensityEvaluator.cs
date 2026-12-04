using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

public class CurrentIntensityEvaluator : ISensorEvaluator
{
    public SafetyStatus Evaluate(double value) => value switch
    {
        < 0.5 or > 15.0 => SafetyStatus.Critical,
        < 1.0 or > 12.0 => SafetyStatus.Warning,
        _ => SafetyStatus.Normal
    };
}