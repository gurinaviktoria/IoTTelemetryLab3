using System;
using System.Collections.Generic;
using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

public class SensorEvaluatorRegistry
{
    private readonly Dictionary<SensorType, ISensorEvaluator> _evaluators = new();

    public void Register(SensorType type, ISensorEvaluator evaluator)
    {
        _evaluators[type] = evaluator;
    }

    public void Register(SensorType type, Func<double, SafetyStatus> evaluatorFunc)
    {
        _evaluators[type] = new FuncEvaluatorAdapter(evaluatorFunc);
    }

    public SafetyStatus Evaluate(SensorType type, double value)
    {
        if (!_evaluators.TryGetValue(type, out var evaluator))
        {
            throw new InvalidOperationException($"Немає зареєстрованого оцінювача для типу {type}");
        }

        return evaluator.Evaluate(value);
    }

    private class FuncEvaluatorAdapter : ISensorEvaluator
    {
        private readonly Func<double, SafetyStatus> _func;
        public FuncEvaluatorAdapter(Func<double, SafetyStatus> func) => _func = func;
        public SafetyStatus Evaluate(double value) => _func(value);
    }
}