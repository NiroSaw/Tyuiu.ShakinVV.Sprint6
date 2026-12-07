using Tyuiu.ShakinVV.Sprint6.Task1.V10.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task1.V10.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ValidGetMassFunction()
    {
        DataService ds = new DataService();
        int start = -5;
        int stop = 5;


        double[] res = ds.GetMassFunction(start, stop);


        Assert.AreEqual(11, res.Length);

        Assert.AreEqual(4.00, res[5]);


        Assert.AreEqual(-0.75, res[6]);


        Assert.AreEqual(0.52, res[4]);
    }
}

