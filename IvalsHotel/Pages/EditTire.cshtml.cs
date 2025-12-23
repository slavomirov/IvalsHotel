using IvalsHotel.Data.Models;
using IvalsHotel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace IvalsHotel.Pages;

[Authorize]
public class EditTireModel : PageModel
{
    private readonly TireService _tireService;
    private readonly ILogger<EditTireModel> _logger;

    public EditTireModel(TireService tireService, ILogger<EditTireModel> logger)
    {
        _tireService = tireService;
        _logger = logger;
    }

    [BindProperty]
    public InputModel? Input { get; set; }

    public class InputModel
    {
        public int Id { get; set; }

        [Display(Name = "Марка")]
        [StringLength(100, ErrorMessage = "Марката не може да е по-дълга от 100 символа")]
        public string? Made { get; set; }

        [Display(Name = "Модел")]
        [StringLength(100, ErrorMessage = "Моделът не може да е по-дълъг от 100 символа")]
        public string? Model { get; set; }

        [Required(ErrorMessage = "Широчината е задължителна")]
        [Range(1, 500, ErrorMessage = "Широчината трябва да е между 1 и 500 mm")]
        [Display(Name = "Широчина")]
        public int Width { get; set; }

        [Required(ErrorMessage = "Височината е задължителна")]
        [Range(1, 100, ErrorMessage = "Височината трябва да е между 1 и 100")]
        [Display(Name = "Височина")]
        public int Height { get; set; }

        [Required(ErrorMessage = "Цолажът е задължителен")]
        [Range(10, 30, ErrorMessage = "Цолажът трябва да е между 10 и 30")]
        [Display(Name = "Цолаж")]
        public int RimSize { get; set; }

        [Required(ErrorMessage = "Сезонът е задължителен")]
        [Display(Name = "Сезон")]
        public TireSeason Season { get; set; }

        [Display(Name = "ДОТ")]
        [Range(2000, 2030, ErrorMessage = "Годината трябва да е между 2000 и 2030")]
        public int? YearOfProduction { get; set; }

        [Required(ErrorMessage = "Наличността е задължителна")]
        [Range(0, int.MaxValue, ErrorMessage = "Наличността не може да е отрицателна")]
        [Display(Name = "Наличност")]
        public int Available { get; set; }

        [Display(Name = "Описание")]
        [StringLength(500, ErrorMessage = "Описанието не може да е по-дълго от 500 символа")]
        public string? Description { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            var tire = await _tireService.GetTireAsync(id);

            if (tire == null)
            {
                TempData["ErrorMessage"] = "Гумата не беше намерена.";
                return RedirectToPage("/Index");
            }

            Input = new InputModel
            {
                Id = tire.Id,
                Made = tire.Made,
                Model = tire.Model,
                Width = tire.Width,
                Height = tire.Height,
                RimSize = tire.RimSize,
                Season = tire.Season,
                YearOfProduction = tire.YearOfProduction,
                Available = tire.Available,
                Description = tire.Description
            };

            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при зареждане на гума с ID {TireId}", id);
            TempData["ErrorMessage"] = "Възникна грешка при зареждане на данните.";
            return RedirectToPage("/Index");
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid || Input == null)
        {
            return Page();
        }

        try
        {
            // Допълнителна валидация за година в бъдещето
            if (Input.YearOfProduction.HasValue && Input.YearOfProduction.Value > DateTime.Now.Year)
            {
                ModelState.AddModelError("Input.YearOfProduction", "Годината на производство не може да е в бъдещето");
                return Page();
            }

            var tire = new Tire
            {
                Id = Input.Id,
                Made = Input.Made,
                Model = Input.Model,
                Width = Input.Width,
                Height = Input.Height,
                RimSize = Input.RimSize,
                Season = Input.Season,
                YearOfProduction = Input.YearOfProduction,
                Available = Input.Available,
                Description = Input.Description
            };

            var result = await _tireService.UpdateTireAsync(tire);

            if (result)
            {
                TempData["SuccessMessage"] = Input.Available <= 0
                    ? "Гумата е изтрита автоматично поради нулева наличност."
                    : "Гумата е редактирана успешно!";
            }
            else
            {
                TempData["ErrorMessage"] = "Гумата не беше намерена.";
            }

            return RedirectToPage("/Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Грешка при редакция на гума с ID {TireId}", Input.Id);
            ModelState.AddModelError(string.Empty, "Възникна грешка при редакция на гумата. Моля, опитайте отново.");
            return Page();
        }
    }
}