using System;
using System.Windows.Forms;
using Tyuiu.SologubNV.Sprint6.Task0.V28.Lib;

namespace Tyuiu.SologubNV.Sprint6.Task0.V28
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            // Привязываем события к элементам из Designer.cs
            button2.Click += buttonRes_SNV_Click;          // Кнопка "Выполнить"
            button1.Click += buttonTextInfo_SNV_Click;     // Кнопка "?"
            textBox1.KeyPress += textBoxInputX_SNV_KeyPress; // Ограничение ввода

            // Заменяем текст-заглушку "пупупу" на условие задачи
            label1.Text = "Дано выражение F(x) = 6.1x^3 + 0.23x^2 + 1.04x,\n" +
                          "вычислить его значение при x = 3, результат вывести\n" +
                          "в TextBox. Округлить до трёх знаков после запятой.";
        }

        private void buttonTextInfo_SNV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнил студент ИБКСб-26-1 Сологуб Николай Витальевич", "Сообщение");
        }

        private void textBoxInputX_SNV_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем цифры, минус и Backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        private void buttonRes_SNV_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int x = Convert.ToInt32(textBox1.Text);
                double result = ds.Calculate(x);

                // Вывод результата во второй TextBox (textBox2)
                textBox2.Text = Math.Round(result, 3).ToString();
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