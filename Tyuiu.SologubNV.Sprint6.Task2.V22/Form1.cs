using Tyuiu.SologubNV.Sprint6.Task2.V22.Lib;
namespace Tyuiu.SologubNV.Sprint6.Task2.V22
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int starts = Convert.ToInt32(textBox1.Text);
                int stops = Convert.ToInt32(textBox2.Text);

                string strl;
                int len = ds.GetMassFunction(starts, stops).Length;
                double[] valueArray;
                valueArray = new double[len];
                valueArray = ds.GetMassFunction(starts, stops);

                for (int i = 0; i < len; i++)
                {
                    this.dataGridView1.Rows.Add(Convert.ToString(starts), Convert.ToString(valueArray[i]));
                    starts++;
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
