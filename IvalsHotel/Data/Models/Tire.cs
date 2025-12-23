using System.ComponentModel.DataAnnotations;

namespace IvalsHotel.Data.Models;

public class Tire
{
    public int Id { get; set; }

    [Display(Name = "Марка")]
    public string? Made { get; set; }

    [Display(Name = "Модел")]
    public string? Model { get; set; }

    [Required]
    [Range(1, 500, ErrorMessage = "Широчината трябва да е между 1 и 500 mm")]
    [Display(Name = "Широчина")]
    public int Width { get; set; }

    [Required]
    [Range(1, 100, ErrorMessage = "Височината трябва да е между 1 и 100")]
    [Display(Name = "Височина")]
    public int Height { get; set; }

    [Required]
    [Range(10, 30, ErrorMessage = "Цолажът трябва да е между 10 и 30")]
    [Display(Name = "Цолаж")]
    public int RimSize { get; set; }

    [Required]
    [Display(Name = "Сезон")]
    public TireSeason Season { get; set; }

    [Display(Name = "ДОТ")]
    [Range(2000, 2030, ErrorMessage = "Годината трябва да е между 2000 и 2030")]
    public int? YearOfProduction { get; set; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Наличността не може да е отрицателна")]
    [Display(Name = "Наличност")]
    public int Available { get; set; }

    [Display(Name = "Описание")]
    [StringLength(500, ErrorMessage = "Описанието не може да е по-дълго от 500 символа")]
    public string? Description { get; set; }

    public override string ToString()
    {
        return $"Марка: {Made}, Модел: {Model}, Широчина: {Width}, Височина: {Height}, Цолаж: {RimSize}, Сезон: {Season.GetDisplayName()}, ДОТ: {YearOfProduction}, Наличност: {Available}, Описание: {Description}";
    }
}

public enum TireSeason
{
    [Display(Name = "Зимни")]
    Зимни = 0,

    [Display(Name = "Летни")]
    Летни = 1,

    [Display(Name = "Всесезонни")]
    Всесезонни = 2,

    [Display(Name = "Бус")]
    Бус = 3
}

public static class TireSeasonExtensions
{
    public static string GetDisplayName(this TireSeason season)
    {
        var field = season.GetType().GetField(season.ToString());
        var attribute = field?.GetCustomAttributes(typeof(DisplayAttribute), false)
            .FirstOrDefault() as DisplayAttribute;
        return attribute?.Name ?? season.ToString();
    }
}