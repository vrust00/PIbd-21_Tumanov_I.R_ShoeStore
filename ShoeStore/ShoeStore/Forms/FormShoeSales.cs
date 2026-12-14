using Unity;
using ShoeStore.Repositories;

namespace ShoeStore.Forms
{
    public partial class FormShoeSales : Form
    {
        private readonly IUnityContainer _container;
        private readonly IShoeSaleRepository _shoeSaleRepository;

        public FormShoeSales(IUnityContainer container, IShoeSaleRepository shoeSaleRepository)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _shoeSaleRepository = shoeSaleRepository ?? throw new ArgumentNullException(nameof(shoeSaleRepository));

            LoadList();
        }

        private void LoadList()
        {
            dataGridViewData.DataSource = _shoeSaleRepository.ReadShoeSales().ToList();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _container.Resolve<FormShoeSale>().ShowDialog();
                LoadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

