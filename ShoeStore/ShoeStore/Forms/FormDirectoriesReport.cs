using ShoeStore.Reports;

namespace ShoeStore.Forms
{
    public partial class FormDirectoriesReport : Form
    {
        private readonly DocReport _docReport;

        public FormDirectoriesReport(DocReport docReport)
        {
            InitializeComponent();
            _docReport = docReport ?? throw new ArgumentNullException(nameof(docReport));
        }

        private void buttonMake_Click(object sender, EventArgs e)
        {
            if (!checkBoxManufacturers.Checked && !checkBoxShoes.Checked && !checkBoxEmployees.Checked)
            {
                MessageBox.Show("Выберите хотя бы один справочник!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Docx Files | *.docx",
                FileName = "Справочники.docx"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            if (_docReport.CreateReport(
                sfd.FileName,
                checkBoxManufacturers.Checked,
                checkBoxShoes.Checked,
                checkBoxEmployees.Checked))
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
