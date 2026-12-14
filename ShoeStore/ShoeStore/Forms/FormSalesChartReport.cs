using ShoeStore.Reports;

namespace ShoeStore.Forms
{
    public partial class FormSalesChartReport : Form
    {
        private readonly ChartReport _chartReport;

        public FormSalesChartReport(ChartReport chartReport)
        {
            InitializeComponent();
            _chartReport = chartReport ?? throw new ArgumentNullException(nameof(chartReport));
            dateTimePickerDate.Value = DateTime.Today;
        }

        private void buttonSelectFile_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Pdf Files | *.pdf",
                FileName = "Диаграмма_продаж.pdf"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                textBoxFilePath.Text = sfd.FileName;
            }
        }

        private void buttonMake_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxFilePath.Text))
            {
                MessageBox.Show("Выберите файл для сохранения отчета!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_chartReport.CreateReport(textBoxFilePath.Text, dateTimePickerDate.Value))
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
