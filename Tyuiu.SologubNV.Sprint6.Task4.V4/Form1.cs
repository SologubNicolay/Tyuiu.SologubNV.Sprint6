using System.Drawing.Drawing2D;
using Tyuiu.SologubNV.Sprint6.Task4.V4.Lib;
namespace Tyuiu.SologubNV.Sprint6.Task4.V4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        private void buttonclick(object sender, EventArgs e)
        {
            try
            {
                int ss = Convert.ToInt32(textBox1.Text);
                int st = Convert.ToInt32(textBox2.Text);
                int len = ds.GetMassFunction(ss, st).Length;
                double[] va;
                va = new double[len];
                va = ds.GetMassFunction(ss, st);
                int x = ss;
                for (int i = 0; i < va.Length; i++)
                {
                    textBox3.AppendText(String.Format("{0,5}", va[i]) + Environment.NewLine);
                    x++;
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка! Введите корректное целое число.", "Ошибка");
            }
            catch (OverflowException)
            {
                MessageBox.Show("Ошибка! Слишком большое число.", "Ошибка");
            }
        }
        private void butsave(object sender, EventArgs e)
        {
            try
            {
                string path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask4.txt";
                File.WriteAllText(path, textBox3.Text);

                DialogResult dialogResult = MessageBox.Show("Файл " + path + " сохранен успешно!\n Открыть его в блокноте?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
