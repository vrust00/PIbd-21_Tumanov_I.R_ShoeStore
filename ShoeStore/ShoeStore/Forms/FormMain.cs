using Unity;

namespace ShoeStore.Forms
{
    public partial class FormMain : Form
    {
        private readonly IUnityContainer _container;

        public FormMain(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void ManufacturersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormManufacturers>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShoesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormShoes>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EmployeesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormEmployees>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShoeArrivalsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormShoeArrivals>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShoeSalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenDialog<FormShoeSales>();
        }

        private void DirectoriesReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenDialog<FormDirectoriesReport>();
        }

        private void ShoeMovementReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenDialog<FormShoeMovementReport>();
        }

        private void SalesChartReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenDialog<FormSalesChartReport>();
        }

        private void OpenDialog<TForm>() where TForm : Form
        {
            try
            {
                _container.Resolve<TForm>().ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
