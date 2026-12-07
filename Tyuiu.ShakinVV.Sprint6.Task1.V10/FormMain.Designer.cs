namespace Tyuiu.ShakinVV.Sprint6.Task1.V10
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelTask = new System.Windows.Forms.Label();
            this.groupBoxInput = new System.Windows.Forms.GroupBox();
            this.labelStep = new System.Windows.Forms.Label();
            this.textBoxStep = new System.Windows.Forms.TextBox();
            this.labelEnd = new System.Windows.Forms.Label();
            this.textBoxEnd = new System.Windows.Forms.TextBox();
            this.labelStart = new System.Windows.Forms.Label();
            this.textBoxStart = new System.Windows.Forms.TextBox();
            this.groupBoxOutput = new System.Windows.Forms.GroupBox();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.buttonCalculate = new System.Windows.Forms.Button();
            this.buttonHelp = new System.Windows.Forms.Button();
            this.groupBoxInput.SuspendLayout();
            this.groupBoxOutput.SuspendLayout();
            this.SuspendLayout();

            this.labelTask.AutoSize = true;
            this.labelTask.Location = new System.Drawing.Point(12, 9);
            this.labelTask.Name = "labelTask";
            this.labelTask.Size = new System.Drawing.Size(400, 40);
            this.labelTask.TabIndex = 0;
            this.labelTask.Text = "Написать программу табулирования функции\nF(x) = sin(x) + 2/(3x+0.5) - 2*cos(x)*2x";
            this.labelTask.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            this.groupBoxInput.Controls.Add(this.labelStep);
            this.groupBoxInput.Controls.Add(this.textBoxStep);
            this.groupBoxInput.Controls.Add(this.labelEnd);
            this.groupBoxInput.Controls.Add(this.textBoxEnd);
            this.groupBoxInput.Controls.Add(this.labelStart);
            this.groupBoxInput.Controls.Add(this.textBoxStart);
            this.groupBoxInput.Location = new System.Drawing.Point(15, 55);
            this.groupBoxInput.Name = "groupBoxInput";
            this.groupBoxInput.Size = new System.Drawing.Size(400, 80);
            this.groupBoxInput.TabIndex = 1;
            this.groupBoxInput.TabStop = false;
            this.groupBoxInput.Text = "Ввод данных";

            this.labelStart.AutoSize = true;
            this.labelStart.Location = new System.Drawing.Point(10, 25);
            this.labelStart.Name = "labelStart";
            this.labelStart.Size = new System.Drawing.Size(55, 15);
            this.labelStart.TabIndex = 0;
            this.labelStart.Text = "Начало:";

            this.textBoxStart.Location = new System.Drawing.Point(10, 45);
            this.textBoxStart.Name = "textBoxStart";
            this.textBoxStart.Size = new System.Drawing.Size(80, 23);
            this.textBoxStart.TabIndex = 1;
            this.textBoxStart.Text = "-5";

            this.labelEnd.AutoSize = true;
            this.labelEnd.Location = new System.Drawing.Point(110, 25);
            this.labelEnd.Name = "labelEnd";
            this.labelEnd.Size = new System.Drawing.Size(47, 15);
            this.labelEnd.TabIndex = 2;
            this.labelEnd.Text = "Конец:";

            this.textBoxEnd.Location = new System.Drawing.Point(110, 45);
            this.textBoxEnd.Name = "textBoxEnd";
            this.textBoxEnd.Size = new System.Drawing.Size(80, 23);
            this.textBoxEnd.TabIndex = 3;
            this.textBoxEnd.Text = "5";

            this.labelStep.AutoSize = true;
            this.labelStep.Location = new System.Drawing.Point(210, 25);
            this.labelStep.Name = "labelStep";
            this.labelStep.Size = new System.Drawing.Size(32, 15);
            this.labelStep.TabIndex = 4;
            this.labelStep.Text = "Шаг:";

            this.textBoxStep.Location = new System.Drawing.Point(210, 45);
            this.textBoxStep.Name = "textBoxStep";
            this.textBoxStep.Size = new System.Drawing.Size(80, 23);
            this.textBoxStep.TabIndex = 5;
            this.textBoxStep.Text = "1";

            this.groupBoxOutput.Controls.Add(this.textBoxResult);
            this.groupBoxOutput.Location = new System.Drawing.Point(15, 145);
            this.groupBoxOutput.Name = "groupBoxOutput";
            this.groupBoxOutput.Size = new System.Drawing.Size(400, 250);
            this.groupBoxOutput.TabIndex = 2;
            this.groupBoxOutput.TabStop = false;
            this.groupBoxOutput.Text = "Вывод данных (Таблица)";

            this.textBoxResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxResult.Multiline = true;
            this.textBoxResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult.Font = new System.Drawing.Font("Consolas", 10F);
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.TabIndex = 0;

            this.buttonCalculate.Location = new System.Drawing.Point(280, 405);
            this.buttonCalculate.Name = "buttonCalculate";
            this.buttonCalculate.Size = new System.Drawing.Size(135, 35);
            this.buttonCalculate.TabIndex = 4;
            this.buttonCalculate.Text = "Выполнить";
            this.buttonCalculate.UseVisualStyleBackColor = true;
            this.buttonCalculate.Click += new System.EventHandler(this.buttonCalculate_Click);

            this.buttonHelp.Location = new System.Drawing.Point(230, 405);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(40, 35);
            this.buttonHelp.TabIndex = 3;
            this.buttonHelp.Text = "?";
            this.buttonHelp.UseVisualStyleBackColor = true;
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);

            this.ClientSize = new System.Drawing.Size(435, 455);
            this.Controls.Add(this.labelTask);
            this.Controls.Add(this.groupBoxInput);
            this.Controls.Add(this.groupBoxOutput);
            this.Controls.Add(this.buttonHelp);
            this.Controls.Add(this.buttonCalculate);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 1 | Вариант 29 | Шакин В.В.";

            this.groupBoxInput.ResumeLayout(false);
            this.groupBoxInput.PerformLayout();
            this.groupBoxOutput.ResumeLayout(false);
            this.groupBoxOutput.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelTask;
        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.Label labelStart;
        private System.Windows.Forms.TextBox textBoxStart;
        private System.Windows.Forms.Label labelEnd;
        private System.Windows.Forms.TextBox textBoxEnd;
        private System.Windows.Forms.Label labelStep;
        private System.Windows.Forms.TextBox textBoxStep;
        private System.Windows.Forms.GroupBox groupBoxOutput;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.Button buttonCalculate;
        private System.Windows.Forms.Button buttonHelp;
    }
}