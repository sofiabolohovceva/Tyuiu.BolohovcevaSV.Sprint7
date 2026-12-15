using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Tyuiu.BolohovcevaSV.Sprint7.Project.V2.Lib.Models;
using Tyuiu.BolohovcevaSV.Sprint7.Project.V2.Lib.Services;

namespace Tyuiu.BolohovcevaSV.Sprint7.Project.V2
{
    public partial class FormMain_BSV : Form
    {
        private DataService dataService = new DataService();
        private CsvService_BSV csvService = new CsvService_BSV();
        public FormMain_BSV()
        {
            InitializeComponent();

            panelContent_BSV.Controls.Add(dataGrid_BSV);
            dataGrid_BSV.Dock = DockStyle.Fill;
            dataGrid_BSV.BringToFront();

            dataGrid_BSV.DataSource = dataService.GetStores();

            this.WindowState = FormWindowState.Maximized;
        }


        private void buttonAbout_BSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Система управления сетью магазинов",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void buttonOwners_BSV_Click(object sender, EventArgs e)
        {
            dataGrid_BSV.DataSource = null;
            dataGrid_BSV.DataSource = dataService.GetOwners();
            labelPageTitle_BSV.Text = "Владельцы";
        }

        private void buttonStores_BSV_Click(object sender, EventArgs e)
        {
            dataGrid_BSV.DataSource = null;
            dataGrid_BSV.DataSource = dataService.GetStores();
            labelPageTitle_BSV.Text = "Магазины";
        }

        private void buttonSuppliers_BSV_Click(object sender, EventArgs e)
        {
            dataGrid_BSV.DataSource = null;
            dataGrid_BSV.DataSource = dataService.GetSuppliers();
            labelPageTitle_BSV.Text = "Поставщики";
        }

        private void buttonOpen_BSV_Click(object sender, EventArgs e)
        {
            openFileDialog_BSV.Filter = "CSV файлы (*.csv)|*.csv";

            if (openFileDialog_BSV.ShowDialog() == DialogResult.OK)
            {
                string path = openFileDialog_BSV.FileName;

                if (labelPageTitle_BSV.Text == "Магазины")
                {
                    List<Store_BSV> stores = csvService.LoadStores(path);

                    foreach (Store_BSV store in stores)
                    {
                        dataService.AddStore(store);
                    }

                    dataGrid_BSV.DataSource = null;
                    dataGrid_BSV.DataSource = dataService.GetStores();
                }
                else if (labelPageTitle_BSV.Text == "Владельцы")
                {
                    List<Owner_BSV> owners = csvService.LoadOwners(path);

                    foreach (Owner_BSV owner in owners)
                    {
                        dataService.AddOwner(owner);
                    }

                    dataGrid_BSV.DataSource = null;
                    dataGrid_BSV.DataSource = dataService.GetOwners();
                }
                else if (labelPageTitle_BSV.Text == "Поставщики")
                {
                    List<Supplier_BSV> suppliers = csvService.LoadSuppliers(path);

                    foreach (Supplier_BSV supplier in suppliers)
                    {
                        dataService.AddSupplier(supplier);
                    }

                    dataGrid_BSV.DataSource = null;
                    dataGrid_BSV.DataSource = dataService.GetSuppliers();
                }
            }
        }

        private void buttonSave_BSV_Click(object sender, EventArgs e)
        {
            saveFileDialog_BSV.Filter = "CSV файлы (*.csv)|*.csv";
            saveFileDialog_BSV.FileName = "Stores.csv";

            if (saveFileDialog_BSV.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialog_BSV.FileName;

                if (labelPageTitle_BSV.Text == "Магазины")
                {
                    csvService.SaveStores(path, dataService.GetStores());
                }
                else if (labelPageTitle_BSV.Text == "Владельцы")
                {
                    csvService.SaveOwners(path, dataService.GetOwners());
                }
                else if (labelPageTitle_BSV.Text == "Поставщики")
                {
                    csvService.SaveSuppliers(path, dataService.GetSuppliers());
                }
            }
        }

        private void buttonAdd_BSV_Click(object sender, EventArgs e)
        {
            if (labelPageTitle_BSV.Text == "Магазины")
            {
                FormAddStore_BSV form = new FormAddStore_BSV();

                if (form.ShowDialog() == DialogResult.OK)
                {
                    dataService.AddStore(form.NewStore);

                    dataGrid_BSV.DataSource = null;
                    dataGrid_BSV.DataSource = dataService.GetStores();
                }
            }
            if (labelPageTitle_BSV.Text == "Владельцы")
            {
                FormAddOwner_BSV form = new FormAddOwner_BSV();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    dataService.AddOwner(form.NewOwner);
                    dataGrid_BSV.DataSource = null;
                    dataGrid_BSV.DataSource = dataService.GetOwners();
                }
            }
            if (labelPageTitle_BSV.Text == "Поставщики")
            {
                FormAddSupplier_BSV form = new FormAddSupplier_BSV();

                if (form.ShowDialog() == DialogResult.OK)
                {
                    dataService.AddSupplier(form.NewSupplier);

                    dataGrid_BSV.DataSource = null;
                    dataGrid_BSV.DataSource = dataService.GetSuppliers();
                }
            }
        }
    }
}
