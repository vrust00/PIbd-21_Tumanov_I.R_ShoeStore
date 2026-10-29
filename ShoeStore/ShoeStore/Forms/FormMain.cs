using Unity;

namespace ShoeStore.Forms
{
    public partial class FormMain : Form
    {
        private readonly IUnityContainer _container;

        public FormMain(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void ПроизводителиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Пример вызова формы списка производителей
            // _container.Resolve<FormManufacturers>().ShowDialog();
        }

        private void ОбувьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // _container.Resolve<FormShoes>().ShowDialog();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void справочникиToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}