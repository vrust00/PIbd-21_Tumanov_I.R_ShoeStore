namespace ShoeStore.Forms
{
    partial class FormSalesChartReport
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
            labelDate = new Label();
            dateTimePickerDate = new DateTimePicker();
            labelFile = new Label();
            textBoxFilePath = new TextBox();
            buttonSelectFile = new Button();
            buttonMake = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(20, 25);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(46, 20);
            labelDate.TabIndex = 0;
            labelDate.Text = "Дата:";
            // 
            // dateTimePickerDate
            // 
            dateTimePickerDate.Format = DateTimePickerFormat.Short;
            dateTimePickerDate.Location = new Point(100, 22);
            dateTimePickerDate.Name = "dateTimePickerDate";
            dateTimePickerDate.Size = new Size(140, 27);
            dateTimePickerDate.TabIndex = 1;
            // 
            // labelFile
            // 
            labelFile.AutoSize = true;
            labelFile.Location = new Point(20, 65);
            labelFile.Name = "labelFile";
            labelFile.Size = new Size(49, 20);
            labelFile.TabIndex = 2;
            labelFile.Text = "Файл:";
            // 
            // textBoxFilePath
            // 
            textBoxFilePath.Location = new Point(100, 62);
            textBoxFilePath.Name = "textBoxFilePath";
            textBoxFilePath.ReadOnly = true;
            textBoxFilePath.Size = new Size(210, 27);
            textBoxFilePath.TabIndex = 3;
            // 
            // buttonSelectFile
            // 
            buttonSelectFile.Location = new Point(316, 60);
            buttonSelectFile.Name = "buttonSelectFile";
            buttonSelectFile.Size = new Size(94, 30);
            buttonSelectFile.TabIndex = 4;
            buttonSelectFile.Text = "Выбрать...";
            buttonSelectFile.UseVisualStyleBackColor = true;
            buttonSelectFile.Click += buttonSelectFile_Click;
            // 
            // buttonMake
            // 
            buttonMake.Location = new Point(180, 115);
            buttonMake.Name = "buttonMake";
            buttonMake.Size = new Size(130, 30);
            buttonMake.TabIndex = 5;
            buttonMake.Text = "Сформировать";
            buttonMake.UseVisualStyleBackColor = true;
            buttonMake.Click += buttonMake_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(320, 115);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(90, 30);
            buttonCancel.TabIndex = 6;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormSalesChartReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 165);
            Controls.Add(buttonCancel);
            Controls.Add(buttonMake);
            Controls.Add(buttonSelectFile);
            Controls.Add(textBoxFilePath);
            Controls.Add(labelFile);
            Controls.Add(dateTimePickerDate);
            Controls.Add(labelDate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSalesChartReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Диаграмма продаж за дату (PDF)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelDate;
        private DateTimePicker dateTimePickerDate;
        private Label labelFile;
        private TextBox textBoxFilePath;
        private Button buttonSelectFile;
        private Button buttonMake;
        private Button buttonCancel;
    }
}
