using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ShakinVV.Sprint6.Task2.V18.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task2.V18.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            int start = -5;
            int stop = 5;

            double[] res = ds.GetMassFunction(start, stop);

            Assert.AreEqual(11, res.Length);
            Assert.AreEqual(-8.00, res[5]);
            Assert.AreEqual(-5.70, res[6]);
        }
    }
}