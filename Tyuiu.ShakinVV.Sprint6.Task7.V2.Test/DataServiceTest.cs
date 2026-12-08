using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.ShakinVV.Sprint6.Task7.V2.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task7.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();
            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new string[] { "1;2;3", "4;5;6" });

            int[,] res = ds.GetMatrix(tempFile);

            Assert.AreEqual(2, res.GetLength(0));
            Assert.AreEqual(3, res.GetLength(1));

            Assert.AreEqual(1, res[0, 0]);
            Assert.AreEqual(555, res[1, 0]);
            Assert.AreEqual(5, res[1, 1]);
            Assert.AreEqual(555, res[1, 2]);

            File.Delete(tempFile);
        }
    }
}