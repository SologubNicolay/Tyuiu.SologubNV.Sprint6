using Tyuiu.SologubNV.Sprint6.Task6.V27.Lib;
namespace Tyuiu.SologubNV.Sprint6.Task6.V27
{
    public partial class Form1 : Form
    {
        private string openFilePath = string.Empty;
        private readonly DataService ds = new DataService();

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonopenfile_click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            openFilePath = openFileDialog1.FileName;
            textBoxLoadFromFile.Text = File.ReadAllText(openFilePath);
            textBoxResult.Clear();
        }

        private void ButtonDone_click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(openFilePath) || !File.Exists(openFilePath))
            {
                MessageBox.Show("Сначала выберите файл.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                textBoxResult.Text = ds.CollectTextFromFile(openFilePath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show("Не удалось прочитать файл: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
