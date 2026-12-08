using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.ShakinVV.Sprint6.Task6.V11.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task6.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();
            string tempFile = Path.GetTempFileName();

            File.WriteAllLines(tempFile, new string[] {
                "word1 word2 word3",
                "test hello world test",
                "one two"
            });

            string res = ds.CollectTextFromFile(tempFile);
            string wait = "word2 world one";

            Assert.AreEqual(wait, res);

            File.Delete(tempFile);
        }
    }
}