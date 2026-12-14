using ShoeStore.Entities;
using ShoeStore.Repositories;

namespace ShoeStore.Forms
{
    public partial class FormShoeArrival : Form
    {
        private readonly IShoeArrivalRepository _shoeArrivalRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IShoeRepository _shoeRepository;

        public FormShoeArrival(IShoeArrivalRepository shoeArrivalRepository,
            IEmployeeRepository employeeRepository,
            IShoeRepository shoeRepository)
        {
            InitializeComponent();
            _shoeArrivalRepository = shoeArrivalRepository ?? throw new ArgumentNullException(nameof(shoeArrivalRepository));
            _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));
            _shoeRepository = shoeRepository ?? throw new ArgumentNullException(nameof(shoeRepository));

            var employees = _employeeRepository.ReadEmployees().ToList();
            comboBoxEmployee.DataSource = employees;
            comboBoxEmployee.DisplayMember = "LastName";
            comboBoxEmployee.ValueMember = "Id";

            var shoes = _shoeRepository.ReadShoes().ToList();

            var columnShoe = (DataGridViewComboBoxColumn)dataGridViewItems.Columns["ColumnShoe"];
            columnShoe.DataSource = shoes;
            columnShoe.DisplayMember = "Name";
            columnShoe.ValueMember = "Id";
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (comboBoxEmployee.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var rawItems = new List<(int ShoeId, int Size, int Count)>();
            foreach (DataGridViewRow row in dataGridViewItems.Rows)
            {
                if (row.IsNewRow || row.Cells["ColumnShoe"].Value == null) continue;

                int shoeId = Convert.ToInt32(row.Cells["ColumnShoe"].Value);
                if (!int.TryParse(Convert.ToString(row.Cells["ColumnSize"].Value), out int size) ||
                    !int.TryParse(Convert.ToString(row.Cells["ColumnCount"].Value), out int count))
                {
                    continue;
                }

                if (size <= 0 || count <= 0) continue;

                rawItems.Add((shoeId, size, count));
            }

            var items = rawItems
                .GroupBy(x => new { x.ShoeId, x.Size })
                .Select(g => ShoeArrivalItem.CreateElement(0, g.Key.ShoeId, g.Key.Size, g.Sum(x => x.Count)))
                .ToList();

            if (items.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну позицию товара!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var arrival = ShoeArrival.CreateOperation(
                0,
                (int)comboBoxEmployee.SelectedValue!,
                items);

            _shoeArrivalRepository.CreateShoeArrival(arrival);
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

