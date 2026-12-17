using System.Text;
using Tyuiu.SologubNV.Sprint6.Task6.V27.Lib;

namespace Tyuiu.SologubNV.Sprint6.Task6.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.Combine(Path.GetTempPath(), $"Task6V27_{Guid.NewGuid():N}.txt");
            string[] lines =
            {
                "UPPfdzU ulzPXa UpGwjzkBH xvfsWpk",
                "BYiySs S OHcr NsMnNzS Y KgepHrKCHa",
                "BXGdYDF brIBPtX vatYxkk gLertvwzs",
                "KyiidnDo FVUh XNQBU sMLuPzlvneiTo",
                "XIpph QN hZznJL bWk Rz tfouGdncXlJ"
            };

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);

                DataService ds = new DataService();
                string actual = ds.CollectTextFromFile(path);

                Assert.AreEqual("UpGwjzkBH OHcr KgepHrKCHa", actual);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }
}
