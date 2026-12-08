using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.ShakinVV.Sprint6.Task7.V2.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task7.V2
{
    public partial class FormMain : Form
    {
        private int[,] currentMatrix;

        public FormMain()
        {
            InitializeComponent();

            string projectDir = Path.GetDirectoryName(Path.GetDirectoryName(Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory)));
            string releaseDir = Path.Combine(projectDir, "bin", "Release");

            if (Directory.Exists(releaseDir))
            {
                openFileDialog1.InitialDirectory = releaseDir;
                saveFileDialog1.InitialDirectory = releaseDir;
            }
            else
            {
                openFileDialog1.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
                saveFileDialog1.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
            }

            openFileDialog1.FileName = "InPutDataFileTask7V2.csv";
            saveFileDialog1.FileName = "OutPutFileTask7.csv";

            openFileDialog1.RestoreDirectory = true;
            saveFileDialog1.RestoreDirectory = true;
        }

        private void toolStripButtonOpen_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataService ds = new DataService();
                    currentMatrix = ds.GetMatrix(openFileDialog1.FileName);

                    dataGridViewIn.Columns.Clear();
                    dataGridViewIn.Rows.Clear();
                    dataGridViewIn.ColumnCount = currentMatrix.GetLength(1);
                    dataGridViewIn.RowCount = currentMatrix.GetLength(0);

                    for (int i = 0; i < currentMatrix.GetLength(0); i++)
                    {
                        for (int j = 0; j < currentMatrix.GetLength(1); j++)
                        {
                            dataGridViewIn.Rows[i].Cells[j].Value = currentMatrix[i, j];
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void toolStripButtonRun_Click(object sender, EventArgs e)
        {
            if (currentMatrix == null)
            {
                MessageBox.Show("Сначала загрузите файл!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataService ds = new DataService();
            int[,] resultMatrix = ds.Calculate(currentMatrix);

            dataGridViewOut.Columns.Clear();
            dataGridViewOut.Rows.Clear();
            dataGridViewOut.ColumnCount = resultMatrix.GetLength(1);
            dataGridViewOut.RowCount = resultMatrix.GetLength(0);

            for (int i = 0; i < resultMatrix.GetLength(0); i++)
            {
                for (int j = 0; j < resultMatrix.GetLength(1); j++)
                {
                    dataGridViewOut.Rows[i].Cells[j].Value = resultMatrix[i, j];

                    if (i == 1 && resultMatrix[i, j] == 555)
                    {
                        dataGridViewOut.Rows[i].Cells[j].Style.BackColor = System.Drawing.Color.Yellow;
                    }
                }
            }
        }

        private void toolStripButtonSave_Click(object sender, EventArgs e)
        {
            if (dataGridViewOut.Rows.Count == 0 || dataGridViewOut.Rows[0].Cells[0].Value == null)
            {
                MessageBox.Show("Сначала выполните вычисления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            saveFileDialog1.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            saveFileDialog1.FileName = "OutPutFileTask7.csv";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int rows = dataGridViewOut.RowCount;
                    int cols = dataGridViewOut.ColumnCount;
                    int[,] resultMatrix = new int[rows, cols];

                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            resultMatrix[i, j] = Convert.ToInt32(dataGridViewOut.Rows[i].Cells[j].Value);
                        }
                    }

                    DataService ds = new DataService();
                    ds.SaveResultToFile(saveFileDialog1.FileName, resultMatrix);

                    MessageBox.Show($"Файл сохранен по пути:\n{saveFileDialog1.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void toolStripButtonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Разработал: Шакин В.В.\nЗадание: замена четных чисел во второй строке на 555.", "Справка");
        }
    }
}