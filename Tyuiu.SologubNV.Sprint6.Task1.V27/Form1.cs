using Tyuiu.SologubNV.Sprint6.Task1.V27.Lib;
namespace Tyuiu.SologubNV.Sprint6.Task1.V27
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            button2.Click += button2_Click;
        }
        DataService ds = new DataService();
        private void button2_Click(object sender, EventArgs e)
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
                textBox3.Text = "";
                textBox3.AppendText("+----------+----------+" + Environment.NewLine);
                textBox3.AppendText("+     X    +    f(x)  +" + Environment.NewLine);
                textBox3.AppendText("+----------+----------+" + Environment.NewLine);
                for (int i = 0; i < len; i++)
                {
                    strl = String.Format("|{0,5:d}     | {1,5:f2}    |", starts, valueArray[i]);
                    textBox3.AppendText(strl + Environment.NewLine);
                    starts++;
                }
                textBox3.AppendText("+----------+----------+" + Environment.NewLine);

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
    }
}
