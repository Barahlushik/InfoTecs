using System.Globalization;
using InfoTecs.Models;
using InfoTecs.Validator.Exceptions;

namespace InfoTecs.Validator;

public class CsvValidator
{
    private const int MaxRows = 10_000;

    private static readonly DateTime MinAllowedDate =
        new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public List<ParsedRow> ValidateAndParse(Stream stream)
    {
        var rows = new List<ParsedRow>();
        var now = DateTime.UtcNow;

        using var reader = new StreamReader(stream, leaveOpen: true);

        var header = reader.ReadLine();
        if (header != "Date;ExecutionTime;Value")
            throw new CsvValidationException("Неверный формат заголовка CSV.");

        int lineNumber = 1;

        while (!reader.EndOfStream)
        {
            lineNumber++;
            var line = reader.ReadLine();

            if (string.IsNullOrWhiteSpace(line))
                throw new CsvValidationException($"Строка {lineNumber}: пустая строка.");

            var parts = line.Split(';');

            if (parts.Length != 3 || parts.Any(string.IsNullOrWhiteSpace))
                throw new CsvValidationException($"Строка {lineNumber}: некорректная структура данных.");

            if (!TryParseDate(parts[0], now, out var date))
                throw new CsvValidationException($"Строка {lineNumber}: некорректная дата.");

            if (!TryParseNonNegativeDouble(parts[1], out var executionTime))
                throw new CsvValidationException($"Строка {lineNumber}: некорректный ExecutionTime.");

            if (!TryParseNonNegativeDouble(parts[2], out var value))
                throw new CsvValidationException($"Строка {lineNumber}: некорректный Value.");

            rows.Add(new ParsedRow
            {
                Date = date,
                ExecutionTime = executionTime,
                Value = value
            });

            if (rows.Count > MaxRows)
                throw new CsvValidationException("Количество строк не может превышать 10000.");
        }

        if (rows.Count == 0)
            throw new CsvValidationException("Файл не содержит данных.");

        return rows;
    }

    private bool TryParseDate(string input, DateTime now, out DateTime date)
    {
        if (!DateTime.TryParse(
                input,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out date))
            return false;

        return date >= MinAllowedDate && date <= now;
    }

    private bool TryParseNonNegativeDouble(string input, out double value)
    {
        return double.TryParse(
                   input,
                   NumberStyles.Float,
                   CultureInfo.InvariantCulture,
                   out value)
               && value >= 0;
    }
}