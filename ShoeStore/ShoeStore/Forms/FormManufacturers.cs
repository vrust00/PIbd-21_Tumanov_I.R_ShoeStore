using Unity;
using ShoeStore.Entities;
using ShoeStore.Repositories;

namespace ShoeStore.Forms
{
    public partial class FormManufacturers : Form
    {
        private readonly IUnityContainer _container;
        private readonly IManufacturerRepository _manufacturerRepository;

        public FormManufacturers(IUnityContainer container, IManufacturerRepository manufacturerRepository)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _manufacturerRepository = manufacturerRepository ?? throw new ArgumentNullException(nameof(manufacturerRepository));

            LoadList();
        }

        private void LoadList()
        {
            dataGridViewData.DataSource = _manufacturerRepository.ReadManufacturers();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var form = _container.Resolve<FormManufacturer>();
            form.ShowDialog();
            LoadList();
        }

        private void buttonUpd_Click(object sender, EventArgs e)
        {
            if (dataGridViewData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для изменения", "Ошибка");
                return;
            }

            var form = _container.Resolve<FormManufacturer>();
            form.Id = Convert.ToInt32(dataGridViewData.SelectedRows[0].Cells["Id"].Value);
            form.ShowDialog();
            LoadList();
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            if (dataGridViewData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для удаления", "Ошибка");
                return;
            }

            if (MessageBox.Show("Удалить запись?", "Удаление", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(dataGridViewData.SelectedRows[0].Cells["Id"].Value);
                    _manufacturerRepository.DeleteManufacturer(id);
                    LoadList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Невозможно удалить запись, так как она связана с другими данными в системе.\n\n" + ex.Message, "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
