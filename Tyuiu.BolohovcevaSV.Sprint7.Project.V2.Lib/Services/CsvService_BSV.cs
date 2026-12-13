using System.Collections.Generic;
using System.IO;
using Tyuiu.BolohovcevaSV.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.BolohovcevaSV.Sprint7.Project.V2.Lib.Services
{
    public class CsvService_BSV
    {
        public void SaveOwners(string path, List<Owner_BSV> owners)
        {
            List<string> lines = new List<string>();

            lines.Add("Id;FullName;Phone;Email");

            for (int i = 0; i < owners.Count; i++)
            {
                string line = owners[i].Id + ";" +
                              owners[i].FullName + ";" +
                              owners[i].Phone + ";" +
                              owners[i].Email;

                lines.Add(line);
            }

            File.WriteAllLines(path, lines);
        }

        public List<Owner_BSV> LoadOwners(string path)
        {
            List<Owner_BSV> owners = new List<Owner_BSV>();

            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);

                for (int i = 1; i < lines.Length; i++)
                {
                    string[] data = lines[i].Split(';');

                    Owner_BSV owner = new Owner_BSV();

                    owner.Id = int.Parse(data[0]);
                    owner.FullName = data[1];
                    owner.Phone = data[2];
                    owner.Email = data[3];

                    owners.Add(owner);
                }
            }

            return owners;
        }

        public void SaveStores(string path, List<Store_BSV> stores)
        {
            List<string> lines = new List<string>();

            lines.Add("Id;Name;Address;OwnerName;Phone;Revenue");

            for (int i = 0; i < stores.Count; i++)
            {
                string line = stores[i].Id + ";" +
                              stores[i].Name + ";" +
                              stores[i].Address + ";" +
                              stores[i].OwnerName + ";" +
                              stores[i].Phone + ";" +
                              stores[i].Revenue;

                lines.Add(line);
            }

            File.WriteAllLines(path, lines);
        }

        public List<Store_BSV> LoadStores(string path)
        {
            List<Store_BSV> stores = new List<Store_BSV>();

            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);

                for (int i = 1; i < lines.Length; i++)
                {
                    string[] data = lines[i].Split(';');

                    Store_BSV store = new Store_BSV();

                    store.Id = int.Parse(data[0]);
                    store.Name = data[1];
                    store.Address = data[2];
                    store.OwnerName = data[3];
                    store.Phone = data[4];
                    store.Revenue = decimal.Parse(data[5]);

                    stores.Add(store);
                }
            }

            return stores;
        }

        public void SaveSuppliers(string path, List<Supplier_BSV> suppliers)
        {
            List<string> lines = new List<string>();

            lines.Add("Id;Name;ContactPerson;Phone;Email;SuppliedGoods");

            for (int i = 0; i < suppliers.Count; i++)
            {
                string line = suppliers[i].Id + ";" +
                              suppliers[i].Name + ";" +
                              suppliers[i].ContactPerson + ";" +
                              suppliers[i].Phone + ";" +
                              suppliers[i].Email + ";" +
                              suppliers[i].SuppliedGoods;

                lines.Add(line);
            }

            File.WriteAllLines(path, lines);
        }

        public List<Supplier_BSV> LoadSuppliers(string path)
        {
            List<Supplier_BSV> suppliers = new List<Supplier_BSV>();

            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);

                for (int i = 1; i < lines.Length; i++)
                {
                    string[] data = lines[i].Split(';');

                    Supplier_BSV supplier = new Supplier_BSV();

                    supplier.Id = int.Parse(data[0]);
                    supplier.Name = data[1];
                    supplier.ContactPerson = data[2];
                    supplier.Phone = data[3];
                    supplier.Email = data[4];
                    supplier.SuppliedGoods = data[5];

                    suppliers.Add(supplier);
                }
            }

            return suppliers;
        }
    }
}
