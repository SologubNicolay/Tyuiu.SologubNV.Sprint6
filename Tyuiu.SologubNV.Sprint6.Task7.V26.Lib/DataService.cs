using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.SologubNV.Sprint6.Task7.V26.Lib
{
    public class DataService : ISprint6Task7V26
    {
        public int[,] GetMatrix(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Не указан путь к файлу.", nameof(path));
            }

            string[] lines = File.ReadAllLines(path)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToArray();

            if (lines.Length == 0)
            {
                throw new FormatException("Файл не содержит данных.");
            }

            char separator = lines[0].Contains(';') ? ';' : ',';
            int rows = lines.Length;
            int columns = lines[0].Split(separator, StringSplitOptions.RemoveEmptyEntries).Length;
            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(separator, StringSplitOptions.RemoveEmptyEntries);
                if (line_r.Length != columns)
                {
                    throw new FormatException("Количество столбцов в строках файла различается.");
                }

                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = int.Parse(line_r[c].Trim());
                }
            }

            if (columns > 1)
            {
                for (int r = 0; r < rows; r++)
                {
                    if (arrayValues[r, 1] > 5)
                    {
                        arrayValues[r, 1] = 222;
                    }
                }
            }

            return arrayValues;
        }
    }
}
