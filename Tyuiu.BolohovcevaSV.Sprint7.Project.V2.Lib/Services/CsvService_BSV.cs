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
            lines.Add("Id;FullName;Address;Phone;Capital");

            for (int i = 0; i < owners.Count; i++)
            {
                string line = owners[i].Id + ";" +
                              owners[i].FullName + ";" +
                              owners[i].Address + ";" +
                              owners[i].Phone + ";" +
                              owners[i].Capital;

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
                    owner.Address = data[2];
                    owner.Phone = data[3];
                    owner.Capital = decimal.Parse(data[4]);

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
            lines.Add("Id;FullName;Address;Phone;SupplyCost");

            for (int i = 0; i < suppliers.Count; i++)
            {
                lines.Add(suppliers[i].Id + ";" + suppliers[i].FullName + ";" +
                          suppliers[i].Address + ";" + suppliers[i].Phone + ";" +
                          suppliers[i].SupplyCost);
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
                    supplier.FullName = data[1];
                    supplier.Address = data[2];
                    supplier.Phone = data[3];
                    supplier.SupplyCost = decimal.Parse(data[4]);

                    suppliers.Add(supplier);
                }
            }

            return suppliers;
        }
    }
}
