using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

public class BatteryLevelEvaluator : ISensorEvaluator
{
	public SafetyStatus Evaluate(double value) => value switch
	{
		< 10.0 => SafetyStatus.Critical,
		< 25.0 => SafetyStatus.Warning,
		_ => SafetyStatus.Normal
	};
}
