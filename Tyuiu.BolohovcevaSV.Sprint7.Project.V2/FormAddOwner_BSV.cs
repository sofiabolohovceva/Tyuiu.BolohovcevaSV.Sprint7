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
    public partial class FormAddOwner_BSV : Form
    {
        public FormAddOwner_BSV()
        {
            InitializeComponent();
        }

        public Owner_BSV NewOwner { get; set; }

        private void buttonSaveOwner_BSV_Click(object sender, EventArgs e)
        {
            NewOwner = new Owner_BSV();

            NewOwner.FullName = textBoxFullName_BSV.Text;
            NewOwner.Address = textBoxAddress_BSV.Text;
            NewOwner.Phone = textBoxPhone_BSV.Text;
            NewOwner.Capital = Convert.ToDecimal(textBoxCapital_BSV.Text);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancelOwner_BSV_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
