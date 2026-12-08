using System;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.ShakinVV.Sprint6.Task4.V20.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task4.V20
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
                int start = Convert.ToInt32(textBoxStart.Text);
                int end = Convert.ToInt32(textBoxEnd.Text);

                DataService ds = new DataService();
                double[] results = ds.GetMassFunction(start, end);

                textBoxResult.Text = "";
                chartResult.Series[0].Points.Clear();

                int currentX = start;
                for (int i = 0; i < results.Length; i++)
                {
                    textBoxResult.Text += $"{currentX:F2} : {results[i]:F2}\r\n";

                    chartResult.Series[0].Points.AddXY(currentX, results[i]);

                    currentX++;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Проверьте правильность ввода целых чисел!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBoxResult.Text))
                {
                    MessageBox.Show("Сначала выполните расчет!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string path = "OutPutFileTask4V20.txt";
                File.WriteAllText(path, textBoxResult.Text);
                MessageBox.Show($"Файл успешно сохранен по пути:\n{Path.GetFullPath(path)}", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Разработал: Шакин В.В.\nЗадание: табулирование функции, построение графика и сохранение в файл.", "Справка");
        }
    }
}