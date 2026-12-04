using System;
using System.Globalization;
using System.Linq;
using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

using var context = new AppDbContext();

while (true)
{

    Console.WriteLine("1 - Перегляд сенсорів та показів");
    Console.WriteLine("2 - Перейменування сенсора (UPDATE)");
    Console.WriteLine("3 - Видалення показів телеметрії (DELETE)");
    Console.WriteLine("4 - Видалення сенсора (DELETE CASCADE)");
    Console.WriteLine("5 - Вивести результати виводу індивідульного завдання(Показати 5 найбільших показів для електричного кола)");
    Console.WriteLine("0 - Вихід");
    Console.Write("\nОберіть операцію: ");

    var choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            ViewReadings(context);
            break;

        case "2":
            RenameDevice(context);
            break;

        case "3":
            DeleteReadings(context);
            break;

        case "4":
            DeleteDevice(context);
            break;

        case "5":
            ShowTopFiveByCircuit(context);
            break;

        case "0":
            Console.WriteLine("Завершення роботи.");
            return;

        default:
            Console.WriteLine("Невідома операція. Оберіть пункт від 0 до 5.");
            break;
    }
}


static void ViewReadings(AppDbContext context)
{
    var devices = context.Devices.OrderBy(d => d.Id).ToList();

    if (devices.Count == 0)
    {
        Console.WriteLine("\nУ базі ще немає жодного сенсора.");
        return;
    }

    Console.WriteLine("\n Сенсори в базі даних ");

    foreach (var device in devices)
    {
        var count = context.Records.Count(r => r.DeviceId == device.Id);
        Console.WriteLine($"  [{device.Id}] {device.Name} (показів: {count})");
    }

    while (true)
    {
        Console.Write("\nВведіть Id сенсора (порожній рядок - повернення в меню): ");
        var input = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(input))
            break;

        if (!int.TryParse(input, out var id))
        {
            Console.WriteLine("  Потрібно ввести число - Id зі списку вище.");
            continue;
        }

        var selected = context.Devices.FirstOrDefault(d => d.Id == id);

        if (selected is null)
        {
            Console.WriteLine($"  Сенсора з Id={id} у базі немає.");
            continue;
        }

        var readings = context.Records
            .Where(r => r.DeviceId == selected.Id)
            .OrderBy(r => r.Timestamp)
            .ToList();

        Console.WriteLine($"\n Покази сенсора '{selected.Name}' ");

        if (readings.Count == 0)
        {
            Console.WriteLine("  Показів немає.");
        }
        else
        {
            for (var i = 0; i < readings.Count; i++)
            {
                var r = readings[i];
                Console.WriteLine(
                    $"  {i + 1,3}. {r.Timestamp:yyyy-MM-dd HH:mm:ss}  {r.Value,8:F2}");
            }
        }

        Console.WriteLine($"Усього показів: {readings.Count}");
    }
}

static void RenameDevice(AppDbContext context)
{
    const int MaxNameLength = 100;

    while (true)
    {
        var devices = context.Devices.OrderBy(d => d.Id).ToList();

        if (devices.Count == 0)
        {
            Console.WriteLine("\nУ базі ще немає жодного сенсора.");
            return;
        }

        Console.WriteLine("\n Сенсори в базі даних ");

        foreach (var d in devices)
        {
            Console.WriteLine($"  [{d.Id}] {d.Name}");
        }

        Console.Write("\nВведіть Id сенсора для перейменування (порожній рядок - повернення): ");
        var idInput = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(idInput))
            break;

        if (!int.TryParse(idInput, out var id))
        {
            Console.WriteLine("  Потрібно ввести число - Id зі списку вище.");
            continue;
        }

        var device = context.Devices.FirstOrDefault(d => d.Id == id);

        if (device is null)
        {
            Console.WriteLine($"  Сенсора з Id={id} у базі немає.");
            continue;
        }

        Console.WriteLine($"  Поточна назва: '{device.Name}'");
        Console.Write("  Нова назва (порожній рядок - скасувати): ");

        var newName = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(newName))
        {
            Console.WriteLine("  Перейменування скасовано.");
            continue;
        }

        if (newName.Length > MaxNameLength)
        {
            Console.WriteLine($"  Назва задовга: максимум {MaxNameLength} символів.");
            continue;
        }

        if (newName == device.Name)
        {
            Console.WriteLine("  Нова назва збігається з поточною, змін немає.");
            continue;
        }

        var nameTaken = context.Devices.Any(
            d => d.Name == newName && d.Id != id);

        if (nameTaken)
        {
            Console.WriteLine($"  Сенсор з назвою '{newName}' уже існує.");
            continue;
        }

        var oldName = device.Name;

        device.Name = newName;
        context.SaveChanges();

        Console.WriteLine($"  Готово: '{oldName}' -> '{device.Name}'");
    }
}

static void DeleteReadings(AppDbContext context)
{
    while (true)
    {
        var devices = context.Devices.OrderBy(d => d.Id).ToList();

        if (devices.Count == 0)
        {
            Console.WriteLine("\nУ базі немає жодного сенсора.");
            return;
        }

        Console.WriteLine("\n Сенсори в базі даних ");

        foreach (var d in devices)
        {
            var count = context.Records.Count(r => r.DeviceId == d.Id);
            Console.WriteLine($"  [{d.Id}] {d.Name} (показів: {count})");
        }

        Console.Write("\nId сенсора (0 - усі сенсори, порожній рядок - повернення): ");
        var scopeInput = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(scopeInput))
            break;

        if (!int.TryParse(scopeInput, out var scopeId))
        {
            Console.WriteLine("  Потрібно ввести число.");
            continue;
        }

        IQueryable<TelemetryRecord> query = context.Records;
        string scopeTitle = "усіх сенсорів";

        if (scopeId != 0)
        {
            var selected = devices.FirstOrDefault(d => d.Id == scopeId);

            if (selected is null)
            {
                Console.WriteLine($"  Сенсора з Id={scopeId} у базі немає.");
                continue;
            }

            query = query.Where(r => r.DeviceId == scopeId);
            scopeTitle = $"сенсора '{selected.Name}'";
        }

        Console.WriteLine("\nУмова видалення показів:");
        Console.WriteLine("  1 - значення нижче порога");
        Console.WriteLine("  2 - значення вище порога");
        Console.WriteLine("  3 - значення в діапазоні [від; до]");
        Console.WriteLine("  4 - покази, зафіксовані раніше за вказану дату");
        Console.Write("Оберіть умову (1-4): ");

        var choice = Console.ReadLine()?.Trim();
        string conditionTitle;

        switch (choice)
        {
            case "1":
                if (!TryReadDouble("  Поріг (видалити покази < поріг): ", out var below))
                    continue;

                query = query.Where(r => r.Value < below);
                conditionTitle = $"значення < {below.ToString(CultureInfo.InvariantCulture)}";
                break;

            case "2":
                if (!TryReadDouble("  Поріг (видалити покази > поріг): ", out var above))
                    continue;

                query = query.Where(r => r.Value > above);
                conditionTitle = $"значення > {above.ToString(CultureInfo.InvariantCulture)}";
                break;

            case "3":
                if (!TryReadDouble("  Нижня межа діапазону: ", out var min))
                    continue;

                if (!TryReadDouble("  Верхня межа діапазону: ", out var max))
                    continue;

                if (min > max)
                {
                    Console.WriteLine("  Нижня межа не може бути більшою за верхню.");
                    continue;
                }

                query = query.Where(r => r.Value >= min && r.Value <= max);
                conditionTitle = $"значення від {min.ToString(CultureInfo.InvariantCulture)} до {max.ToString(CultureInfo.InvariantCulture)}";
                break;

            case "4":
                if (!TryReadDate("  Дата (yyyy-MM-dd або yyyy-MM-dd HH:mm, UTC): ", out var before))
                    continue;

                query = query.Where(r => r.Timestamp < before);
                conditionTitle = $"зафіксовані раніше {before:yyyy-MM-dd HH:mm}";
                break;

            default:
                Console.WriteLine("  Невідома умова.");
                continue;
        }

        var matchCount = query.Count();

        if (matchCount == 0)
        {
            Console.WriteLine("\n  Покази за цією умовою не знайдено.");
            continue;
        }

        Console.WriteLine(
            $"\n  Знайдено показів: {matchCount} ({scopeTitle}; {conditionTitle})");

        var preview = query.OrderBy(r => r.Timestamp).Take(5).ToList();

        foreach (var r in preview)
        {
            Console.WriteLine(
                $"    Id={r.Id}, сенсор={r.DeviceId}, {r.Timestamp:yyyy-MM-dd HH:mm:ss}, значення={r.Value:F2}");
        }

        if (matchCount > preview.Count)
            Console.WriteLine($"    ... та ще {matchCount - preview.Count}");

        Console.Write($"\n  Видалити {matchCount} показів? (y/n): ");
        var confirm = Console.ReadLine()?.Trim().ToLowerInvariant();

        if (confirm != "y")
        {
            Console.WriteLine("  Видалення скасовано.");
            continue;
        }

        var totalBefore = context.Records.Count();

        var toDelete = query.ToList();
        context.Records.RemoveRange(toDelete);
        context.SaveChanges();

        var totalAfter = context.Records.Count();
        var stillMatching = query.Count();

        Console.WriteLine($"\n  Видалено показів: {totalBefore - totalAfter}.");
        Console.WriteLine($"  Усього показів у базі: було {totalBefore}, стало {totalAfter}.");
        Console.WriteLine($"  Показів, що ще підпадають під умову: {stillMatching}.");
    }
}

static void DeleteDevice(AppDbContext context)
{
    while (true)
    {
        var devices = context.Devices.OrderBy(d => d.Id).ToList();

        if (devices.Count == 0)
        {
            Console.WriteLine("\nУ базі немає жодного сенсора.");
            return;
        }

        Console.WriteLine("\n=== Сенсори в базі даних ===");

        foreach (var d in devices)
        {
            var count = context.Records.Count(r => r.DeviceId == d.Id);
            Console.WriteLine($"  [{d.Id}] {d.Name} (показів: {count})");
        }

        Console.Write("\nВведіть Id сенсора для видалення (порожній рядок - повернення): ");
        var idInput = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(idInput))
            break;

        if (!int.TryParse(idInput, out var id))
        {
            Console.WriteLine("  Потрібно ввести число - Id зі списку вище.");
            continue;
        }

        var device = context.Devices.FirstOrDefault(d => d.Id == id);

        if (device is null)
        {
            Console.WriteLine($"  Сенсора з Id={id} у базі немає.");
            continue;
        }

        var recordsCount = context.Records.Count(r => r.DeviceId == id);

        Console.WriteLine(
            $"  Буде видалено сенсор '{device.Name}' та {recordsCount} пов'язаних показів.");

        Console.Write("  Підтвердити видалення? (y/n): ");

        var confirm = Console.ReadLine()?.Trim().ToLowerInvariant();

        if (confirm != "y")
        {
            Console.WriteLine("  Видалення скасовано.");
            continue;
        }

        var totalBefore = context.Records.Count();
        var deviceName = device.Name;

        context.Devices.Remove(device);
        context.SaveChanges();

        var totalAfter = context.Records.Count();
        var ownRecordsLeft = context.Records.Count(r => r.DeviceId == id);

        var orphans = context.Records.Count(
            r => !context.Devices.Any(d => d.Id == r.DeviceId));

        Console.WriteLine($"\n  Сенсор '{deviceName}' видалено.");
        Console.WriteLine(
            $"  Усього показів у базі: було {totalBefore}, стало {totalAfter} (видалено {totalBefore - totalAfter}).");

        Console.WriteLine($"  Показів видаленого сенсора лишилось: {ownRecordsLeft}.");
        Console.WriteLine($"  Записів без батьківського сенсора (сиріт): {orphans}.");

        if (ownRecordsLeft == 0 && orphans == 0)
            Console.WriteLine("  Цілісність бази збережено.");
        else
            Console.WriteLine("  УВАГА: виявлено порушення цілісності!");
    }
}

static void ShowTopFiveByCircuit(AppDbContext context)
{
    Console.Write("Введіть назву кола (C1, C2 або C3): ");
    var circuit = Console.ReadLine()?.Trim().ToUpperInvariant();

    if (circuit != "C1" && circuit != "C2" && circuit != "C3")
    {
        Console.WriteLine("Помилка: введіть C1, C2 або C3.");
        return;
    }

    var readings = context.Records
        .Where(r => r.Circuit == circuit)
        .OrderByDescending(r => r.Value)
        .Take(5)
        .ToList();

    Console.WriteLine($"\n=== 5 найбільших показів для кола {circuit} ===");

    if (readings.Count == 0)
    {
        Console.WriteLine("Для цього кола немає даних.");
        return;
    }

    foreach (var reading in readings)
    {
        Console.WriteLine(
            $"Значення: {reading.Value:F2} А | Дата: {reading.Timestamp}"
        );
    }
}

static bool TryReadDouble(string prompt, out double value)
{
    Console.Write(prompt);

    var text = Console.ReadLine()?.Trim().Replace(',', '.');

    if (!double.TryParse(
        text,
        NumberStyles.Float,
        CultureInfo.InvariantCulture,
        out value) || !double.IsFinite(value))
    {
        Console.WriteLine("  Потрібно ввести скінченне число (наприклад, 25.5).");
        return false;
    }

    return true;
}

static bool TryReadDate(string prompt, out DateTime value)
{
    Console.Write(prompt);

    var text = Console.ReadLine()?.Trim();
    string[] formats = { "yyyy-MM-dd HH:mm", "yyyy-MM-dd" };

    if (!DateTime.TryParseExact(
        text,
        formats,
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out value))
    {
        Console.WriteLine("  Невірний формат дати. Приклад: 2026-10-19 14:30");
        return false;
    }

    return true;
}

