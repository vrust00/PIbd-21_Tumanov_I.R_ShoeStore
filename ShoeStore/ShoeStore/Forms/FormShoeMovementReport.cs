using ShoeStore.Reports;
using ShoeStore.Repositories;

namespace ShoeStore.Forms
{
    public partial class FormShoeMovementReport : Form
    {
        private readonly TableReport _tableReport;
        private readonly IShoeRepository _shoeRepository;

        public FormShoeMovementReport(TableReport tableReport, IShoeRepository shoeRepository)
        {
            InitializeComponent();
            _tableReport = tableReport ?? throw new ArgumentNullException(nameof(tableReport));
            _shoeRepository = shoeRepository ?? throw new ArgumentNullException(nameof(shoeRepository));

            comboBoxShoe.DataSource = _shoeRepository.ReadShoes().ToList();
            comboBoxShoe.DisplayMember = "Name";
            comboBoxShoe.ValueMember = "Id";

            dateTimePickerFrom.Value = DateTime.Today.AddDays(-30);
            dateTimePickerTo.Value = DateTime.Today;
        }

        private void buttonSelectFile_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Xlsx Files | *.xlsx",
                FileName = "Движение_обуви.xlsx"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                textBoxFilePath.Text = sfd.FileName;
            }
        }

        private void buttonMake_Click(object sender, EventArgs e)
        {
            if (comboBoxShoe.SelectedValue == null)
            {
                MessageBox.Show("Выберите обувь!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dateTimePickerFrom.Value.Date > dateTimePickerTo.Value.Date)
            {
                MessageBox.Show("Дата начала периода не может быть больше даты окончания!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxFilePath.Text))
            {
                MessageBox.Show("Выберите файл для сохранения отчета!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int shoeId = (int)comboBoxShoe.SelectedValue;
            if (_tableReport.CreateReport(textBoxFilePath.Text, shoeId, dateTimePickerFrom.Value, dateTimePickerTo.Value))
            {
                MessageBox.Show("Отчет успешно сформирован!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            else
            {
                MessageBox.Show("Ошибка при формировании отчета!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
