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
            labelTask = new Label();
            groupBoxInput = new GroupBox();
            labelStep = new Label();
            textBoxStep = new TextBox();
            labelEnd = new Label();
            textBoxEnd = new TextBox();
            labelStart = new Label();
            textBoxStart = new TextBox();
            groupBoxOutput = new GroupBox();
            textBoxResult = new TextBox();
            buttonCalculate = new Button();
            buttonHelp = new Button();
            groupBoxInput.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            SuspendLayout();
            // 
            // labelTask
            // 
            labelTask.AutoSize = true;
            labelTask.Font = new Font("Segoe UI", 9F);
            labelTask.Location = new Point(12, 9);
            labelTask.Name = "labelTask";
            labelTask.Size = new Size(264, 30);
            labelTask.TabIndex = 0;
            labelTask.Text = "Написать программу табулирования функции\nF(x) = sin(x) + 2/(3x+0.5) - 2*cos(x)*2x";
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(labelStep);
            groupBoxInput.Controls.Add(textBoxStep);
            groupBoxInput.Controls.Add(labelEnd);
            groupBoxInput.Controls.Add(textBoxEnd);
            groupBoxInput.Controls.Add(labelStart);
            groupBoxInput.Controls.Add(textBoxStart);
            groupBoxInput.Location = new Point(15, 55);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(400, 80);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Ввод данных";
            // 
            // labelStep
            // 
            labelStep.AutoSize = true;
            labelStep.Location = new Point(210, 25);
            labelStep.Name = "labelStep";
            labelStep.Size = new Size(32, 15);
            labelStep.TabIndex = 4;
            labelStep.Text = "Шаг:";
            // 
            // textBoxStep
            // 
            textBoxStep.Location = new Point(210, 45);
            textBoxStep.Name = "textBoxStep";
            textBoxStep.Size = new Size(80, 23);
            textBoxStep.TabIndex = 5;
            textBoxStep.Text = "1";
            // 
            // labelEnd
            // 
            labelEnd.AutoSize = true;
            labelEnd.Location = new Point(110, 25);
            labelEnd.Name = "labelEnd";
            labelEnd.Size = new Size(44, 15);
            labelEnd.TabIndex = 2;
            labelEnd.Text = "Конец:";
            // 
            // textBoxEnd
            // 
            textBoxEnd.Location = new Point(110, 45);
            textBoxEnd.Name = "textBoxEnd";
            textBoxEnd.Size = new Size(80, 23);
            textBoxEnd.TabIndex = 3;
            textBoxEnd.Text = "5";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(10, 25);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(52, 15);
            labelStart.TabIndex = 0;
            labelStart.Text = "Начало:";
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(10, 45);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(80, 23);
            textBoxStart.TabIndex = 1;
            textBoxStart.Text = "-5";
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(textBoxResult);
            groupBoxOutput.Location = new Point(15, 145);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(400, 250);
            groupBoxOutput.TabIndex = 2;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных (Таблица)";
            // 
            // textBoxResult
            // 
            textBoxResult.Dock = DockStyle.Fill;
            textBoxResult.Font = new Font("Consolas", 10F);
            textBoxResult.Location = new Point(3, 19);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(394, 228);
            textBoxResult.TabIndex = 0;
            // 
            // buttonCalculate
            // 
            buttonCalculate.Location = new Point(280, 405);
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Size = new Size(135, 35);
            buttonCalculate.TabIndex = 4;
            buttonCalculate.Text = "Выполнить";
            buttonCalculate.UseVisualStyleBackColor = true;
            buttonCalculate.Click += buttonCalculate_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(230, 405);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(40, 35);
            buttonHelp.TabIndex = 3;
            buttonHelp.Text = "?";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // FormMain
            // 
            ClientSize = new Size(435, 455);
            Controls.Add(labelTask);
            Controls.Add(groupBoxInput);
            Controls.Add(groupBoxOutput);
            Controls.Add(buttonHelp);
            Controls.Add(buttonCalculate);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 1 | Вариант 10 | Шакин В.В.";
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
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