using System.ComponentModel;
using ShoeStore.Entities;
using ShoeStore.Entities.Enums;
using ShoeStore.Repositories;

namespace ShoeStore.Forms
{
    public partial class FormEmployee : Form
    {
        private readonly IEmployeeRepository _employeeRepository;
        private int? _employeeId;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public int Id
        {
            get => _employeeId ?? 0;
            set
            {
                var employee = _employeeRepository.ReadEmployeeById(value);
                if (employee == null) return;

                textBoxFirstName.Text = employee.FirstName;
                textBoxLastName.Text = employee.LastName;
                comboBoxPost.SelectedItem = employee.Post;
                _employeeId = value;
            }
        }

        public FormEmployee(IEmployeeRepository employeeRepository)
        {
            InitializeComponent();
            _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));

            comboBoxPost.DataSource = Enum.GetValues<EmployeePost>();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxFirstName.Text) || string.IsNullOrWhiteSpace(textBoxLastName.Text))
            {
                MessageBox.Show("Заполните имя и фамилию!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBoxPost.SelectedItem == null)
            {
                MessageBox.Show("Выберите должность!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var employee = Employee.CreateEntity(
                _employeeId ?? 0,
                textBoxFirstName.Text,
                textBoxLastName.Text,
                (EmployeePost)comboBoxPost.SelectedItem!);

            if (_employeeId.HasValue)
                _employeeRepository.UpdateEmployee(employee);
            else
                _employeeRepository.CreateEmployee(employee);

            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

