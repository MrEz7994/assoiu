using homework3.Data;
using homework3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace homework3.Controllers;

public class DepartmentsController : Controller
{
    public IActionResult Index()
    {
        using var context = new AppDbContext();
        var departments = context.Departments
            .OrderBy(department => department.Name)
            .ToList();

        return View(departments);
    }

    public IActionResult Create()
    {
        return View(new Department());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Department department)
    {
        if (string.IsNullOrWhiteSpace(department.Name))
        {
            ModelState.AddModelError(nameof(department.Name), "Введите название отдела.");
        }

        if (!ModelState.IsValid)
        {
            return View(department);
        }

        using var context = new AppDbContext();
        context.Departments.Add(department);
        context.SaveChanges();
        TempData["SuccessMessage"] = "Отдел добавлен.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        using var context = new AppDbContext();
        var department = context.Departments.Find(id);
        if (department is null)
        {
            return NotFound();
        }

        return View(department);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Department department)
    {
        if (id != department.Id)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(department.Name))
        {
            ModelState.AddModelError(nameof(department.Name), "Введите название отдела.");
        }

        if (!ModelState.IsValid)
        {
            return View(department);
        }

        using var context = new AppDbContext();
        context.Departments.Update(department);
        context.SaveChanges();
        TempData["SuccessMessage"] = "Отдел обновлен.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        using var context = new AppDbContext();
        var department = context.Departments.Find(id);
        if (department is null)
        {
            return NotFound();
        }

        var model = new DepartmentDeleteViewModel
        {
            Department = department,
            RelatedDevelopersCount = context.Developers.Count(developer => developer.DepartmentId == id)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        using var context = new AppDbContext();
        var department = context.Departments.Find(id);
        if (department is null)
        {
            return NotFound();
        }

        var hasDevelopers = context.Developers.Any(developer => developer.DepartmentId == id);
        if (hasDevelopers)
        {
            TempData["ErrorMessage"] = "Нельзя удалить отдел, у которого есть связанные разработчики.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        context.Departments.Remove(department);
        context.SaveChanges();
        TempData["SuccessMessage"] = "Отдел удален.";
        return RedirectToAction(nameof(Index));
    }
}
