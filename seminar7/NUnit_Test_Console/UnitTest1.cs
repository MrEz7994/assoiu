using ConsoleApp1;

namespace NUnit_Test_Console;

public class Tests
{
    [Test]
    public void Calculate_ThreeDaysOverdue_Returns15()
    {
        var rule = new RegularFineRule();
        decimal fine = rule.Calculate(daysOverdue: 3);
        Assert.That(fine, Is.EqualTo(15m));
    }
}

[TestFixture]
public class RegularFineRuleParameterizedTests
{
    [TestCase(0, 0)]
    [TestCase(1, 5)]
    [TestCase(3, 15)]
    [TestCase(10, 50)]
    public void Calculate_VariousDays_ReturnsCorrectFine(int days, decimal expected)
    {
        var rule = new RegularFineRule();
        Assert.That(rule.Calculate(days), Is.EqualTo(expected));
    }
}

[TestFixture]
public class FineCalculatorTests
{
    private FineCalculator _calculator = null!;

    [SetUp]
    public void Setup()
    {
        _calculator = new FineCalculator(new RegularFineRule());
    }

    [TearDown]
    public void TearDown()
    {
    }

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
    }

    [Test]
    public void Calculate_ThreeDays_Returns15()
    {
        Assert.That(_calculator.Calculate(3), Is.EqualTo(15m));
    }
}
