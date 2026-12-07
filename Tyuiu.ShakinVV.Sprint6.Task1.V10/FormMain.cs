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
                // Читаем начало и конец (шаг 1 заложен в самой библиотеке)
                int start = Convert.ToInt32(textBoxStart.Text);
                int end = Convert.ToInt32(textBoxEnd.Text);

                DataService ds = new DataService();

                // Получаем готовый массив значений
                double[] results = ds.GetMassFunction(start, end);

                // Формируем строку для вывода
                string resultText = "X\t\tF(x)\r\n";
                resultText += "------------------------\r\n";

                int currentX = start;
                for (int i = 0; i < results.Length; i++)
                {
                    // Выводим X и соответствующее ему значение из массива
                    resultText += $"{currentX:F2}\t\t{results[i]:F2}\r\n";
                    currentX++;
                }

                textBoxResult.Text = resultText;
            }
            catch (Exception)
            {
                MessageBox.Show("Проверьте правильность ввода целых чисел!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Разработал: Шакин В.В.\nЗадание: табулирование функции.", "Справка");
        }
    }
}