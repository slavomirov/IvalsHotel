using IvalsHotel.Accessors;
using IvalsHotel.Data.Models;

namespace IvalsHotel.Services;

public class TireService
{
    private readonly TireAccessor _tireAccessor;
    private readonly LogService _logService;
    private readonly ILogger<TireService> _logger;

    public TireService(TireAccessor tireAccessor, LogService logService, ILogger<TireService> logger)
    {
        _tireAccessor = tireAccessor;
        _logService = logService;
        _logger = logger;
    }

    public async Task<(List<Tire> tires, int totalCount)> GetTiresAsync(int page = 1, int pageSize = 20)
    {
        try
        {
            var allTires = await _tireAccessor.GetAllAsync();
            var totalCount = allTires.Count;
            var tires = allTires
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (tires, totalCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при зареждане на гумите");
            throw;
        }
    }

    public async Task<List<Tire>> GetAllTiresAsync()
    {
        try
        {
            return await _tireAccessor.GetAllAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при зареждане на всички гуми");
            throw;
        }
    }

    public async Task<Tire?> GetTireAsync(int id)
    {
        try
        {
            return await _tireAccessor.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при зареждане на гума с ID {TireId}", id);
            throw;
        }
    }

    public async Task<bool> AddTireAsync(Tire tire)
    {
        if (tire == null) throw new ArgumentNullException(nameof(tire));

        try
        {
            // Валидация на годината на производство
            if (tire.YearOfProduction.HasValue && tire.YearOfProduction.Value > DateTime.Now.Year)
            {
                throw new InvalidOperationException("Годината на производство не може да е в бъдещето");
            }

            await _logService.LogCreateAsync(tire);
            await _tireAccessor.AddAsync(tire);

            _logger.LogInformation("Добавена гума: {TireInfo}", tire.ToString());
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при добавяне на гума");
            throw;
        }
    }

    public async Task<bool> UpdateTireAsync(Tire tire)
    {
        try
        {
            var oldTire = await _tireAccessor.GetByIdDetachedAsync(tire.Id);

            if (oldTire == null)
            {
                _logger.LogWarning("Опит за редакция на несъществуваща гума с ID {TireId}", tire.Id);
                return false;
            }

            // Валидация на годината на производство
            if (tire.YearOfProduction.HasValue && tire.YearOfProduction.Value > DateTime.Now.Year)
            {
                throw new InvalidOperationException("Годината на производство не може да е в бъдещето");
            }

            if (tire.Available <= 0)
            {
                await _tireAccessor.DeleteAsync(tire.Id);
                await _logService.LogDeleteAsync(oldTire);
                _logger.LogInformation("Автоматично изтрита гума с ID {TireId} поради нулева наличност", tire.Id);
            }
            else
            {
                await _tireAccessor.UpdateAsync(tire);
                await _logService.LogUpdateAsync(oldTire, tire);
                _logger.LogInformation("Редактирана гума с ID {TireId}", tire.Id);
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при редакция на гума с ID {TireId}", tire.Id);
            throw;
        }
    }

    public async Task<bool> DeleteTireAsync(int id)
    {
        try
        {
            var tire = await _tireAccessor.GetByIdAsync(id);

            if (tire == null)
            {
                _logger.LogWarning("Опит за изтриване на несъществуваща гума с ID {TireId}", id);
                return false;
            }

            await _logService.LogDeleteAsync(tire);
            await _tireAccessor.DeleteAsync(id);

            _logger.LogInformation("Изтрита гума с ID {TireId}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при изтриване на гума с ID {TireId}", id);
            throw;
        }
    }

    public async Task<bool> DecreaseAvailabilityAsync(int id)
    {
        try
        {
            var tire = await _tireAccessor.GetByIdAsync(id);

            if (tire == null)
            {
                _logger.LogWarning("Опит за намаляване на наличност на несъществуваща гума с ID {TireId}", id);
                return false;
            }

            if (tire.Available <= 0)
            {
                _logger.LogWarning("Опит за намаляване на наличност на гума с ID {TireId}, която вече има 0 наличност", id);
                return false;
            }

            tire.Available -= 1;
            await UpdateTireAsync(tire);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при намаляване на наличност на гума с ID {TireId}", id);
            throw;
        }
    }
}