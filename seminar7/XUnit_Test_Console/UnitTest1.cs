using Moq;
using ConsoleApp1;

namespace XUnit_Test_Console;

public class UnitTest1
{
    [Fact]
    public void Calculate_ThreeDaysOverdue_Returns15()
    {
        var rule = new RegularFineRule();
        decimal fine = rule.Calculate(daysOverdue: 3);
        Assert.Equal(15m, fine);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 5)]
    [InlineData(3, 15)]
    [InlineData(10, 50)]
    public void Calculate_VariousDays_ReturnsCorrectFine(int days, decimal expected)
    {
        var rule = new RegularFineRule();
        Assert.Equal(expected, rule.Calculate(days));
    }
}

public class FineCalculatorTests : IDisposable
{
    private readonly FineCalculator _calculator;

    public FineCalculatorTests()
    {
        _calculator = new FineCalculator(new RegularFineRule());
    }

    public void Dispose()
    {
    }

    [Fact]
    public void Calculate_ThreeDays_Returns15()
    {
        Assert.Equal(15m, _calculator.Calculate(3));
    }
}

public class DatabaseFixture : IDisposable
{
    public void Dispose()
    {
    }
}

public class FineCalculatorIntegrationTests : IClassFixture<DatabaseFixture>, IDisposable
{
    private readonly DatabaseFixture _fixture;

    public FineCalculatorIntegrationTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    public void Dispose()
    {
    }

    [Fact]
    public void Calculate_ThreeDays_Returns15()
    {
        var calculator = new FineCalculator(new RegularFineRule());
        Assert.Equal(15m, calculator.Calculate(3));
    }
}

public class BonusCalculatorManualDoublesTests
{
    [Fact]
    public void Calculate_NotDecember_ReturnsZero()
    {
        var employee = new Employee
        {
            Id = 1,
            Name = "Иванов",
            Salary = 100_000m,
            YearsOfExperience = 7,
            IsFullTime = true
        };

        var calculator = new BonusCalculator(
            new StubEmployeeRepository(employee),
            new StubClock(new DateTime(2025, 6, 15)),
            new NullLogger());

        decimal bonus = calculator.Calculate(employeeId: 1);

        Assert.Equal(0m, bonus);
    }

    [Fact]
    public void Senior_FullTime_December_Bonus15Percent()
    {
        var employee = new Employee
        {
            Id = 1,
            Name = "Иванов",
            Salary = 100_000m,
            YearsOfExperience = 7,
            IsFullTime = true
        };

        var repository = new InMemoryEmployeeRepository(new[] { employee });
        var clock = new FixedClock(new DateTime(2025, 12, 15));
        var calculator = new BonusCalculator(repository, clock, new NullLogger());

        decimal bonus = calculator.Calculate(employeeId: 1);

        Assert.Equal(15_000m, bonus);
    }
}

public class BonusCalculatorMoqTests
{
    [Fact]
    public void Calculate_FullTimeSeniorInDecember_Returns15PercentAndLogsEvent()
    {
        var employee = new Employee
        {
            Id = 1,
            Name = "Иванов",
            Salary = 100_000m,
            YearsOfExperience = 7,
            IsFullTime = true
        };

        var repositoryMock = new Mock<IEmployeeRepository>();
        var clockMock = new Mock<IClock>();
        var loggerMock = new Mock<ILogger>();

        repositoryMock.Setup(repository => repository.GetById(1)).Returns(employee);
        clockMock.Setup(clock => clock.Now).Returns(new DateTime(2025, 12, 15));

        var calculator = new BonusCalculator(
            repositoryMock.Object,
            clockMock.Object,
            loggerMock.Object);

        decimal bonus = calculator.Calculate(employeeId: 1);

        Assert.Equal(15_000m, bonus);
        loggerMock.Verify(
            logger => logger.Log(It.Is<string>(message => message.Contains("Иванов"))),
            Times.Once);
    }
}

public class FamilyFineRuleTests
{
    [Fact]
    public void Calculate_WithinGracePeriod_ReturnsZero()
    {
        var rule = new FamilyFineRule();
        Assert.Equal(0m, rule.Calculate(daysOverdue: 3));
    }

    [Fact]
    public void Calculate_AfterGracePeriod_ChargesTwoRublesPerDay()
    {
        var rule = new FamilyFineRule();
        Assert.Equal(6m, rule.Calculate(daysOverdue: 8));
    }
}
