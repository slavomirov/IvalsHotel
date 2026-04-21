using System.ComponentModel.DataAnnotations;

namespace IvalsHotel.Data.Models;

public class Log
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Тип")]
    public LogType Type { get; set; }

    [Required]
    [Display(Name = "Описание")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Дата")]
    public DateTime Date { get; set; } = DateTime.Now;

    [Display(Name = "Потребител")]
    public string? UserId { get; set; }
}

public enum LogType
{
    [Display(Name = "Добавяне")]
    Добавяне = 0,

    [Display(Name = "Редактиране")]
    Редактиране = 1,

    [Display(Name = "Изтриване")]
    Изтриване = 2
}