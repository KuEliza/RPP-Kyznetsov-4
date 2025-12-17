namespace WindowsFormsApp2
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButtonVolna = new System.Windows.Forms.RadioButton();
            this.radioButtonPole = new System.Windows.Forms.RadioButton();
            this.radioButtonChastica = new System.Windows.Forms.RadioButton();
            this.buttonStart = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxLb = new System.Windows.Forms.TextBox();
            this.buttonLb = new System.Windows.Forms.Button();
            this.buttonDelet = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.buttonRadb = new System.Windows.Forms.Button();
            this.textBoxCb = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 16;
            this.listBox1.Items.AddRange(new object[] {
            "заряженная",
            "квантовая",
            "ускоренная"});
            this.listBox1.Location = new System.Drawing.Point(18, 90);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(120, 84);
            this.listBox1.TabIndex = 0;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "в",
            "через",
            "под",
            "над"});
            this.comboBox1.Location = new System.Drawing.Point(12, 25);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 24);
            this.comboBox1.TabIndex = 1;
            this.comboBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.comboBox1_KeyDown);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButtonVolna);
            this.groupBox1.Controls.Add(this.radioButtonPole);
            this.groupBox1.Controls.Add(this.radioButtonChastica);
            this.groupBox1.Location = new System.Drawing.Point(12, 239);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 199);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // radioButtonVolna
            // 
            this.radioButtonVolna.AutoSize = true;
            this.radioButtonVolna.Location = new System.Drawing.Point(6, 73);
            this.radioButtonVolna.Name = "radioButtonVolna";
            this.radioButtonVolna.Size = new System.Drawing.Size(68, 20);
            this.radioButtonVolna.TabIndex = 2;
            this.radioButtonVolna.TabStop = true;
            this.radioButtonVolna.Text = "волна";
            this.radioButtonVolna.UseVisualStyleBackColor = true;
            // 
            // radioButtonPole
            // 
            this.radioButtonPole.AutoSize = true;
            this.radioButtonPole.Location = new System.Drawing.Point(6, 47);
            this.radioButtonPole.Name = "radioButtonPole";
            this.radioButtonPole.Size = new System.Drawing.Size(60, 20);
            this.radioButtonPole.TabIndex = 1;
            this.radioButtonPole.TabStop = true;
            this.radioButtonPole.Text = "поле";
            this.radioButtonPole.UseVisualStyleBackColor = true;
            // 
            // radioButtonChastica
            // 
            this.radioButtonChastica.AutoSize = true;
            this.radioButtonChastica.Location = new System.Drawing.Point(6, 21);
            this.radioButtonChastica.Name = "radioButtonChastica";
            this.radioButtonChastica.Size = new System.Drawing.Size(82, 20);
            this.radioButtonChastica.TabIndex = 0;
            this.radioButtonChastica.TabStop = true;
            this.radioButtonChastica.Text = "частица";
            this.radioButtonChastica.UseVisualStyleBackColor = true;
            // 
            // buttonStart
            // 
            this.buttonStart.Location = new System.Drawing.Point(713, 26);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(75, 23);
            this.buttonStart.TabIndex = 3;
            this.buttonStart.Text = "Старт";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(70, 251);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 16);
            this.label1.TabIndex = 4;
            // 
            // textBoxLb
            // 
            this.textBoxLb.Location = new System.Drawing.Point(183, 90);
            this.textBoxLb.Name = "textBoxLb";
            this.textBoxLb.Size = new System.Drawing.Size(100, 22);
            this.textBoxLb.TabIndex = 5;
            // 
            // buttonLb
            // 
            this.buttonLb.Location = new System.Drawing.Point(208, 151);
            this.buttonLb.Name = "buttonLb";
            this.buttonLb.Size = new System.Drawing.Size(75, 23);
            this.buttonLb.TabIndex = 6;
            this.buttonLb.Text = "добавить";
            this.buttonLb.UseVisualStyleBackColor = true;
            this.buttonLb.Click += new System.EventHandler(this.buttonLb_Click);
            // 
            // buttonDelet
            // 
            this.buttonDelet.Location = new System.Drawing.Point(208, 180);
            this.buttonDelet.Name = "buttonDelet";
            this.buttonDelet.Size = new System.Drawing.Size(75, 23);
            this.buttonDelet.TabIndex = 7;
            this.buttonDelet.Text = "удалить";
            this.buttonDelet.UseVisualStyleBackColor = true;
            this.buttonDelet.Click += new System.EventHandler(this.buttonDelet_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(228, 245);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 22);
            this.textBox1.TabIndex = 8;
            // 
            // buttonRadb
            // 
            this.buttonRadb.Location = new System.Drawing.Point(240, 286);
            this.buttonRadb.Name = "buttonRadb";
            this.buttonRadb.Size = new System.Drawing.Size(75, 23);
            this.buttonRadb.TabIndex = 9;
            this.buttonRadb.Text = "добавить";
            this.buttonRadb.UseVisualStyleBackColor = true;
            this.buttonRadb.Click += new System.EventHandler(this.buttonRadb_Click);
            // 
            // textBoxCb
            // 
            this.textBoxCb.Location = new System.Drawing.Point(183, 25);
            this.textBoxCb.Name = "textBoxCb";
            this.textBoxCb.Size = new System.Drawing.Size(100, 22);
            this.textBoxCb.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBoxCb);
            this.Controls.Add(this.buttonRadb);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.buttonDelet);
            this.Controls.Add(this.buttonLb);
            this.Controls.Add(this.textBoxLb);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.listBox1);
            this.Name = "Form1";
            this.Text = "x";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButtonVolna;
        private System.Windows.Forms.RadioButton radioButtonPole;
        private System.Windows.Forms.RadioButton radioButtonChastica;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxLb;
        private System.Windows.Forms.Button buttonLb;
        private System.Windows.Forms.Button buttonDelet;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button buttonRadb;
        private System.Windows.Forms.TextBox textBoxCb;
    }
}

