using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.ShakinVV.Sprint6.Task2.V18.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task2.V18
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

                dataGridViewResult.Rows.Clear();
                chartResult.Series[0].Points.Clear();

                chartResult.ChartAreas[0].AxisX.Interval = 1;
                chartResult.ChartAreas[0].AxisX.IsMarginVisible = false;

                int currentX = start;
                for (int i = 0; i < results.Length; i++)
                {
                    dataGridViewResult.Rows.Add(currentX, results[i].ToString("F2"));

                    chartResult.Series[0].Points.AddXY(currentX, results[i]);

                    currentX++;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Проверьте правильность ввода целых чисел!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Разработал: Шакин В.В.\nЗадание: табулирование функции и построение графика.", "Справка");
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }
    }
}