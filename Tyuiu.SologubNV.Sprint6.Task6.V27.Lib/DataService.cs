using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.SologubNV.Sprint6.Task6.V27.Lib
{
    public class DataService : ISprint6Task6V27
    {
        public string CollectTextFromFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Не указан путь к файлу.", nameof(path));
            }

            List<string> wordsWithH = new List<string>();

            using (StreamReader reader = new StreamReader(path))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] words = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (string word in words)
                    {
                        if (word.Contains('H'))
                        {
                            wordsWithH.Add(word);
                        }
                    }
                }
            }

            return string.Join(" ", wordsWithH);
        }
    }
}
