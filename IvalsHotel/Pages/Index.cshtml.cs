using IvalsHotel.Data.Models;
using IvalsHotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IvalsHotel.Pages;

[Authorize]
public class IndexModel : PageModel
{
    private readonly TireService _tireService;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(TireService tireService, ILogger<IndexModel> logger)
    {
        this._tireService = tireService;
        this._logger = logger;
    }

    [BindProperty(SupportsGet = true)]
    public int? FilterWidth { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? FilterHeight { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? FilterRimSize { get; set; }

    [BindProperty(SupportsGet = true)]
    public TireSeason? FilterSeason { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SearchText { get; set; }

    [BindProperty(SupportsGet = true)]
    public int CurrentPage { get; set; } = 1;

    public int PageSize { get; set; } = 20;
    public int TotalPages { get; set; }

    public List<Tire> Tires { get; set; } = new();
    public List<int> Widths { get; set; } = new();
    public List<int> Heights { get; set; } = new();
    public List<int> RimSizes { get; set; } = new();
    public List<TireSeason> Seasons { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        try
        {
            var allTires = await _tireService.GetAllTiresAsync();

            // Филтриране
            var filteredTires = allTires.AsQueryable();

            if (FilterWidth.HasValue)
                filteredTires = filteredTires.Where(t => t.Width == FilterWidth.Value);

            if (FilterHeight.HasValue)
                filteredTires = filteredTires.Where(t => t.Height == FilterHeight.Value);

            if (FilterRimSize.HasValue)
                filteredTires = filteredTires.Where(t => t.RimSize == FilterRimSize.Value);

            if (FilterSeason.HasValue)
                filteredTires = filteredTires.Where(t => t.Season == FilterSeason.Value);

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filteredTires = filteredTires.Where(t =>
                    (t.Made != null && t.Made.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) ||
                    (t.Model != null && t.Model.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) ||
                    (t.Description != null && t.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                );
            }

            // Пагинация
            var totalCount = filteredTires.Count();
            TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

            if (CurrentPage < 1) CurrentPage = 1;
            if (CurrentPage > TotalPages && TotalPages > 0) CurrentPage = TotalPages;

            Tires = filteredTires
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            // Попълване на филтри (само наличните опции)
            Widths = GetAvailableFilterValues(allTires, t => t.Width,
                FilterHeight, FilterRimSize, (int?)FilterSeason);

            Heights = GetAvailableFilterValues(allTires, t => t.Height,
                FilterWidth, null, FilterRimSize, FilterSeason);

            RimSizes = GetAvailableFilterValues(allTires, t => t.RimSize,
                FilterWidth, FilterHeight, null, FilterSeason);

            Seasons = GetAvailableSeasons(allTires,
                FilterWidth, FilterHeight, FilterRimSize);

            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при зареждане на началната страница");
            ErrorMessage = "Възникна грешка при зареждане на данните. Моля, опитайте отново.";
            return Page();
        }
    }

    private List<int> GetAvailableFilterValues(
        List<Tire> allTires,
        Func<Tire, int> selector,
        int? filterWidth = null,
        int? filterHeight = null,
        int? filterRimSize = null,
        TireSeason? filterSeason = null)
    {
        return allTires
            .Where(t =>
                (!filterWidth.HasValue || t.Width == filterWidth) &&
                (!filterHeight.HasValue || t.Height == filterHeight) &&
                (!filterRimSize.HasValue || t.RimSize == filterRimSize) &&
                (!filterSeason.HasValue || t.Season == filterSeason))
            .Select(selector)
            .Distinct()
            .OrderBy(v => v)
            .ToList();
    }

    private List<TireSeason> GetAvailableSeasons(
        List<Tire> allTires,
        int? filterWidth = null,
        int? filterHeight = null,
        int? filterRimSize = null)
    {
        return allTires
            .Where(t =>
                (!filterWidth.HasValue || t.Width == filterWidth) &&
                (!filterHeight.HasValue || t.Height == filterHeight) &&
                (!filterRimSize.HasValue || t.RimSize == filterRimSize))
            .Select(t => t.Season)
            .Distinct()
            .OrderBy(s => s)
            .ToList();
    }

    public async Task<IActionResult> OnPostDecreaseAvailabilityAsync(int id)
    {
        try
        {
            var result = await _tireService.DecreaseAvailabilityAsync(id);

            if (result)
            {
                SuccessMessage = "Наличността е намалена успешно.";
            }
            else
            {
                ErrorMessage = "Гумата не беше намерена или вече има 0 наличност.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при намаляване на наличност за гума с ID {TireId}", id);
            ErrorMessage = "Възникна грешка при намаляване на наличността. Моля, опитайте отново.";
        }

        return RedirectToPage(new
        {
            FilterWidth,
            FilterHeight,
            FilterRimSize,
            FilterSeason,
            SearchText,
            CurrentPage
        });
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            var result = await _tireService.DeleteTireAsync(id);

            if (result)
            {
                SuccessMessage = "Гумата е изтрита успешно.";
            }
            else
            {
                ErrorMessage = "Гумата не беше намерена.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при изтриване на гума с ID {TireId}", id);
            ErrorMessage = "Възникна грешка при изтриване на гумата. Моля, опитайте отново.";
        }

        return RedirectToPage(new
        {
            FilterWidth,
            FilterHeight,
            FilterRimSize,
            FilterSeason,
            SearchText,
            CurrentPage
        });
    }
}