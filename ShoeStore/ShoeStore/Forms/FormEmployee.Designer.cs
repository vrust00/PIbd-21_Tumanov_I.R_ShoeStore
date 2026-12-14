namespace ShoeStore.Forms
{
    partial class FormEmployee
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
            labelFirstName = new Label();
            textBoxFirstName = new TextBox();
            labelLastName = new Label();
            textBoxLastName = new TextBox();
            labelPost = new Label();
            comboBoxPost = new ComboBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // labelFirstName
            // 
            labelFirstName.AutoSize = true;
            labelFirstName.Location = new Point(20, 25);
            labelFirstName.Name = "labelFirstName";
            labelFirstName.Size = new Size(42, 20);
            labelFirstName.TabIndex = 0;
            labelFirstName.Text = "Имя:";
            // 
            // textBoxFirstName
            // 
            textBoxFirstName.Location = new Point(130, 22);
            textBoxFirstName.Name = "textBoxFirstName";
            textBoxFirstName.Size = new Size(250, 27);
            textBoxFirstName.TabIndex = 1;
            // 
            // labelLastName
            // 
            labelLastName.AutoSize = true;
            labelLastName.Location = new Point(20, 65);
            labelLastName.Name = "labelLastName";
            labelLastName.Size = new Size(76, 20);
            labelLastName.TabIndex = 2;
            labelLastName.Text = "Фамилия:";
            // 
            // textBoxLastName
            // 
            textBoxLastName.Location = new Point(130, 62);
            textBoxLastName.Name = "textBoxLastName";
            textBoxLastName.Size = new Size(250, 27);
            textBoxLastName.TabIndex = 3;
            // 
            // labelPost
            // 
            labelPost.AutoSize = true;
            labelPost.Location = new Point(20, 105);
            labelPost.Name = "labelPost";
            labelPost.Size = new Size(88, 20);
            labelPost.TabIndex = 4;
            labelPost.Text = "Должность:";
            // 
            // comboBoxPost
            // 
            comboBoxPost.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPost.FormattingEnabled = true;
            comboBoxPost.Location = new Point(130, 102);
            comboBoxPost.Name = "comboBoxPost";
            comboBoxPost.Size = new Size(250, 28);
            comboBoxPost.TabIndex = 5;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(190, 150);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(90, 30);
            buttonSave.TabIndex = 6;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(290, 150);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(90, 30);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormEmployee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 200);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(comboBoxPost);
            Controls.Add(labelPost);
            Controls.Add(textBoxLastName);
            Controls.Add(labelLastName);
            Controls.Add(textBoxFirstName);
            Controls.Add(labelFirstName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormEmployee";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Сотрудник";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelFirstName;
        private TextBox textBoxFirstName;
        private Label labelLastName;
        private TextBox textBoxLastName;
        private Label labelPost;
        private ComboBox comboBoxPost;
        private Button buttonSave;
        private Button buttonCancel;
    }
}
