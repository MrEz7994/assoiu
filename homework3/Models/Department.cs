using System.ComponentModel.DataAnnotations;

namespace homework3.Models;

public class Department
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название отдела.")]
    public string Name { get; set; } = string.Empty;

    public ICollection<Developer> Developers { get; set; } = new List<Developer>();
}
