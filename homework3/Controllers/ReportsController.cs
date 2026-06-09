using homework3.Data;
using homework3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace homework3.Controllers;

public class ReportsController : Controller
{
    public IActionResult Index()
    {
        using var context = new AppDbContext();

        var report1 = context.Developers
            .Include(developer => developer.Department)
            .OrderBy(developer => developer.Name)
            .Select(developer => new DeveloperFullReportRow
            {
                Name = developer.Name,
                DepartmentName = developer.Department!.Name,
                Commits = developer.Commits
            })
            .ToList();

        var report2 = context.Developers
            .Include(developer => developer.Department)
            .GroupBy(developer => developer.Department!.Name)
            .Select(group => new DepartmentCountReportRow
            {
                Department = group.Key,
                Count = group.Count()
            })
            .OrderBy(row => row.Department)
            .ToList();

        var report3 = context.Developers
            .Include(developer => developer.Department)
            .GroupBy(developer => developer.Department!.Name)
            .Select(group => new DepartmentAverageReportRow
            {
                Department = group.Key,
                AverageCommits = group.Average(developer => developer.Commits)
            })
            .OrderByDescending(row => row.AverageCommits)
            .ToList();

        var model = new ReportsViewModel
        {
            FullList = report1,
            CountsByDepartment = report2,
            AveragesByDepartment = report3
        };

        return View(model);
    }
}
