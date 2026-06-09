using System.Globalization;
using ConsoleApp1;

namespace MSTest_Console;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculate_ThreeDaysOverdue_Returns15()
    {
        var rule = new RegularFineRule();
        decimal fine = rule.Calculate(daysOverdue: 3);
        Assert.AreEqual(15m, fine);
    }
}

[TestClass]
public sealed class RegularFineRuleParameterizedTests
{
    [TestMethod]
    [DataRow(0, "0")]
    [DataRow(1, "5")]
    [DataRow(3, "15")]
    [DataRow(10, "50")]
    public void Calculate_VariousDays_ReturnsCorrectFine(int days, string expectedStr)
    {
        decimal expected = decimal.Parse(expectedStr, CultureInfo.InvariantCulture);
        var rule = new RegularFineRule();
        Assert.AreEqual(expected, rule.Calculate(days));
    }
}

[TestClass]
public sealed class FineCalculatorTests
{
    private FineCalculator _calculator = null!;

    [TestInitialize]
    public void Setup()
    {
        _calculator = new FineCalculator(new RegularFineRule());
    }

    [TestCleanup]
    public void Cleanup()
    {
    }

    [ClassInitialize]
    public static void ClassSetup(TestContext context)
    {
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
    }

    [TestMethod]
    public void Calculate_ThreeDays_Returns15()
    {
        Assert.AreEqual(15m, _calculator.Calculate(3));
    }
}
