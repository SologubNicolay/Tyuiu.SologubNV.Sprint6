using Tyuiu.SologubNV.Sprint6.Task7.V26.Lib;

namespace Tyuiu.SologubNV.Sprint6.Task7.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.Combine(Path.GetTempPath(), $"Task7V26_{Guid.NewGuid():N}.csv");
            string[] lines =
            {
                "1;4;10",
                "2;6;7",
                "7;5;8",
                "3;-2;9",
                "-1;15;6"
            };
            int[,] expected =
            {
                { 1, 4, 10 },
                { 2, 222, 7 },
                { 7, 5, 8 },
                { 3, -2, 9 },
                { -1, 222, 6 }
            };

            try
            {
                File.WriteAllLines(path, lines);

                DataService ds = new DataService();
                int[,] actual = ds.GetMatrix(path);

                Assert.AreEqual(expected.GetLength(0), actual.GetLength(0));
                Assert.AreEqual(expected.GetLength(1), actual.GetLength(1));

                for (int r = 0; r < expected.GetLength(0); r++)
                {
                    for (int c = 0; c < expected.GetLength(1); c++)
                    {
                        Assert.AreEqual(expected[r, c], actual[r, c], $"Ячейка [{r}, {c}]");
                    }
                }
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
