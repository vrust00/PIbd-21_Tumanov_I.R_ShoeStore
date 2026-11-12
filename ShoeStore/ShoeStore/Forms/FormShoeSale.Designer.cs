namespace ShoeStore.Forms
{
    partial class FormShoeSale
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
            labelShoe = new Label();
            comboBoxShoe = new ComboBox();
            labelEmployee = new Label();
            comboBoxEmployee = new ComboBox();
            labelSize = new Label();
            numericUpDownSize = new NumericUpDown();
            labelCount = new Label();
            numericUpDownCount = new NumericUpDown();
            buttonSave = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCount).BeginInit();
            SuspendLayout();
            // 
            // labelShoe
            // 
            labelShoe.AutoSize = true;
            labelShoe.Location = new Point(20, 25);
            labelShoe.Name = "labelShoe";
            labelShoe.Size = new Size(56, 20);
            labelShoe.TabIndex = 0;
            labelShoe.Text = "Обувь:";
            // 
            // comboBoxShoe
            // 
            comboBoxShoe.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxShoe.FormattingEnabled = true;
            comboBoxShoe.Location = new Point(130, 22);
            comboBoxShoe.Name = "comboBoxShoe";
            comboBoxShoe.Size = new Size(250, 28);
            comboBoxShoe.TabIndex = 1;
            // 
            // labelEmployee
            // 
            labelEmployee.AutoSize = true;
            labelEmployee.Location = new Point(20, 65);
            labelEmployee.Name = "labelEmployee";
            labelEmployee.Size = new Size(86, 20);
            labelEmployee.TabIndex = 2;
            labelEmployee.Text = "Сотрудник:";
            // 
            // comboBoxEmployee
            // 
            comboBoxEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxEmployee.FormattingEnabled = true;
            comboBoxEmployee.Location = new Point(130, 62);
            comboBoxEmployee.Name = "comboBoxEmployee";
            comboBoxEmployee.Size = new Size(250, 28);
            comboBoxEmployee.TabIndex = 3;
            // 
            // labelSize
            // 
            labelSize.AutoSize = true;
            labelSize.Location = new Point(20, 105);
            labelSize.Name = "labelSize";
            labelSize.Size = new Size(66, 20);
            labelSize.TabIndex = 4;
            labelSize.Text = "Размер:";
            // 
            // numericUpDownSize
            // 
            numericUpDownSize.Location = new Point(130, 102);
            numericUpDownSize.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            numericUpDownSize.Minimum = new decimal(new int[] { 15, 0, 0, 0 });
            numericUpDownSize.Name = "numericUpDownSize";
            numericUpDownSize.Size = new Size(250, 27);
            numericUpDownSize.TabIndex = 5;
            numericUpDownSize.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // labelCount
            // 
            labelCount.AutoSize = true;
            labelCount.Location = new Point(20, 145);
            labelCount.Name = "labelCount";
            labelCount.Size = new Size(93, 20);
            labelCount.TabIndex = 6;
            labelCount.Text = "Количество:";
            // 
            // numericUpDownCount
            // 
            numericUpDownCount.Location = new Point(130, 142);
            numericUpDownCount.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDownCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownCount.Name = "numericUpDownCount";
            numericUpDownCount.Size = new Size(250, 27);
            numericUpDownCount.TabIndex = 7;
            numericUpDownCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(190, 190);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(90, 30);
            buttonSave.TabIndex = 8;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(290, 190);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(90, 30);
            buttonCancel.TabIndex = 9;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormShoeSale
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 240);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(numericUpDownCount);
            Controls.Add(labelCount);
            Controls.Add(numericUpDownSize);
            Controls.Add(labelSize);
            Controls.Add(comboBoxEmployee);
            Controls.Add(labelEmployee);
            Controls.Add(comboBoxShoe);
            Controls.Add(labelShoe);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormShoeSale";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Продажа";
            ((System.ComponentModel.ISupportInitialize)numericUpDownSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelShoe;
        private ComboBox comboBoxShoe;
        private Label labelEmployee;
        private ComboBox comboBoxEmployee;
        private Label labelSize;
        private NumericUpDown numericUpDownSize;
        private Label labelCount;
        private NumericUpDown numericUpDownCount;
        private Button buttonSave;
        private Button buttonCancel;
    }
}
