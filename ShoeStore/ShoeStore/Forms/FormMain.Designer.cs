namespace ShoeStore.Forms
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            MainMenuStrip = new MenuStrip();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            производителиToolStripMenuItem = new ToolStripMenuItem();
            обувьToolStripMenuItem = new ToolStripMenuItem();
            сотрудникиToolStripMenuItem = new ToolStripMenuItem();
            операцииToolStripMenuItem = new ToolStripMenuItem();
            отчетыToolStripMenuItem = new ToolStripMenuItem();
            поступлениеТовараToolStripMenuItem1 = new ToolStripMenuItem();
            продажиToolStripMenuItem1 = new ToolStripMenuItem();
            поступлениеТовараToolStripMenuItem = new ToolStripMenuItem();
            продажиToolStripMenuItem = new ToolStripMenuItem();
            отчетыToolStripMenuItem1 = new ToolStripMenuItem();
            MainMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // MainMenuStrip
            // 
            MainMenuStrip.ImageScalingSize = new Size(20, 20);
            MainMenuStrip.Items.AddRange(new ToolStripItem[] { справочникиToolStripMenuItem, операцииToolStripMenuItem, отчетыToolStripMenuItem, отчетыToolStripMenuItem1 });
            MainMenuStrip.Location = new Point(0, 0);
            MainMenuStrip.Name = "MainMenuStrip";
            MainMenuStrip.Size = new Size(1030, 28);
            MainMenuStrip.TabIndex = 0;
            MainMenuStrip.Text = "MainMenuStrip";
            MainMenuStrip.ItemClicked += menuStrip1_ItemClicked;
            // 
            // справочникиToolStripMenuItem
            // 
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { производителиToolStripMenuItem, обувьToolStripMenuItem, сотрудникиToolStripMenuItem });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(117, 24);
            справочникиToolStripMenuItem.Text = "Справочники";
            справочникиToolStripMenuItem.Click += справочникиToolStripMenuItem_Click;
            // 
            // производителиToolStripMenuItem
            // 
            производителиToolStripMenuItem.Name = "производителиToolStripMenuItem";
            производителиToolStripMenuItem.Size = new Size(224, 26);
            производителиToolStripMenuItem.Text = "Производители";
            // 
            // обувьToolStripMenuItem
            // 
            обувьToolStripMenuItem.Name = "обувьToolStripMenuItem";
            обувьToolStripMenuItem.Size = new Size(224, 26);
            обувьToolStripMenuItem.Text = "Обувь";
            // 
            // сотрудникиToolStripMenuItem
            // 
            сотрудникиToolStripMenuItem.Name = "сотрудникиToolStripMenuItem";
            сотрудникиToolStripMenuItem.Size = new Size(224, 26);
            сотрудникиToolStripMenuItem.Text = "Сотрудники";
            // 
            // операцииToolStripMenuItem
            // 
            операцииToolStripMenuItem.Name = "операцииToolStripMenuItem";
            операцииToolStripMenuItem.Size = new Size(14, 24);
            // 
            // отчетыToolStripMenuItem
            // 
            отчетыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { поступлениеТовараToolStripMenuItem1, продажиToolStripMenuItem1 });
            отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            отчетыToolStripMenuItem.Size = new Size(95, 24);
            отчетыToolStripMenuItem.Text = "Операции";
            // 
            // поступлениеТовараToolStripMenuItem1
            // 
            поступлениеТовараToolStripMenuItem1.Name = "поступлениеТовараToolStripMenuItem1";
            поступлениеТовараToolStripMenuItem1.Size = new Size(235, 26);
            поступлениеТовараToolStripMenuItem1.Text = "Поступление товара";
            // 
            // продажиToolStripMenuItem1
            // 
            продажиToolStripMenuItem1.Name = "продажиToolStripMenuItem1";
            продажиToolStripMenuItem1.Size = new Size(235, 26);
            продажиToolStripMenuItem1.Text = "Продажи";
            // 
            // поступлениеТовараToolStripMenuItem
            // 
            поступлениеТовараToolStripMenuItem.Name = "поступлениеТовараToolStripMenuItem";
            поступлениеТовараToolStripMenuItem.Size = new Size(235, 26);
            поступлениеТовараToolStripMenuItem.Text = "Поступление товара";
            // 
            // продажиToolStripMenuItem
            // 
            продажиToolStripMenuItem.Name = "продажиToolStripMenuItem";
            продажиToolStripMenuItem.Size = new Size(235, 26);
            продажиToolStripMenuItem.Text = "Продажи";
            // 
            // отчетыToolStripMenuItem1
            // 
            отчетыToolStripMenuItem1.Name = "отчетыToolStripMenuItem1";
            отчетыToolStripMenuItem1.Size = new Size(73, 24);
            отчетыToolStripMenuItem1.Text = "Отчеты";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1030, 515);
            Controls.Add(MainMenuStrip);
            Name = "FormMain";
            Text = "FormMain";
            MainMenuStrip.ResumeLayout(false);
            MainMenuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip MainMenuStrip;
        private ToolStripMenuItem операцииToolStripMenuItem;
        private ToolStripMenuItem отчетыToolStripMenuItem;
        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem производителиToolStripMenuItem;
        private ToolStripMenuItem обувьToolStripMenuItem;
        private ToolStripMenuItem сотрудникиToolStripMenuItem;
        private ToolStripMenuItem поступлениеТовараToolStripMenuItem;
        private ToolStripMenuItem продажиToolStripMenuItem;
        private ToolStripMenuItem поступлениеТовараToolStripMenuItem1;
        private ToolStripMenuItem продажиToolStripMenuItem1;
        private ToolStripMenuItem отчетыToolStripMenuItem1;
    }
}