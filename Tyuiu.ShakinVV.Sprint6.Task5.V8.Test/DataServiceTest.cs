using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.ShakinVV.Sprint6.Task5.V8.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task5.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new string[] { "-13", "5", "-9,82", "10" });

            double[] res = ds.LoadFromDataFile(tempFile);

            Assert.AreEqual(2, res.Length);
            Assert.AreEqual(-13, res[0]);
            Assert.AreEqual(-9.82, res[1]);

            File.Delete(tempFile);
        }
    }
}