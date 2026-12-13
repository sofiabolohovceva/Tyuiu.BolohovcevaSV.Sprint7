namespace Tyuiu.BolohovcevaSV.Sprint7.Project.V2
{
    public partial class FormMain_BSV : Form
    {
        public FormMain_BSV()
        {
            InitializeComponent();
        }

        private void buttonAbout_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Система управления сетью магазинов",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
