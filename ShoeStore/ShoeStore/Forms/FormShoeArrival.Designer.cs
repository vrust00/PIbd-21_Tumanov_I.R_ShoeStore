namespace ShoeStore.Forms
{
    partial class FormShoeArrival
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
            labelEmployee = new Label();
            comboBoxEmployee = new ComboBox();
            labelItems = new Label();
            dataGridViewItems = new DataGridView();
            ColumnShoe = new DataGridViewComboBoxColumn();
            ColumnSize = new DataGridViewTextBoxColumn();
            ColumnCount = new DataGridViewTextBoxColumn();
            buttonSave = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewItems).BeginInit();
            SuspendLayout();
            // 
            // labelEmployee
            // 
            labelEmployee.AutoSize = true;
            labelEmployee.Location = new Point(20, 25);
            labelEmployee.Name = "labelEmployee";
            labelEmployee.Size = new Size(86, 20);
            labelEmployee.TabIndex = 0;
            labelEmployee.Text = "Сотрудник:";
            // 
            // comboBoxEmployee
            // 
            comboBoxEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxEmployee.FormattingEnabled = true;
            comboBoxEmployee.Location = new Point(130, 22);
            comboBoxEmployee.Name = "comboBoxEmployee";
            comboBoxEmployee.Size = new Size(350, 28);
            comboBoxEmployee.TabIndex = 1;
            // 
            // labelItems
            // 
            labelItems.AutoSize = true;
            labelItems.Location = new Point(20, 65);
            labelItems.Name = "labelItems";
            labelItems.Size = new Size(62, 20);
            labelItems.TabIndex = 2;
            labelItems.Text = "Товары:";
            // 
            // dataGridViewItems
            // 
            dataGridViewItems.AllowUserToDeleteRows = true;
            dataGridViewItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewItems.Columns.AddRange(new DataGridViewColumn[] { ColumnShoe, ColumnSize, ColumnCount });
            dataGridViewItems.Location = new Point(20, 90);
            dataGridViewItems.Name = "dataGridViewItems";
            dataGridViewItems.RowHeadersWidth = 51;
            dataGridViewItems.Size = new Size(460, 220);
            dataGridViewItems.TabIndex = 3;
            // 
            // ColumnShoe
            // 
            ColumnShoe.HeaderText = "Обувь";
            ColumnShoe.Name = "ColumnShoe";
            // 
            // ColumnSize
            // 
            ColumnSize.HeaderText = "Размер";
            ColumnSize.Name = "ColumnSize";
            // 
            // ColumnCount
            // 
            ColumnCount.HeaderText = "Количество";
            ColumnCount.Name = "ColumnCount";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(290, 325);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(90, 30);
            buttonSave.TabIndex = 4;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(390, 325);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(90, 30);
            buttonCancel.TabIndex = 5;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormShoeArrival
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 370);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(dataGridViewItems);
            Controls.Add(labelItems);
            Controls.Add(comboBoxEmployee);
            Controls.Add(labelEmployee);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormShoeArrival";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Поступление товара";
            ((System.ComponentModel.ISupportInitialize)dataGridViewItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelEmployee;
        private ComboBox comboBoxEmployee;
        private Label labelItems;
        private DataGridView dataGridViewItems;
        private DataGridViewComboBoxColumn ColumnShoe;
        private DataGridViewTextBoxColumn ColumnSize;
        private DataGridViewTextBoxColumn ColumnCount;
        private Button buttonSave;
        private Button buttonCancel;
    }
}
