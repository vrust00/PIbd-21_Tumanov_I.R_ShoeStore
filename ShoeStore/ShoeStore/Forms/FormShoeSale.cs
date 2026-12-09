using ShoeStore.Entities;
using ShoeStore.Repositories;

namespace ShoeStore.Forms
{
    public partial class FormShoeSale : Form
    {
        private readonly IShoeSaleRepository _shoeSaleRepository;
        private readonly IShoeRepository _shoeRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public FormShoeSale(IShoeSaleRepository shoeSaleRepository,
            IShoeRepository shoeRepository,
            IEmployeeRepository employeeRepository)
        {
            InitializeComponent();
            _shoeSaleRepository = shoeSaleRepository ?? throw new ArgumentNullException(nameof(shoeSaleRepository));
            _shoeRepository = shoeRepository ?? throw new ArgumentNullException(nameof(shoeRepository));
            _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));

            comboBoxShoe.DataSource = _shoeRepository.ReadShoes().ToList();
            comboBoxShoe.DisplayMember = "Name";
            comboBoxShoe.ValueMember = "Id";

            comboBoxEmployee.DataSource = _employeeRepository.ReadEmployees().ToList();
            comboBoxEmployee.DisplayMember = "LastName";
            comboBoxEmployee.ValueMember = "Id";
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (comboBoxShoe.SelectedValue == null)
            {
                MessageBox.Show("Выберите обувь!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBoxEmployee.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (numericUpDownSize.Value <= 0)
            {
                MessageBox.Show("Укажите размер!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (numericUpDownCount.Value <= 0)
            {
                MessageBox.Show("Укажите количество!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var sale = ShoeSale.CreateOperation(
                0,
                (int)comboBoxShoe.SelectedValue!,
                (int)comboBoxEmployee.SelectedValue!,
                (int)numericUpDownSize.Value,
                (int)numericUpDownCount.Value);

            _shoeSaleRepository.CreateShoeSale(sale);
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

