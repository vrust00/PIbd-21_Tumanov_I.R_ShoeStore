using Unity;
using ShoeStore.Repositories;

namespace ShoeStore.Forms
{
    public partial class FormShoeArrivals : Form
    {
        private readonly IUnityContainer _container;
        private readonly IShoeArrivalRepository _shoeArrivalRepository;

        public FormShoeArrivals(IUnityContainer container, IShoeArrivalRepository shoeArrivalRepository)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _shoeArrivalRepository = shoeArrivalRepository ?? throw new ArgumentNullException(nameof(shoeArrivalRepository));

            LoadList();
        }

        private void LoadList()
        {
            dataGridViewData.DataSource = _shoeArrivalRepository.ReadShoeArrivals().ToList();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormShoeArrival>().ShowDialog();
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
                    _shoeArrivalRepository.DeleteShoeArrival(id);
                    LoadList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении поступления: " + ex.Message, "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

