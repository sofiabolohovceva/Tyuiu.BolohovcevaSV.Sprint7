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
    public partial class FormAddSupplier_BSV : Form
    {
        public Supplier_BSV NewSupplier { get; set; }
        public FormAddSupplier_BSV()
        {
            InitializeComponent();
        }

        private void buttonSaveSupplier_BSV_Click(object sender, EventArgs e)
        {
            NewSupplier = new Supplier_BSV();

            NewSupplier.FullName = textBoxFullName_BSV.Text;
            NewSupplier.Address = textBoxAddress_BSV.Text;
            NewSupplier.Phone = textBoxPhone_BSV.Text;
            NewSupplier.SupplyCost = Convert.ToDecimal(textBoxSupplyCost_BSV.Text);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancelSupplier_BSV_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
