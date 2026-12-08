using System;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.ShakinVV.Sprint6.Task5.V8.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task5.V8
{
    public partial class FormMain : Form
    {
        private string filePath = "InPutDataFileTask5V8.txt";

        public FormMain()
        {
            InitializeComponent();
            chartResult.Series[0].ChartType = SeriesChartType.Column;
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog1.FileName;
                MessageBox.Show("Файл успешно выбран!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    MessageBox.Show($"Файл по пути {Path.GetFullPath(filePath)} не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataService ds = new DataService();
                double[] results = ds.LoadFromDataFile(filePath);

                dataGridViewResult.Rows.Clear();
                chartResult.Series[0].Points.Clear();

                for (int i = 0; i < results.Length; i++)
                {
                    dataGridViewResult.Rows.Add(i, results[i].ToString("F3"));
                    chartResult.Series[0].Points.AddXY(i, results[i]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Разработал: Шакин В.В.\nЗадание: чтение данных из файла, вывод отрицательных чисел в таблицу и построение диаграммы.", "Справка");
        }
    }
}