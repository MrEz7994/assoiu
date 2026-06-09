namespace homework3.Models;

public class ReportsViewModel
{
    public List<DeveloperFullReportRow> FullList { get; set; } = [];
    public List<DepartmentCountReportRow> CountsByDepartment { get; set; } = [];
    public List<DepartmentAverageReportRow> AveragesByDepartment { get; set; } = [];
}
