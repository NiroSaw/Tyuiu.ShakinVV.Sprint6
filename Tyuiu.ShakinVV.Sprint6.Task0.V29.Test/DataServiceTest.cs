using Tyuiu.ShakinVV.Sprint6.Task0.V29.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task0.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int x = 3;
            double wait = 0.722; 

            double res = ds.Calculate(x);


            Assert.AreEqual(wait, res, 0.001);
        }
    }
}