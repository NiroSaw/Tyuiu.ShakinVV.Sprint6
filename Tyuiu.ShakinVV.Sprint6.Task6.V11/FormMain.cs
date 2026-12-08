using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.ShakinVV.Sprint6.Task6.V11.Lib;

namespace Tyuiu.ShakinVV.Sprint6.Task6.V11
{
    public partial class FormMain : Form
    {
        private string filePath = "";

        public FormMain()
        {
            InitializeComponent();
        }

        private void toolStripButtonOpen_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog1.FileName;
                textBoxIn.Text = File.ReadAllText(filePath);
            }
        }

        private void toolStripButtonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                string defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "InPutDataFileTask6V11.txt");

                if (File.Exists(defaultPath))
                {
                    filePath = defaultPath;
                }
            }

            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                openFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    filePath = openFileDialog1.FileName;
                }
                else
                {
                    return;
                }
            }

            try
            {
                if (string.IsNullOrEmpty(textBoxIn.Text))
                {
                    textBoxIn.Text = File.ReadAllText(filePath);
                }

                DataService ds = new DataService();
                textBoxOut.Text = ds.CollectTextFromFile(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripButtonHelp_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}