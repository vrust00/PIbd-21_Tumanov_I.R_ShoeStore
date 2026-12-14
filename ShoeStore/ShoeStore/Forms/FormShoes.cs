using Unity;
using ShoeStore.Repositories;

namespace ShoeStore.Forms
{
    public partial class FormShoes : Form
    {
        private readonly IUnityContainer _container;
        private readonly IShoeRepository _shoeRepository;

        public FormShoes(IUnityContainer container, IShoeRepository shoeRepository)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _shoeRepository = shoeRepository ?? throw new ArgumentNullException(nameof(shoeRepository));

            LoadList();
        }

        private void LoadList()
        {
            dataGridViewData.DataSource = _shoeRepository.ReadShoes().ToList();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormShoe>().ShowDialog();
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
                var form = _container.Resolve<FormShoe>();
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
                    _shoeRepository.DeleteShoe(id);
                    LoadList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Невозможно удалить обувь, так как она используется в поступлениях или продажах.\n\n" + ex.Message, "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

