using Tyuiu.SologubNV.Sprint6.Task5.V16.Lib; 
namespace Tyuiu.SologubNV.Sprint6.Task5.V16
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        string path = @"C:\Users\Yumi\Downloads\InPutDataFileTask5V16.txt";

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.ColumnCount = 2;
                dataGridView1.Columns[0].Width = 40;
                dataGridView1.Columns[1].Width = 70;


                dataGridView1.Rows.Clear();

                double[] numsMass = ds.LoadFromDataFile(path);

                for (int i = 0; i < numsMass.Length; i++)
                {
                    dataGridView1.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при чтении файла или обработке данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }
    }
}
