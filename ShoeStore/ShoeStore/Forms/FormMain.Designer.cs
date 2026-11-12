namespace ShoeStore.Forms
{
    partial class FormMain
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
            menuStripMain = new MenuStrip();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            производителиToolStripMenuItem = new ToolStripMenuItem();
            обувьToolStripMenuItem = new ToolStripMenuItem();
            сотрудникиToolStripMenuItem = new ToolStripMenuItem();
            операцииToolStripMenuItem = new ToolStripMenuItem();
            поступлениеТовараToolStripMenuItem = new ToolStripMenuItem();
            продажиToolStripMenuItem = new ToolStripMenuItem();
            отчетыToolStripMenuItem = new ToolStripMenuItem();
            menuStripMain.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripMain
            // 
            menuStripMain.ImageScalingSize = new Size(20, 20);
            menuStripMain.Items.AddRange(new ToolStripItem[] { справочникиToolStripMenuItem, операцииToolStripMenuItem, отчетыToolStripMenuItem });
            menuStripMain.Location = new Point(0, 0);
            menuStripMain.Name = "menuStripMain";
            menuStripMain.Size = new Size(800, 28);
            menuStripMain.TabIndex = 0;
            // 
            // справочникиToolStripMenuItem
            // 
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { производителиToolStripMenuItem, обувьToolStripMenuItem, сотрудникиToolStripMenuItem });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(117, 24);
            справочникиToolStripMenuItem.Text = "Справочники";
            // 
            // производителиToolStripMenuItem
            // 
            производителиToolStripMenuItem.Name = "производителиToolStripMenuItem";
            производителиToolStripMenuItem.Size = new Size(200, 26);
            производителиToolStripMenuItem.Text = "Производители";
            производителиToolStripMenuItem.Click += ManufacturersToolStripMenuItem_Click;
            // 
            // обувьToolStripMenuItem
            // 
            обувьToolStripMenuItem.Name = "обувьToolStripMenuItem";
            обувьToolStripMenuItem.Size = new Size(200, 26);
            обувьToolStripMenuItem.Text = "Обувь";
            обувьToolStripMenuItem.Click += ShoesToolStripMenuItem_Click;
            // 
            // сотрудникиToolStripMenuItem
            // 
            сотрудникиToolStripMenuItem.Name = "сотрудникиToolStripMenuItem";
            сотрудникиToolStripMenuItem.Size = new Size(200, 26);
            сотрудникиToolStripMenuItem.Text = "Сотрудники";
            сотрудникиToolStripMenuItem.Click += EmployeesToolStripMenuItem_Click;
            // 
            // операцииToolStripMenuItem
            // 
            операцииToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { поступлениеТовараToolStripMenuItem, продажиToolStripMenuItem });
            операцииToolStripMenuItem.Name = "операцииToolStripMenuItem";
            операцииToolStripMenuItem.Size = new Size(95, 24);
            операцииToolStripMenuItem.Text = "Операции";
            // 
            // поступлениеТовараToolStripMenuItem
            // 
            поступлениеТовараToolStripMenuItem.Name = "поступлениеТовараToolStripMenuItem";
            поступлениеТовараToolStripMenuItem.Size = new Size(235, 26);
            поступлениеТовараToolStripMenuItem.Text = "Поступление товара";
            поступлениеТовараToolStripMenuItem.Click += ShoeArrivalsToolStripMenuItem_Click;
            // 
            // продажиToolStripMenuItem
            // 
            продажиToolStripMenuItem.Name = "продажиToolStripMenuItem";
            продажиToolStripMenuItem.Size = new Size(235, 26);
            продажиToolStripMenuItem.Text = "Продажи";
            продажиToolStripMenuItem.Click += ShoeSalesToolStripMenuItem_Click;
            // 
            // отчетыToolStripMenuItem
            // 
            отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            отчетыToolStripMenuItem.Size = new Size(73, 24);
            отчетыToolStripMenuItem.Text = "Отчеты";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStripMain);
            MainMenuStrip = menuStripMain;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Обувной магазин";
            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripMain;
        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem производителиToolStripMenuItem;
        private ToolStripMenuItem обувьToolStripMenuItem;
        private ToolStripMenuItem сотрудникиToolStripMenuItem;
        private ToolStripMenuItem операцииToolStripMenuItem;
        private ToolStripMenuItem поступлениеТовараToolStripMenuItem;
        private ToolStripMenuItem продажиToolStripMenuItem;
        private ToolStripMenuItem отчетыToolStripMenuItem;
    }
}