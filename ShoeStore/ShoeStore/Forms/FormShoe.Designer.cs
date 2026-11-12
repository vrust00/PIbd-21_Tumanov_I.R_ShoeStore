namespace ShoeStore.Forms
{
    partial class FormShoe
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
            labelName = new Label();
            textBoxName = new TextBox();
            labelManufacturer = new Label();
            comboBoxManufacturer = new ComboBox();
            labelPrice = new Label();
            numericUpDownPrice = new NumericUpDown();
            labelCategory = new Label();
            checkedListBoxCategory = new CheckedListBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrice).BeginInit();
            SuspendLayout();
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(20, 25);
            labelName.Name = "labelName";
            labelName.Size = new Size(80, 20);
            labelName.TabIndex = 0;
            labelName.Text = "Название:";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(150, 22);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(250, 27);
            textBoxName.TabIndex = 1;
            // 
            // labelManufacturer
            // 
            labelManufacturer.AutoSize = true;
            labelManufacturer.Location = new Point(20, 65);
            labelManufacturer.Name = "labelManufacturer";
            labelManufacturer.Size = new Size(115, 20);
            labelManufacturer.TabIndex = 2;
            labelManufacturer.Text = "Производитель:";
            // 
            // comboBoxManufacturer
            // 
            comboBoxManufacturer.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxManufacturer.FormattingEnabled = true;
            comboBoxManufacturer.Location = new Point(150, 62);
            comboBoxManufacturer.Name = "comboBoxManufacturer";
            comboBoxManufacturer.Size = new Size(250, 28);
            comboBoxManufacturer.TabIndex = 3;
            // 
            // labelPrice
            // 
            labelPrice.AutoSize = true;
            labelPrice.Location = new Point(20, 105);
            labelPrice.Name = "labelPrice";
            labelPrice.Size = new Size(48, 20);
            labelPrice.TabIndex = 4;
            labelPrice.Text = "Цена:";
            // 
            // numericUpDownPrice
            // 
            numericUpDownPrice.DecimalPlaces = 2;
            numericUpDownPrice.Location = new Point(150, 102);
            numericUpDownPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericUpDownPrice.Name = "numericUpDownPrice";
            numericUpDownPrice.Size = new Size(250, 27);
            numericUpDownPrice.TabIndex = 5;
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.Location = new Point(20, 145);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(85, 20);
            labelCategory.TabIndex = 6;
            labelCategory.Text = "Категория:";
            // 
            // checkedListBoxCategory
            // 
            checkedListBoxCategory.FormattingEnabled = true;
            checkedListBoxCategory.Location = new Point(150, 142);
            checkedListBoxCategory.Name = "checkedListBoxCategory";
            checkedListBoxCategory.Size = new Size(250, 136);
            checkedListBoxCategory.TabIndex = 7;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(200, 295);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(95, 30);
            buttonSave.TabIndex = 8;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(305, 295);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(95, 30);
            buttonCancel.TabIndex = 9;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormShoe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 340);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(checkedListBoxCategory);
            Controls.Add(labelCategory);
            Controls.Add(numericUpDownPrice);
            Controls.Add(labelPrice);
            Controls.Add(comboBoxManufacturer);
            Controls.Add(labelManufacturer);
            Controls.Add(textBoxName);
            Controls.Add(labelName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormShoe";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Обувь";
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelName;
        private TextBox textBoxName;
        private Label labelManufacturer;
        private ComboBox comboBoxManufacturer;
        private Label labelPrice;
        private NumericUpDown numericUpDownPrice;
        private Label labelCategory;
        private CheckedListBox checkedListBoxCategory;
        private Button buttonSave;
        private Button buttonCancel;
    }
}
