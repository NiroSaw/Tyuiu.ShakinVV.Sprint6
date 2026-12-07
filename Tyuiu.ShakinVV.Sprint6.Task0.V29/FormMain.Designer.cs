namespace Tyuiu.ShakinVV.Sprint6.Task0.V29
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            textBoxInputX_SVV = new TextBox();
            labelTask_SVV = new Label();
            labelInput_SVV = new Label();
            labelResult_SVV = new Label();
            textBoxResultY_SVV = new TextBox();
            buttonCalculate_SVV = new Button();
            pictureBox1 = new PictureBox();
            btnHelp_SVV = new Button();
            groupBoxInput_SVV = new GroupBox();
            groupBoxOutput_SVV = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBoxInput_SVV.SuspendLayout();
            groupBoxOutput_SVV.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxInputX_SVV
            // 
            textBoxInputX_SVV.Location = new Point(15, 32);
            textBoxInputX_SVV.Margin = new Padding(3, 2, 3, 2);
            textBoxInputX_SVV.Name = "textBoxInputX_SVV";
            textBoxInputX_SVV.Size = new Size(65, 23);
            textBoxInputX_SVV.TabIndex = 0;
            // 
            // labelTask_SVV
            // 
            labelTask_SVV.AutoSize = true;
            labelTask_SVV.Location = new Point(10, 14);
            labelTask_SVV.Name = "labelTask_SVV";
            labelTask_SVV.Size = new Size(205, 15);
            labelTask_SVV.TabIndex = 2;
            labelTask_SVV.Text = "Вычислить выражение по формуле";
            // 
            // labelInput_SVV
            // 
            labelInput_SVV.AutoSize = true;
            labelInput_SVV.Location = new Point(12, 14);
            labelInput_SVV.Name = "labelInput_SVV";
            labelInput_SVV.Size = new Size(86, 15);
            labelInput_SVV.TabIndex = 3;
            labelInput_SVV.Text = "Переменная X";
            // 
            // labelResult_SVV
            // 
            labelResult_SVV.AutoSize = true;
            labelResult_SVV.Location = new Point(16, 14);
            labelResult_SVV.Name = "labelResult_SVV";
            labelResult_SVV.Size = new Size(63, 15);
            labelResult_SVV.TabIndex = 4;
            labelResult_SVV.Text = "Результат:";
            // 
            // textBoxResultY_SVV
            // 
            textBoxResultY_SVV.Location = new Point(15, 32);
            textBoxResultY_SVV.Margin = new Padding(3, 2, 3, 2);
            textBoxResultY_SVV.Name = "textBoxResultY_SVV";
            textBoxResultY_SVV.ReadOnly = true;
            textBoxResultY_SVV.Size = new Size(202, 23);
            textBoxResultY_SVV.TabIndex = 5;
            // 
            // buttonCalculate_SVV
            // 
            buttonCalculate_SVV.Location = new Point(424, 240);
            buttonCalculate_SVV.Margin = new Padding(3, 2, 3, 2);
            buttonCalculate_SVV.Name = "buttonCalculate_SVV";
            buttonCalculate_SVV.Size = new Size(114, 26);
            buttonCalculate_SVV.TabIndex = 7;
            buttonCalculate_SVV.Text = "Выполнить";
            buttonCalculate_SVV.UseVisualStyleBackColor = true;
            buttonCalculate_SVV.Click += buttonCalculate_SVV_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(381, 24);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(117, 60);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnHelp_SVV
            // 
            btnHelp_SVV.Location = new Point(381, 240);
            btnHelp_SVV.Margin = new Padding(3, 2, 3, 2);
            btnHelp_SVV.Name = "btnHelp_SVV";
            btnHelp_SVV.Size = new Size(31, 26);
            btnHelp_SVV.TabIndex = 9;
            btnHelp_SVV.Text = "?";
            btnHelp_SVV.UseVisualStyleBackColor = true;
            btnHelp_SVV.Click += btnHelp_SVV_Click;
            // 
            // groupBoxInput_SVV
            // 
            groupBoxInput_SVV.Controls.Add(labelInput_SVV);
            groupBoxInput_SVV.Controls.Add(textBoxInputX_SVV);
            groupBoxInput_SVV.Location = new Point(16, 120);
            groupBoxInput_SVV.Margin = new Padding(3, 2, 3, 2);
            groupBoxInput_SVV.Name = "groupBoxInput_SVV";
            groupBoxInput_SVV.Padding = new Padding(3, 2, 3, 2);
            groupBoxInput_SVV.Size = new Size(228, 75);
            groupBoxInput_SVV.TabIndex = 10;
            groupBoxInput_SVV.TabStop = false;
            groupBoxInput_SVV.Text = "Ввод данных";
            // 
            // groupBoxOutput_SVV
            // 
            groupBoxOutput_SVV.Controls.Add(labelResult_SVV);
            groupBoxOutput_SVV.Controls.Add(textBoxResultY_SVV);
            groupBoxOutput_SVV.Location = new Point(267, 120);
            groupBoxOutput_SVV.Margin = new Padding(3, 2, 3, 2);
            groupBoxOutput_SVV.Name = "groupBoxOutput_SVV";
            groupBoxOutput_SVV.Padding = new Padding(3, 2, 3, 2);
            groupBoxOutput_SVV.Size = new Size(271, 75);
            groupBoxOutput_SVV.TabIndex = 11;
            groupBoxOutput_SVV.TabStop = false;
            groupBoxOutput_SVV.Text = "Вывод данных";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(564, 286);
            Controls.Add(groupBoxOutput_SVV);
            Controls.Add(groupBoxInput_SVV);
            Controls.Add(btnHelp_SVV);
            Controls.Add(pictureBox1);
            Controls.Add(buttonCalculate_SVV);
            Controls.Add(labelTask_SVV);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 0 | Вариант 29 | Шакин В.В.";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBoxInput_SVV.ResumeLayout(false);
            groupBoxInput_SVV.PerformLayout();
            groupBoxOutput_SVV.ResumeLayout(false);
            groupBoxOutput_SVV.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxInputX_SVV;
        private Label labelTask_SVV;
        private Label labelInput_SVV;
        private Label labelResult_SVV;
        private TextBox textBoxResultY_SVV;
        private Button buttonCalculate_SVV;
        private PictureBox pictureBox1;
        private Button btnHelp_SVV;
        private GroupBox groupBoxInput_SVV;
        private GroupBox groupBoxOutput_SVV;
    }
}