using homework3.Models;

namespace homework3.Data;

public static class DbInitializer
{
    public static void Initialize()
    {
        using var context = new AppDbContext();
        context.Database.EnsureCreated();

        if (context.Departments.Any() || context.Developers.Any())
        {
            return;
        }

        var departments = new List<Department>
        {
            new() { Name = "Backend" },
            new() { Name = "Frontend" },
            new() { Name = "QA" },
            new() { Name = "DevOps" },
            new() { Name = "Analytics" },
            new() { Name = "Mobile" },
            new() { Name = "Design" }
        };

        context.Departments.AddRange(departments);
        context.SaveChanges();

        var departmentIds = context.Departments
            .OrderBy(department => department.Id)
            .ToDictionary(department => department.Name, department => department.Id);

        var developers = new List<Developer>
        {
            new() { DepartmentId = departmentIds["Backend"], Name = "Ivan Petrov", Commits = 128 },
            new() { DepartmentId = departmentIds["Backend"], Name = "Anna Smirnova", Commits = 142 },
            new() { DepartmentId = departmentIds["Backend"], Name = "Maksim Orlov", Commits = 119 },
            new() { DepartmentId = departmentIds["Frontend"], Name = "Elena Volkova", Commits = 98 },
            new() { DepartmentId = departmentIds["Frontend"], Name = "Dmitry Fedorov", Commits = 111 },
            new() { DepartmentId = departmentIds["Frontend"], Name = "Kirill Sokolov", Commits = 87 },
            new() { DepartmentId = departmentIds["QA"], Name = "Olga Morozova", Commits = 76 },
            new() { DepartmentId = departmentIds["QA"], Name = "Nikita Pavlov", Commits = 84 },
            new() { DepartmentId = departmentIds["QA"], Name = "Maria Belova", Commits = 91 },
            new() { DepartmentId = departmentIds["DevOps"], Name = "Artem Kozlov", Commits = 133 },
            new() { DepartmentId = departmentIds["DevOps"], Name = "Sofia Egorova", Commits = 127 },
            new() { DepartmentId = departmentIds["DevOps"], Name = "Roman Lebedev", Commits = 140 },
            new() { DepartmentId = departmentIds["Analytics"], Name = "Polina Ivanova", Commits = 69 },
            new() { DepartmentId = departmentIds["Analytics"], Name = "Denis Zaitsev", Commits = 74 },
            new() { DepartmentId = departmentIds["Analytics"], Name = "Yulia Medvedeva", Commits = 81 },
            new() { DepartmentId = departmentIds["Mobile"], Name = "Ilya Popov", Commits = 95 },
            new() { DepartmentId = departmentIds["Mobile"], Name = "Vera Mikhailova", Commits = 102 },
            new() { DepartmentId = departmentIds["Mobile"], Name = "Timur Andreev", Commits = 89 },
            new() { DepartmentId = departmentIds["Design"], Name = "Alina Karpova", Commits = 58 },
            new() { DepartmentId = departmentIds["Design"], Name = "Pavel Vinogradov", Commits = 64 },
            new() { DepartmentId = departmentIds["Design"], Name = "Kristina Sorokina", Commits = 71 }
        };

        context.Developers.AddRange(developers);
        context.SaveChanges();
    }
}
