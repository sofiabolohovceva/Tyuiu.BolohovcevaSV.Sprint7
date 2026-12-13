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

                dataService = new DataService();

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
            }
        }
    }
}
