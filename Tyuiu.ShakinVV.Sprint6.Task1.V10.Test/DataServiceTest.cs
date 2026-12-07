using Tyuiu.ShakinVV.Sprint6.Task1.V10.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task1.V10.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ValidCalculate()
    {
        DataService ds = new DataService();
        double x = 0;
        double wait = 4.0; // sin(0) + 2/0.5 - 0 = 4
        double res = ds.Calculate(x);
        Assert.AreEqual(wait, res, 0.01);
    }

    [TestMethod]
    public void ValidCalculateDivByZero()
    {
        DataService ds = new DataService();
        // 3x + 0.5 = 0  =>  x = -0.5 / 3 = -1/6
        double x = -1.0 / 6.0;
        double wait = 0; // По условию, если деление на ноль, возвращаем 0
        double res = ds.Calculate(x);
        Assert.AreEqual(wait, res, 0.01);
    }

}
