using Unity;
using ShoeStore.Repositories;

namespace ShoeStore.Forms
{
    public partial class FormEmployees : Form
    {
        private readonly IUnityContainer _container;
        private readonly IEmployeeRepository _employeeRepository;

        public FormEmployees(IUnityContainer container, IEmployeeRepository employeeRepository)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));

            LoadList();
        }

        private void LoadList()
        {
            dataGridViewData.DataSource = _employeeRepository.ReadEmployees().ToList();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormEmployee>().ShowDialog();
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonUpd_Click(object sender, EventArgs e)
        {
            if (dataGridViewData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для изменения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var form = _container.Resolve<FormEmployee>();
                form.Id = Convert.ToInt32(dataGridViewData.SelectedRows[0].Cells["Id"].Value);
                form.ShowDialog();
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            if (dataGridViewData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для удаления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Удалить запись?", "Удаление", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(dataGridViewData.SelectedRows[0].Cells["Id"].Value);
                    _employeeRepository.DeleteEmployee(id);
                    LoadList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Невозможно удалить сотрудника, так как с ним связаны операции (поступления или продажи).\n\n" + ex.Message, "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

