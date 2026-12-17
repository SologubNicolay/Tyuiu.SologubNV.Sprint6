using Tyuiu.SologubNV.Sprint6.Task7.V26.Lib;
using System.Windows.Forms;

namespace Tyuiu.SologubNV.Sprint6.Task7.V26
{
    public partial class Form1 : Form
    {
        private string openFilePath = string.Empty;
        private int[,]? resultMatrix;
        private readonly DataService ds = new DataService();

        public Form1()
        {
            InitializeComponent();

            openFileDialogTask.Filter = "Значения, разделённые точкой с запятой (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogMatrix.Filter = "Значения, разделённые точкой с запятой (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogMatrix.FileName = "OutPutFileTask7.csv";

            dataGridViewIn.AllowUserToAddRows = false;
            dataGridViewOut.AllowUserToAddRows = false;
            dataGridViewIn.ReadOnly = true;
            dataGridViewOut.ReadOnly = true;

            buttonDone.Enabled = false;
            buttonSaveFile.Enabled = false;
        }

        public static int[,] LoadFromFileData(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath)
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

            return arrayValues;
        }

        private static void FillGrid(DataGridView grid, int[,] matrix)
        {
            grid.Rows.Clear();
            grid.Columns.Clear();
            grid.ColumnCount = matrix.GetLength(1);
            grid.RowCount = matrix.GetLength(0);

            for (int c = 0; c < matrix.GetLength(1); c++)
            {
                grid.Columns[c].Width = 40;
            }

            for (int r = 0; r < matrix.GetLength(0); r++)
            {
                for (int c = 0; c < matrix.GetLength(1); c++)
                {
                    grid.Rows[r].Cells[c].Value = matrix[r, c];
                }
            }
        }

        private static void SaveMatrixToFile(string path, int[,] matrix)
        {
            string[] lines = new string[matrix.GetLength(0)];

            for (int r = 0; r < matrix.GetLength(0); r++)
            {
                string[] values = new string[matrix.GetLength(1)];
                for (int c = 0; c < matrix.GetLength(1); c++)
                {
                    values[c] = matrix[r, c].ToString();
                }

                lines[r] = string.Join(";", values);
            }

            File.WriteAllLines(path, lines);
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                int[,] arrayValues = LoadFromFileData(openFileDialogTask.FileName);
                openFilePath = openFileDialogTask.FileName;
                resultMatrix = null;

                FillGrid(dataGridViewIn, arrayValues);
                dataGridViewOut.Rows.Clear();
                dataGridViewOut.Columns.Clear();

                buttonDone.Enabled = true;
                buttonSaveFile.Enabled = false;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException or OverflowException)
            {
                MessageBox.Show("Не удалось загрузить файл: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(openFilePath) || !File.Exists(openFilePath))
            {
                MessageBox.Show("Сначала выберите файл.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                resultMatrix = ds.GetMatrix(openFilePath);
                FillGrid(dataGridViewOut, resultMatrix);
                buttonSaveFile.Enabled = true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException or OverflowException)
            {
                MessageBox.Show("Не удалось вычислить результат: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSaveFile_Click(object sender, EventArgs e)
        {
            if (resultMatrix is null)
            {
                MessageBox.Show("Сначала выполните действия.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            saveFileDialogMatrix.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix.InitialDirectory = Directory.GetCurrentDirectory();

            if (saveFileDialogMatrix.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                SaveMatrixToFile(saveFileDialogMatrix.FileName, resultMatrix);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show("Не удалось сохранить файл: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
