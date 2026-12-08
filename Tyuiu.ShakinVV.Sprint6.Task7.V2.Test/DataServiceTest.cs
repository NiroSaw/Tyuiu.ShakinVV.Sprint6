using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.ShakinVV.Sprint6.Task7.V2.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task7.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[,] matrix = {
                { 1, 2, 3, 4 },
                { 2, 4, 6, 8 },
                { 1, 3, 5, 7 }
            };

            int[,] res = ds.Calculate(matrix);

            Assert.AreEqual(555, res[1, 0]);
            Assert.AreEqual(555, res[1, 1]);
            Assert.AreEqual(555, res[1, 2]);
            Assert.AreEqual(555, res[1, 3]);

            Assert.AreEqual(1, res[0, 0]);
            Assert.AreEqual(3, res[2, 1]);
        }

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
            Assert.AreEqual(5, res[1, 1]);

            File.Delete(tempFile);
        }
    }
}