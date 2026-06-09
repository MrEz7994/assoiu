using homework3.Data;
using homework3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace homework3.Controllers;

public class DevelopersController : Controller
{
    public IActionResult Index()
    {
        using var context = new AppDbContext();
        var developers = context.Developers
            .Include(developer => developer.Department)
            .OrderBy(developer => developer.Name)
            .ToList();

        return View(developers);
    }

    public IActionResult Create()
    {
        PopulateDepartments();
        return View(new Developer());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Developer developer)
    {
        ValidateDeveloper(developer);
        if (!ModelState.IsValid)
        {
            PopulateDepartments(developer.DepartmentId);
            return View(developer);
        }

        using var context = new AppDbContext();
        context.Developers.Add(developer);
        context.SaveChanges();
        TempData["SuccessMessage"] = "Разработчик добавлен.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        using var context = new AppDbContext();
        var developer = context.Developers.Find(id);
        if (developer is null)
        {
            return NotFound();
        }

        PopulateDepartments(developer.DepartmentId);
        return View(developer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Developer developer)
    {
        if (id != developer.Id)
        {
            return NotFound();
        }

        ValidateDeveloper(developer);
        if (!ModelState.IsValid)
        {
            PopulateDepartments(developer.DepartmentId);
            return View(developer);
        }

        using var context = new AppDbContext();
        context.Developers.Update(developer);
        context.SaveChanges();
        TempData["SuccessMessage"] = "Разработчик обновлен.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        using var context = new AppDbContext();
        var developer = context.Developers
            .Include(item => item.Department)
            .FirstOrDefault(item => item.Id == id);

        if (developer is null)
        {
            return NotFound();
        }

        return View(developer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        using var context = new AppDbContext();
        var developer = context.Developers.Find(id);
        if (developer is null)
        {
            return NotFound();
        }

        context.Developers.Remove(developer);
        context.SaveChanges();
        TempData["SuccessMessage"] = "Разработчик удален.";
        return RedirectToAction(nameof(Index));
    }

    private void PopulateDepartments(int? selectedDepartmentId = null)
    {
        using var context = new AppDbContext();
        var departments = context.Departments
            .OrderBy(department => department.Name)
            .ToList();

        ViewBag.Departments = new SelectList(departments, nameof(Department.Id), nameof(Department.Name), selectedDepartmentId);
    }

    private void ValidateDeveloper(Developer developer)
    {
        if (string.IsNullOrWhiteSpace(developer.Name))
        {
            ModelState.AddModelError(nameof(developer.Name), "Введите имя разработчика.");
        }

        using var context = new AppDbContext();
        var departmentExists = context.Departments.Any(department => department.Id == developer.DepartmentId);
        if (!departmentExists)
        {
            ModelState.AddModelError(nameof(developer.DepartmentId), "Выберите отдел из списка.");
        }

        if (developer.Commits < 0)
        {
            ModelState.AddModelError(nameof(developer.Commits), "Количество коммитов не может быть отрицательным.");
        }
    }
}
