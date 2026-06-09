namespace homework3.Models;

public class DepartmentDeleteViewModel
{
    public Department Department { get; set; } = new();
    public int RelatedDevelopersCount { get; set; }
}
