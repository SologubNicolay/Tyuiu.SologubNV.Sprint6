using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.SologubNV.Sprint6.Task5.V16.Lib
{
    public class DataService : ISprint6Task5V16
    {
        public double[] LoadFromDataFile(string path)
        {
            string content = File.ReadAllText(path);
            string[] parts = content.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            double[] numsArray = new double[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                double val = Convert.ToDouble(parts[i].Replace('.', ','));
                numsArray[i] = Math.Round(val, 3);
            }

            numsArray = numsArray.Where(val => val > 0).ToArray();

            return numsArray;
        }
    }
}
