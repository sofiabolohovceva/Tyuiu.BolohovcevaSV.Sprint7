using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.BolohovcevaSV.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.BolohovcevaSV.Sprint7.Project.V2
{
    public partial class FormAddStore_BSV : Form
    {
        public Store_BSV NewStore { get; private set; } = new Store_BSV();
        public FormAddStore_BSV()
        {
            InitializeComponent();
        }

        private void buttonSaveStore_BSV_Click(object sender, EventArgs e)
        {
            decimal revenue;

            if (decimal.TryParse(textBoxRevenue_BSV.Text, out revenue) == false)
            {
                MessageBox.Show("Введите корректную выручку!");
                return;
            }

            NewStore.Name = textBoxName_BSV.Text;
            NewStore.Address = textBoxAddress_BSV.Text;
            NewStore.OwnerName = textBoxOwner_BSV.Text;
            NewStore.Phone = textBoxPhone_BSV.Text;
            NewStore.Revenue = revenue;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancelStore_BSV_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

}
