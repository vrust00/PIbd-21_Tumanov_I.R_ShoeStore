using ShoeStore.Entities;
using ShoeStore.Repositories;
using System.ComponentModel;

using System.Windows.Forms;

namespace ShoeStore.Forms
{
    public partial class FormManufacturer : Form
    {
        private readonly IManufacturerRepository _manufacturerRepository;
        private int? _manufacturerId;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public int Id
        {
            get => _manufacturerId ?? 0;
            set
            {
                var manufacturer = _manufacturerRepository.ReadManufacturerById(value);
                if (manufacturer == null) return;

                textBoxName.Text = manufacturer.Name;
                _manufacturerId = value;
            }
        }

        public FormManufacturer(IManufacturerRepository manufacturerRepository)
        {
            InitializeComponent();
            _manufacturerRepository = manufacturerRepository ?? throw new ArgumentNullException(nameof(manufacturerRepository));
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Заполните название производителя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var newManufacturer = Manufacturer.CreateEntity(_manufacturerId ?? 0, textBoxName.Text);

            if (_manufacturerId.HasValue)
                _manufacturerRepository.UpdateManufacturer(newManufacturer);
            else
                _manufacturerRepository.CreateManufacturer(newManufacturer);

            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
