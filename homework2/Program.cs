using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string dbPath = "developers.db";
string depCsv = Path.Combine(AppContext.BaseDirectory, "dep.csv");
string devCsv = Path.Combine(AppContext.BaseDirectory, "dev.csv");

var db = new DatabaseManager(dbPath);
db.InitializeDatabase(depCsv, devCsv);

Console.WriteLine();

string choice;
do
{
    Console.WriteLine("==========================================================");
    Console.WriteLine("      КОНСОЛЬНОЕ ПРИЛОЖЕНИЕ МЕНЕДЖЕРА РАЗРАБОТЧИКОВ");
    Console.WriteLine("==========================================================");
    Console.WriteLine("1 - Показать все отделы");
    Console.WriteLine("2 - Показать всех разработчиков");
    Console.WriteLine("3 - Добавить разработчика");
    Console.WriteLine("4 - Редактировать разработчика");
    Console.WriteLine("5 - Удалить разработчика");
    Console.WriteLine("6 - Отчеты");
    Console.WriteLine("7 - Фильтр по отделу");
    Console.WriteLine("8 - Экспорт в CSV");
    Console.WriteLine("0 - Выход");
    Console.Write("Ваш выбор: ");

    choice = Console.ReadLine()?.Trim() ?? "";
    Console.WriteLine();

    switch (choice)
    {
        case "1": ShowDepartments(db); break;
        case "2": ShowDevelopers(db); break;
        case "3": AddDeveloper(db); break;
        case "4": EditDeveloper(db); break;
        case "5": DeleteDeveloper(db); break;
        case "6": ReportsMenu(db); break;
        case "7": FilterByDepartment(db); break;
        case "8": ExportCsv(db); break;
        case "0": Console.WriteLine("Завершение работы."); break;
        default: Console.WriteLine("Неизвестный пункт меню."); break;
    }

    Console.WriteLine();
} while (choice != "0");

static void ShowDepartments(DatabaseManager db)
{
    Console.WriteLine("--- Список отделов ---");
    var departments = db.GetAllDepartments();
    foreach (var dep in departments)
    {
        Console.WriteLine("  " + dep);
    }
    Console.WriteLine($"Итого: {departments.Count}");
}

static void ShowDevelopers(DatabaseManager db)
{
    Console.WriteLine("--- Список разработчиков ---");
    var developers = db.GetAllDevelopers();
    foreach (var dev in developers)
    {
        Console.WriteLine("  " + dev);
    }
    Console.WriteLine($"Итого: {developers.Count}");
}

static void AddDeveloper(DatabaseManager db)
{
    Console.WriteLine("--- Добавление разработчика ---");
    Console.WriteLine("Доступные отделы:");
    var departments = db.GetAllDepartments();
    foreach (var dep in departments)
    {
        Console.WriteLine("  " + dep);
    }

    Console.Write("Введите ID отдела: ");
    if (!int.TryParse(Console.ReadLine(), out int depId))
    {
        Console.WriteLine("Ошибка: введено не число.");
        return;
    }

    Console.Write("Введите имя разработчика: ");
    string name = Console.ReadLine()?.Trim() ?? "";
    if (name.Length == 0)
    {
        Console.WriteLine("Ошибка: имя не может быть пустым.");
        return;
    }

    Console.Write("Введите количество коммитов: ");
    if (!int.TryParse(Console.ReadLine(), out int commits))
    {
        Console.WriteLine("Ошибка: введено не число.");
        return;
    }

    try
    {
        var dev = new Developer(0, depId, name, commits);
        db.AddDeveloper(dev);
        Console.WriteLine("Разработчик добавлен.");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}

static void EditDeveloper(DatabaseManager db)
{
    Console.WriteLine("--- Редактирование разработчика ---");
    Console.Write("Введите ID разработчика: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Ошибка: введено не число.");
        return;
    }

    var dev = db.GetDeveloperById(id);
    if (dev == null)
    {
        Console.WriteLine("Разработчик с таким ID не найден.");
        return;
    }

    Console.WriteLine($"Текущие данные: {dev}");
    Console.WriteLine("Нажмите Enter без ввода, чтобы оставить значение прежним.");

    Console.Write($"Имя [{dev.Name}]: ");
    string input = Console.ReadLine()?.Trim() ?? "";
    if (input.Length > 0)
    {
        dev.Name = input;
    }

    Console.Write($"ID отдела [{dev.DepartmentId}]: ");
    input = Console.ReadLine()?.Trim() ?? "";
    if (input.Length > 0 && int.TryParse(input, out int newDepId))
    {
        dev.DepartmentId = newDepId;
    }

    Console.Write($"Коммиты [{dev.Commits}]: ");
    input = Console.ReadLine()?.Trim() ?? "";
    if (input.Length > 0 && int.TryParse(input, out int newCommits))
    {
        try
        {
            dev.Commits = newCommits;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
            return;
        }
    }

    db.UpdateDeveloper(dev);
    Console.WriteLine("Данные обновлены.");
}

static void DeleteDeveloper(DatabaseManager db)
{
    Console.WriteLine("--- Удаление разработчика ---");
    Console.Write("Введите ID разработчика: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Ошибка: введено не число.");
        return;
    }

    var dev = db.GetDeveloperById(id);
    if (dev == null)
    {
        Console.WriteLine("Разработчик с таким ID не найден.");
        return;
    }

    Console.Write($"Удалить [{dev.Id}] {dev.Name}? (да/нет): ");
    string confirm = Console.ReadLine()?.Trim().ToLower() ?? "";
    if (confirm == "да")
    {
        db.DeleteDeveloper(id);
        Console.WriteLine("Разработчик удален.");
    }
    else
    {
        Console.WriteLine("Удаление отменено.");
    }
}

static void ReportsMenu(DatabaseManager db)
{
    string choice;
    do
    {
        Console.WriteLine("--- Отчеты ---");
        Console.WriteLine("1 - Разработчики по отделам");
        Console.WriteLine("2 - Количество разработчиков по отделам");
        Console.WriteLine("3 - Среднее количество коммитов по отделам");
        Console.WriteLine("0 - Назад");
        Console.Write("Ваш выбор: ");

        choice = Console.ReadLine()?.Trim() ?? "";

        switch (choice)
        {
            case "1": Report1_DevelopersWithDepts(db); break;
            case "2": Report2_CountByDept(db); break;
            case "3": Report3_AvgCommitsByDept(db); break;
            case "0": break;
            default: Console.WriteLine("Неизвестный пункт меню."); break;
        }

        Console.WriteLine();
    } while (choice != "0");
}

static void Report1_DevelopersWithDepts(DatabaseManager db)
{
    new ReportBuilder(db)
        .Query(@"SELECT d.dev_name, dep.dep_name, d.dev_commits
                 FROM dev d
                 JOIN dep ON d.dep_id = dep.dep_id
                 ORDER BY d.dev_name")
        .Title("Разработчики по отделам")
        .Header("Имя", "Отдел", "Коммиты")
        .ColumnWidths(20, 20, 10)
        .Numbered()
        .Footer("Итого строк")
        .Print();
}

static void Report2_CountByDept(DatabaseManager db)
{
    new ReportBuilder(db)
        .Query(@"SELECT dep.dep_name, COUNT(*) AS cnt
                 FROM dev
                 JOIN dep ON dev.dep_id = dep.dep_id
                 GROUP BY dep.dep_name
                 ORDER BY dep.dep_name")
        .Title("Количество разработчиков по отделам")
        .Header("Отдел", "Кол-во")
        .ColumnWidths(20, 10)
        .Print();
}

static void Report3_AvgCommitsByDept(DatabaseManager db)
{
    new ReportBuilder(db)
        .Query(@"SELECT dep.dep_name,
                        ROUND(AVG(dev.dev_commits), 1) AS avg_commits
                 FROM dev
                 JOIN dep ON dev.dep_id = dep.dep_id
                 GROUP BY dep.dep_name
                 ORDER BY avg_commits DESC")
        .Title("Среднее количество коммитов по отделам")
        .Header("Отдел", "Средние коммиты")
        .ColumnWidths(20, 20)
        .Print();
}

static void FilterByDepartment(DatabaseManager db)
{
    Console.WriteLine("--- Фильтр по отделу ---");
    Console.WriteLine("Доступные отделы:");
    var departments = db.GetAllDepartments();
    foreach (var dep in departments)
    {
        Console.WriteLine("  " + dep);
    }

    Console.Write("Введите ID отдела: ");
    if (!int.TryParse(Console.ReadLine(), out int depId))
    {
        Console.WriteLine("Ошибка: введено не число.");
        return;
    }

    var developers = db.GetDevelopersByDepartment(depId);
    if (developers.Count == 0)
    {
        Console.WriteLine("В этом отделе нет разработчиков.");
        return;
    }

    Console.WriteLine($"Разработчики отдела {depId}:");
    foreach (var dev in developers)
    {
        Console.WriteLine("  " + dev);
    }
    Console.WriteLine($"Итого: {developers.Count}");
}

static void ExportCsv(DatabaseManager db)
{
    string depPath = Path.Combine(AppContext.BaseDirectory, "dep_export.csv");
    string devPath = Path.Combine(AppContext.BaseDirectory, "dev_export.csv");

    db.ExportToCsv(depPath, devPath);
    Console.WriteLine($"Отделы экспортированы в: {depPath}");
    Console.WriteLine($"Разработчики экспортированы в: {devPath}");
}
