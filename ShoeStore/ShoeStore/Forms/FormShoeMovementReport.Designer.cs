namespace ShoeStore.Forms
{
    partial class FormShoeMovementReport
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
            labelDateFrom = new Label();
            dateTimePickerFrom = new DateTimePicker();
            labelDateTo = new Label();
            dateTimePickerTo = new DateTimePicker();
            labelFile = new Label();
            textBoxFilePath = new TextBox();
            buttonSelectFile = new Button();
            buttonMake = new Button();
            buttonCancel = new Button();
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
            comboBoxShoe.Location = new Point(120, 22);
            comboBoxShoe.Name = "comboBoxShoe";
            comboBoxShoe.Size = new Size(300, 28);
            comboBoxShoe.TabIndex = 1;
            // 
            // labelDateFrom
            // 
            labelDateFrom.AutoSize = true;
            labelDateFrom.Location = new Point(20, 65);
            labelDateFrom.Name = "labelDateFrom";
            labelDateFrom.Size = new Size(64, 20);
            labelDateFrom.TabIndex = 2;
            labelDateFrom.Text = "С даты:";
            // 
            // dateTimePickerFrom
            // 
            dateTimePickerFrom.Format = DateTimePickerFormat.Short;
            dateTimePickerFrom.Location = new Point(120, 62);
            dateTimePickerFrom.Name = "dateTimePickerFrom";
            dateTimePickerFrom.Size = new Size(140, 27);
            dateTimePickerFrom.TabIndex = 3;
            // 
            // labelDateTo
            // 
            labelDateTo.AutoSize = true;
            labelDateTo.Location = new Point(20, 105);
            labelDateTo.Name = "labelDateTo";
            labelDateTo.Size = new Size(71, 20);
            labelDateTo.TabIndex = 4;
            labelDateTo.Text = "По дату:";
            // 
            // dateTimePickerTo
            // 
            dateTimePickerTo.Format = DateTimePickerFormat.Short;
            dateTimePickerTo.Location = new Point(120, 102);
            dateTimePickerTo.Name = "dateTimePickerTo";
            dateTimePickerTo.Size = new Size(140, 27);
            dateTimePickerTo.TabIndex = 5;
            // 
            // labelFile
            // 
            labelFile.AutoSize = true;
            labelFile.Location = new Point(20, 145);
            labelFile.Name = "labelFile";
            labelFile.Size = new Size(49, 20);
            labelFile.TabIndex = 6;
            labelFile.Text = "Файл:";
            // 
            // textBoxFilePath
            // 
            textBoxFilePath.Location = new Point(120, 142);
            textBoxFilePath.Name = "textBoxFilePath";
            textBoxFilePath.ReadOnly = true;
            textBoxFilePath.Size = new Size(200, 27);
            textBoxFilePath.TabIndex = 7;
            // 
            // buttonSelectFile
            // 
            buttonSelectFile.Location = new Point(326, 140);
            buttonSelectFile.Name = "buttonSelectFile";
            buttonSelectFile.Size = new Size(94, 30);
            buttonSelectFile.TabIndex = 8;
            buttonSelectFile.Text = "Выбрать...";
            buttonSelectFile.UseVisualStyleBackColor = true;
            buttonSelectFile.Click += buttonSelectFile_Click;
            // 
            // buttonMake
            // 
            buttonMake.Location = new Point(190, 195);
            buttonMake.Name = "buttonMake";
            buttonMake.Size = new Size(130, 30);
            buttonMake.TabIndex = 9;
            buttonMake.Text = "Сформировать";
            buttonMake.UseVisualStyleBackColor = true;
            buttonMake.Click += buttonMake_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(330, 195);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(90, 30);
            buttonCancel.TabIndex = 10;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormShoeMovementReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(445, 245);
            Controls.Add(buttonCancel);
            Controls.Add(buttonMake);
            Controls.Add(buttonSelectFile);
            Controls.Add(textBoxFilePath);
            Controls.Add(labelFile);
            Controls.Add(dateTimePickerTo);
            Controls.Add(labelDateTo);
            Controls.Add(dateTimePickerFrom);
            Controls.Add(labelDateFrom);
            Controls.Add(comboBoxShoe);
            Controls.Add(labelShoe);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormShoeMovementReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Движение обуви за период (Excel)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelShoe;
        private ComboBox comboBoxShoe;
        private Label labelDateFrom;
        private DateTimePicker dateTimePickerFrom;
        private Label labelDateTo;
        private DateTimePicker dateTimePickerTo;
        private Label labelFile;
        private TextBox textBoxFilePath;
        private Button buttonSelectFile;
        private Button buttonMake;
        private Button buttonCancel;
    }
}
