using System.ComponentModel;
using ShoeStore.Entities;
using ShoeStore.Entities.Enums;
using ShoeStore.Repositories;

using System.Windows.Forms;

namespace ShoeStore.Forms
{
    public partial class FormShoe : Form
    {
        private readonly IShoeRepository _shoeRepository;
        private readonly IManufacturerRepository _manufacturerRepository;
        private int? _shoeId;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public int Id
        {
            get => _shoeId ?? 0;
            set
            {
                var shoe = _shoeRepository.ReadShoeById(value);
                if (shoe == null) return;

                textBoxName.Text = shoe.Name;
                numericUpDownPrice.Value = shoe.Price;
                comboBoxManufacturer.SelectedValue = shoe.ManufacturerId;

                foreach (int i in checkedListBoxCategory.Items.Cast<object>()
                    .Select((item, index) => new { item, index })
                    .Where(x => shoe.Category.HasFlag((ShoeCategory)checkedListBoxCategory.Items[x.index]))
                    .Select(x => x.index))
                {
                    checkedListBoxCategory.SetItemChecked(i, true);
                }

                _shoeId = value;
            }
        }

        public FormShoe(IShoeRepository shoeRepository, IManufacturerRepository manufacturerRepository)
        {
            InitializeComponent();
            _shoeRepository = shoeRepository ?? throw new ArgumentNullException(nameof(shoeRepository));
            _manufacturerRepository = manufacturerRepository ?? throw new ArgumentNullException(nameof(manufacturerRepository));

            comboBoxManufacturer.DataSource = _manufacturerRepository.ReadManufacturers().ToList();
            comboBoxManufacturer.DisplayMember = "Name";
            comboBoxManufacturer.ValueMember = "Id";

            var categories = Enum.GetValues<ShoeCategory>()
                .Where(c => c != ShoeCategory.None).ToArray();
            foreach (var cat in categories)
            {
                checkedListBoxCategory.Items.Add(cat);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Заполните название обуви!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBoxManufacturer.SelectedValue == null)
            {
                MessageBox.Show("Выберите производителя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ShoeCategory category = ShoeCategory.None;
            foreach (var item in checkedListBoxCategory.CheckedItems)
            {
                category |= (ShoeCategory)item;
            }

            var shoe = Shoe.CreateEntity(
                _shoeId ?? 0,
                (int)comboBoxManufacturer.SelectedValue!,
                textBoxName.Text,
                numericUpDownPrice.Value,
                category);

            if (_shoeId.HasValue)
                _shoeRepository.UpdateShoe(shoe);
            else
                _shoeRepository.CreateShoe(shoe);

            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

