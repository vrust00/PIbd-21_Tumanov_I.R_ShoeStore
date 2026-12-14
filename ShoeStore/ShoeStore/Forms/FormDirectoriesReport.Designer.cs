namespace ShoeStore.Forms
{
    partial class FormDirectoriesReport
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
            checkBoxManufacturers = new CheckBox();
            checkBoxShoes = new CheckBox();
            checkBoxEmployees = new CheckBox();
            buttonMake = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // checkBoxManufacturers
            // 
            checkBoxManufacturers.AutoSize = true;
            checkBoxManufacturers.Checked = true;
            checkBoxManufacturers.CheckState = CheckState.Checked;
            checkBoxManufacturers.Location = new Point(25, 25);
            checkBoxManufacturers.Name = "checkBoxManufacturers";
            checkBoxManufacturers.Size = new Size(146, 24);
            checkBoxManufacturers.TabIndex = 0;
            checkBoxManufacturers.Text = "Производители";
            checkBoxManufacturers.UseVisualStyleBackColor = true;
            // 
            // checkBoxShoes
            // 
            checkBoxShoes.AutoSize = true;
            checkBoxShoes.Checked = true;
            checkBoxShoes.CheckState = CheckState.Checked;
            checkBoxShoes.Location = new Point(25, 60);
            checkBoxShoes.Name = "checkBoxShoes";
            checkBoxShoes.Size = new Size(76, 24);
            checkBoxShoes.TabIndex = 1;
            checkBoxShoes.Text = "Обувь";
            checkBoxShoes.UseVisualStyleBackColor = true;
            // 
            // checkBoxEmployees
            // 
            checkBoxEmployees.AutoSize = true;
            checkBoxEmployees.Checked = true;
            checkBoxEmployees.CheckState = CheckState.Checked;
            checkBoxEmployees.Location = new Point(25, 95);
            checkBoxEmployees.Name = "checkBoxEmployees";
            checkBoxEmployees.Size = new Size(118, 24);
            checkBoxEmployees.TabIndex = 2;
            checkBoxEmployees.Text = "Сотрудники";
            checkBoxEmployees.UseVisualStyleBackColor = true;
            // 
            // buttonMake
            // 
            buttonMake.Location = new Point(75, 145);
            buttonMake.Name = "buttonMake";
            buttonMake.Size = new Size(130, 30);
            buttonMake.TabIndex = 3;
            buttonMake.Text = "Сформировать";
            buttonMake.UseVisualStyleBackColor = true;
            buttonMake.Click += buttonMake_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(215, 145);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(90, 30);
            buttonCancel.TabIndex = 4;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormDirectoriesReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(330, 195);
            Controls.Add(buttonCancel);
            Controls.Add(buttonMake);
            Controls.Add(checkBoxEmployees);
            Controls.Add(checkBoxShoes);
            Controls.Add(checkBoxManufacturers);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDirectoriesReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет по справочникам (Word)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxManufacturers;
        private CheckBox checkBoxShoes;
        private CheckBox checkBoxEmployees;
        private Button buttonMake;
        private Button buttonCancel;
    }
}
