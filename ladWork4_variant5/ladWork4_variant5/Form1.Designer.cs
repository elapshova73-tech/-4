namespace ladWork4_variant5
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
            this.groupBoxNoun2 = new System.Windows.Forms.GroupBox();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.listBoxUnion = new System.Windows.Forms.ListBox();
            this.comboBoxNoun1 = new System.Windows.Forms.ComboBox();
            this.buttonBuild = new System.Windows.Forms.Button();
            this.labelResult = new System.Windows.Forms.Label();
            this.groupBoxNoun2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxNoun2
            // 
            this.groupBoxNoun2.Controls.Add(this.radioButton4);
            this.groupBoxNoun2.Controls.Add(this.radioButton3);
            this.groupBoxNoun2.Controls.Add(this.radioButton2);
            this.groupBoxNoun2.Controls.Add(this.radioButton1);
            this.groupBoxNoun2.Location = new System.Drawing.Point(20, 20);
            this.groupBoxNoun2.Name = "groupBoxNoun2";
            this.groupBoxNoun2.Size = new System.Drawing.Size(260, 200);
            this.groupBoxNoun2.TabIndex = 0;
            this.groupBoxNoun2.TabStop = false;
            this.groupBoxNoun2.Text = "Существительное (объект)";
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(16, 29);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(60, 17);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "звезду";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(16, 53);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(65, 17);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "планету";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(16, 77);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(76, 17);
            this.radioButton3.TabIndex = 2;
            this.radioButton3.TabStop = true;
            this.radioButton3.Text = "галактику";
            this.radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            this.radioButton4.AutoSize = true;
            this.radioButton4.Location = new System.Drawing.Point(16, 101);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Size = new System.Drawing.Size(61, 17);
            this.radioButton4.TabIndex = 3;
            this.radioButton4.TabStop = true;
            this.radioButton4.Text = "комету";
            this.radioButton4.UseVisualStyleBackColor = true;
            // 
            // listBoxUnion
            // 
            this.listBoxUnion.FormattingEnabled = true;
            this.listBoxUnion.Location = new System.Drawing.Point(300, 20);
            this.listBoxUnion.Name = "listBoxUnion";
            this.listBoxUnion.Size = new System.Drawing.Size(200, 199);
            this.listBoxUnion.TabIndex = 1;
            // 
            // comboBoxNoun1
            // 
            this.comboBoxNoun1.FormattingEnabled = true;
            this.comboBoxNoun1.Location = new System.Drawing.Point(20, 240);
            this.comboBoxNoun1.Name = "comboBoxNoun1";
            this.comboBoxNoun1.Size = new System.Drawing.Size(250, 21);
            this.comboBoxNoun1.TabIndex = 2;
            // 
            // buttonBuild
            // 
            this.buttonBuild.Location = new System.Drawing.Point(300, 240);
            this.buttonBuild.Name = "buttonBuild";
            this.buttonBuild.Size = new System.Drawing.Size(200, 30);
            this.buttonBuild.TabIndex = 3;
            this.buttonBuild.Text = "Построить предложение";
            this.buttonBuild.UseVisualStyleBackColor = true;
            this.buttonBuild.Click += new System.EventHandler(this.buttonBuild_Click);
            // 
            // labelResult
            // 
            this.labelResult.AutoSize = true;
            this.labelResult.Location = new System.Drawing.Point(20, 300);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(0, 13);
            this.labelResult.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(873, 535);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.buttonBuild);
            this.Controls.Add(this.comboBoxNoun1);
            this.Controls.Add(this.listBoxUnion);
            this.Controls.Add(this.groupBoxNoun2);
            this.Name = "Form1";
            this.Text = "Построитель предложений";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxNoun2.ResumeLayout(false);
            this.groupBoxNoun2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxNoun2;
        private System.Windows.Forms.RadioButton radioButton4;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.ListBox listBoxUnion;
        private System.Windows.Forms.ComboBox comboBoxNoun1;
        private System.Windows.Forms.Button buttonBuild;
        private System.Windows.Forms.Label labelResult;
    }
}

