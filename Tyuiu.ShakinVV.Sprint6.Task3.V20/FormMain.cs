using System;
using System.Windows.Forms;
using Tyuiu.ShakinVV.Sprint6.Task3.V20.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task3.V20
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            int[,] matrix = {
                { -14, 17, -19, 3, 2 },
                { -4, -14, -19, -9, -1 },
                { 1, 0, 13, 14, 8 },
                { 13, 7, 8, -3, -15 },
                { 2, -20, 12, -14, 4 }
            };

            DataService ds = new DataService();
            int[,] result = ds.Calculate(matrix);

            dataGridViewResult.Columns.Clear();
            dataGridViewResult.Rows.Clear();

            dataGridViewResult.ColumnCount = 5;
            dataGridViewResult.RowCount = 5;

            int replacedCount = 0;

            for (int i = 0; i < 5; i++)
            {
                dataGridViewResult.Rows[i].Height = 45;
                for (int j = 0; j < 5; j++)
                {
                    dataGridViewResult.Columns[j].Width = 50;
                    dataGridViewResult.Rows[i].Cells[j].Value = result[i, j];

                    if (matrix[i, j] != result[i, j])
                    {
                        replacedCount++;
                    }
                }
            }

            textBoxResult.Text = replacedCount.ToString();
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Разработал: Шакин В.В.\nЗадание: замена четных элементов в 5-й строке на 0.", "Справка");
        }
    }
}