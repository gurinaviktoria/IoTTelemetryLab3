
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;
using System;

namespace IoTTelemetryLab.Data;

public static class DeviceSeeder
{
    private static readonly string[] Circuits = { "C1", "C2", "C3" };//¬¿–≤¿Õ“ 4

    public static void SeedDevice(
        AppDbContext context,
        string deviceName,
        int readingCount,
        double minValue,
        double maxValue)
    {
        var device = new Device { Name = deviceName };
        context.Devices.Add(device);
        context.SaveChanges();

        var rawData = TelemetryGenerator.GenerateRawBatch(
            deviceName,
            readingCount,
            minValue,
            maxValue
        );

        var cleaned = TelemetryCleaner.RemoveInvalid(rawData);

        foreach (var reading in cleaned)
        {
            device.Records.Add(new TelemetryRecord
            {
                Value = reading.Value,
                Timestamp = reading.Timestamp,
                DeviceId = device.Id,
                Circuit = Circuits[Random.Shared.Next(Circuits.Length)]//¬¿–≤¿Õ“ 4
            });
        }

        context.SaveChanges();
    }
}
