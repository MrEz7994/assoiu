using System.ComponentModel.DataAnnotations;

namespace homework3.Models;

public class Developer
{
    public int Id { get; set; }

    [Display(Name = "Отдел")]
    [Required(ErrorMessage = "Выберите отдел.")]
    public int DepartmentId { get; set; }

    public Department? Department { get; set; }

    [Required(ErrorMessage = "Введите имя разработчика.")]
    [Display(Name = "Имя")]
    public string Name { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Количество коммитов не может быть отрицательным.")]
    [Display(Name = "Количество коммитов")]
    public int Commits { get; set; }
}
