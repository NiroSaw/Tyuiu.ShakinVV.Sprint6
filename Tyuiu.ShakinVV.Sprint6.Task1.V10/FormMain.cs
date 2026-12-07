using System;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Tyuiu.ShakinVV.Sprint6.Task1.V10.Lib;


namespace Tyuiu.ShakinVV.Sprint6.Task1.V10
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Читаем данные из полей
                double start = Convert.ToDouble(textBoxStart.Text);
                double end = Convert.ToDouble(textBoxEnd.Text);
                double step = Convert.ToDouble(textBoxStep.Text);

                DataService ds = new DataService();

                // Заголовок таблицы
                string resultText = "X\t\tF(x)\r\n";
                resultText += "------------------------\r\n";

                // Цикл табулирования
                for (double x = start; x <= end; x += step)
                {
                    double y = ds.Calculate(x);
                    // Вывод с выравниванием и 2 знаками после запятой
                    resultText += $"{x:F2}\t\t{y:F2}\r\n";
                }

                textBoxResult.Text = resultText;
            }
            catch (Exception)
            {
                MessageBox.Show("Проверьте правильность ввода чисел!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Разработал: Шакин В.В.\nЗадание: табулирование функции.", "Справка");
        }

        private void labelTask_Click(object sender, EventArgs e)
        {

        }
    }
}