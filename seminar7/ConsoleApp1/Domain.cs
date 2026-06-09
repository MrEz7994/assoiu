namespace ConsoleApp1;

public abstract class FineRule
{
    public abstract decimal Calculate(int daysOverdue);
}

public sealed class RegularFineRule : FineRule
{
    public override decimal Calculate(int daysOverdue) => daysOverdue * 5m;
}

public sealed class SeniorFineRule : FineRule
{
    public override decimal Calculate(int daysOverdue)
    {
        if (daysOverdue <= 7)
        {
            return 0m;
        }

        return (daysOverdue - 7) * 3m;
    }
}

public sealed class FamilyFineRule : FineRule
{
    public override decimal Calculate(int daysOverdue)
    {
        if (daysOverdue <= 5)
        {
            return 0m;
        }

        decimal fine = (daysOverdue - 5) * 2m;
        return fine > 100m ? 100m : fine;
    }
}

public sealed class FineCalculator
{
    private readonly FineRule _rule;

    public FineCalculator(FineRule rule)
    {
        _rule = rule;
    }

    public decimal Calculate(int daysOverdue) => _rule.Calculate(daysOverdue);
}

public sealed class Employee
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Salary { get; init; }
    public int YearsOfExperience { get; init; }
    public bool IsFullTime { get; init; }
}

public interface IEmployeeRepository
{
    Employee? GetById(int id);
}

public interface IClock
{
    DateTime Now { get; }
}

public interface ILogger
{
    void Log(string message);
}

public sealed class BonusCalculator
{
    private readonly IEmployeeRepository _repository;
    private readonly IClock _clock;
    private readonly ILogger _logger;

    public BonusCalculator(IEmployeeRepository repository, IClock clock, ILogger logger)
    {
        _repository = repository;
        _clock = clock;
        _logger = logger;
    }

    public decimal Calculate(int employeeId)
    {
        Employee employee = _repository.GetById(employeeId)
            ?? throw new ArgumentException($"Сотрудник {employeeId} не найден");

        if (_clock.Now.Month != 12)
        {
            return 0m;
        }

        _logger.Log($"Расчёт премии для {employee.Name}");

        if (!employee.IsFullTime)
        {
            return employee.Salary * 0.07m;
        }

        return employee.YearsOfExperience > 5
            ? employee.Salary * 0.15m
            : employee.Salary * 0.12m;
    }
}

public sealed class StubClock : IClock
{
    private readonly DateTime _fixedTime;

    public StubClock(DateTime fixedTime)
    {
        _fixedTime = fixedTime;
    }

    public DateTime Now => _fixedTime;
}

public sealed class FixedClock : IClock
{
    private readonly DateTime _fixedTime;

    public FixedClock(DateTime fixedTime)
    {
        _fixedTime = fixedTime;
    }

    public DateTime Now => _fixedTime;
}

public sealed class StubEmployeeRepository : IEmployeeRepository
{
    private readonly Employee? _employee;

    public StubEmployeeRepository(Employee? employee)
    {
        _employee = employee;
    }

    public Employee? GetById(int id) => _employee;
}

public sealed class InMemoryEmployeeRepository : IEmployeeRepository
{
    private readonly Dictionary<int, Employee> _employees;

    public InMemoryEmployeeRepository(IEnumerable<Employee> employees)
    {
        _employees = employees.ToDictionary(employee => employee.Id);
    }

    public Employee? GetById(int id) => _employees.TryGetValue(id, out Employee? employee) ? employee : null;
}

public sealed class NullLogger : ILogger
{
    public void Log(string message)
    {
    }
}
