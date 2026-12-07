using System;
using System.Drawing;
using System.Windows.Forms;
using Tyuiu.ShakinVV.Sprint6.Task0.V29.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task0.V29
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            this.Load += FormMain_Load;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            labelTask_SVV.Text = "Условие\nВычислить выражение по формуле";
        }

        private void buttonCalculate_SVV_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();
                int x = Convert.ToInt32(textBoxInputX_SVV.Text);
                double result = ds.Calculate(x);

                textBoxResultY_SVV.Text = result.ToString("F3");
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите целое число!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка");
            }
        }

        private void btnHelp_SVV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Разработал студент: Шакин В.В.", "О программе");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}