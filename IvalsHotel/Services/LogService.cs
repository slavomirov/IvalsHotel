using IvalsHotel.Accessors;
using IvalsHotel.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace IvalsHotel.Services;

public class LogService
{
    private readonly LogAccessor _accessor;
    private readonly ILogger<LogService> _logger;

    public LogService(LogAccessor accessor, ILogger<LogService> logger)
    {
        this._accessor = accessor;
        this._logger = logger;
    }

    public async Task LogCreateAsync<T>(T input, string? userId = null)
    {
        try
        {
            Log log = new()
            {
                Type = LogType.Добавяне,
                Description = input!.ToString()!,
                UserId = userId
            };

            await this._accessor.CreateAsync(log);
            _logger.LogInformation("Създаден log запис за добавяне");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при създаване на log запис за добавяне");
            throw;
        }
    }

    public async Task LogDeleteAsync<T>(T input, string? userId = null)
    {
        try
        {
            Log log = new()
            {
                Type = LogType.Изтриване,
                Description = input!.ToString()!,
                UserId = userId
            };

            await this._accessor.CreateAsync(log);
            _logger.LogInformation("Създаден log запис за изтриване");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при създаване на log запис за изтриване");
            throw;
        }
    }

    public async Task LogUpdateAsync<T>(T oldObject, T newObject, string? userId = null)
    {
        try
        {
            var difference = GetDifference(oldObject, newObject);

            Log log = new()
            {
                Type = LogType.Редактиране,
                Description = difference,
                UserId = userId
            };

            await this._accessor.CreateAsync(log);
            _logger.LogInformation("Създаден log запис за редактиране");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при създаване на log запис за редактиране");
            throw;
        }
    }

    public async Task<List<Log>> GetAllAsync() => await _accessor.GetAllAsync();

    private static string GetDifference<T>(T obj1, T obj2)
    {
        string differences = "";

        if (obj1 == null || obj2 == null)
            throw new ArgumentNullException();

        var properties = typeof(T).GetProperties();

        foreach (var prop in properties)
        {
            var value1 = prop.GetValue(obj1);
            var value2 = prop.GetValue(obj2);

            if (!Equals(value1, value2))
            {
                var propName = GetPropertyDisplayName(prop);
                differences += propName + " - ПРЕДИ: " + FormatValue(value1) + " СЛЕД: " + FormatValue(value2) + "<br />";
            }
        }

        return differences;
    }

    private static string GetPropertyDisplayName(System.Reflection.PropertyInfo prop)
    {
        var displayAttr = prop.GetCustomAttributes(typeof(DisplayAttribute), false)
            .FirstOrDefault() as DisplayAttribute;
        return displayAttr?.Name ?? prop.Name;
    }

    private static string FormatValue(object? value)
    {
        if (value == null) return "N/A";

        // Ако е enum, вземи display name-а
        if (value is Enum enumValue)
        {
            var field = enumValue.GetType().GetField(enumValue.ToString());
            var displayAttr = field?.GetCustomAttributes(typeof(DisplayAttribute), false)
                .FirstOrDefault() as DisplayAttribute;
            return displayAttr?.Name ?? enumValue.ToString();
        }

        return value.ToString() ?? "N/A";
    }
}