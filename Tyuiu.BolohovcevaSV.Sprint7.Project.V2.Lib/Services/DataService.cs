using System.Collections.Generic;
using Tyuiu.BolohovcevaSV.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.BolohovcevaSV.Sprint7.Project.V2.Lib.Services
{
    public class DataService
    {
        private List<Owner_BSV> owners;
        private List<Store_BSV> stores;
        private List<Supplier_BSV> suppliers;

        public DataService()
        {
            owners = new List<Owner_BSV>();
            stores = new List<Store_BSV>();
            suppliers = new List<Supplier_BSV>();
        }

        public void AddOwner(Owner_BSV owner)
        {
            owners.Add(owner);
        }

        public List<Owner_BSV> GetOwners()
        {
            return owners;
        }

        public void UpdateOwner(int id, Owner_BSV newOwner)
        {
            for (int i = 0; i < owners.Count; i++)
            {
                if (owners[i].Id == id)
                {
                    owners[i] = newOwner;
                    break;
                }
            }
        }

        public void DeleteOwner(int id)
        {
            for (int i = 0; i < owners.Count; i++)
            {
                if (owners[i].Id == id)
                {
                    owners.RemoveAt(i);
                    break;
                }
            }
        }

        public void AddStore(Store_BSV store)
        {
            stores.Add(store);
        }

        public List<Store_BSV> GetStores()
        {
            return stores;
        }

        public void UpdateStore(int id, Store_BSV newStore)
        {
            for (int i = 0; i < stores.Count; i++)
            {
                if (stores[i].Id == id)
                {
                    stores[i] = newStore;
                    break;
                }
            }
        }

        public void DeleteStore(int id)
        {
            for (int i = 0; i < stores.Count; i++)
            {
                if (stores[i].Id == id)
                {
                    stores.RemoveAt(i);
                    break;
                }
            }
        }


        public void AddSupplier(Supplier_BSV supplier)
        {
            suppliers.Add(supplier);
        }

        public List<Supplier_BSV> GetSuppliers()
        {
            return suppliers;
        }

        public void UpdateSupplier(int id, Supplier_BSV newSupplier)
        {
            for (int i = 0; i < suppliers.Count; i++)
            {
                if (suppliers[i].Id == id)
                {
                    suppliers[i] = newSupplier;
                    break;
                }
            }
        }

        public void DeleteSupplier(int id)
        {
            for (int i = 0; i < suppliers.Count; i++)
            {
                if (suppliers[i].Id == id)
                {
                    suppliers.RemoveAt(i);
                    break;
                }
            }
        }

        public List<Owner_BSV> SearchOwners(string name)
        {
            List<Owner_BSV> result = new List<Owner_BSV>();

            for (int i = 0; i < owners.Count; i++)
            {
                if (owners[i].FullName.ToLower().Contains(name.ToLower()))
                {
                    result.Add(owners[i]);
                }
            }

            return result;
        }

        public List<Store_BSV> SearchStores(string name)
        {
            List<Store_BSV> result = new List<Store_BSV>();

            for (int i = 0; i < stores.Count; i++)
            {
                if (stores[i].Name.ToLower().Contains(name.ToLower()))
                {
                    result.Add(stores[i]);
                }
            }

            return result;
        }

        public List<Supplier_BSV> SearchSuppliers(string name)
        {
            List<Supplier_BSV> result = new List<Supplier_BSV>();

            for (int i = 0; i < suppliers.Count; i++)
            {
                if (suppliers[i].Name.ToLower().Contains(name.ToLower()))
                {
                    result.Add(suppliers[i]);
                }
            }

            return result;
        }

        public void SortOwners()
        {
            for (int i = 0; i < owners.Count - 1; i++)
            {
                for (int j = 0; j < owners.Count - 1 - i; j++)
                {
                    if (string.Compare(owners[j].FullName, owners[j + 1].FullName) > 0)
                    {
                        Owner_BSV temp = owners[j];
                        owners[j] = owners[j + 1];
                        owners[j + 1] = temp;
                    }
                }
            }
        }

        public void SortStores()
        {
            for (int i = 0; i < stores.Count - 1; i++)
            {
                for (int j = 0; j < stores.Count - 1 - i; j++)
                {
                    if (string.Compare(stores[j].Name, stores[j + 1].Name) > 0)
                    {
                        Store_BSV temp = stores[j];
                        stores[j] = stores[j + 1];
                        stores[j + 1] = temp;
                    }
                }
            }
        }

        public void SortSuppliers()
        {
            for (int i = 0; i < suppliers.Count - 1; i++)
            {
                for (int j = 0; j < suppliers.Count - 1 - i; j++)
                {
                    if (string.Compare(suppliers[j].Name, suppliers[j + 1].Name) > 0)
                    {
                        Supplier_BSV temp = suppliers[j];
                        suppliers[j] = suppliers[j + 1];
                        suppliers[j + 1] = temp;
                    }
                }
            }
        }

        public List<Store_BSV> FilterStoresByRevenue(decimal minRevenue)
        {
            List<Store_BSV> result = new List<Store_BSV>();

            for (int i = 0; i < stores.Count; i++)
            {
                if (stores[i].Revenue >= minRevenue)
                {
                    result.Add(stores[i]);
                }
            }

            return result;
        }

        public List<Supplier_BSV> FilterSuppliersByName(string name)
        {
            List<Supplier_BSV> result = new List<Supplier_BSV>();

            for (int i = 0; i < suppliers.Count; i++)
            {
                if (suppliers[i].Name.ToLower().Contains(name.ToLower()))
                {
                    result.Add(suppliers[i]);
                }
            }

            return result;
        }

        public int GetStoresCount()
        {
            return stores.Count;
        }

        public decimal GetTotalRevenue()
        {
            decimal total = 0;

            for (int i = 0; i < stores.Count; i++)
            {
                total += stores[i].Revenue;
            }

            return total;
        }

        public decimal GetAverageRevenue()
        {
            if (stores.Count == 0)
            {
                return 0;
            }

            return GetTotalRevenue() / stores.Count;
        }

        public decimal GetMinRevenue()
        {
            if (stores.Count == 0)
            {
                return 0;
            }

            decimal min = stores[0].Revenue;

            for (int i = 1; i < stores.Count; i++)
            {
                if (stores[i].Revenue < min)
                {
                    min = stores[i].Revenue;
                }
            }

            return min;
        }

        public decimal GetMaxRevenue()
        {
            if (stores.Count == 0)
            {
                return 0;
            }

            decimal max = stores[0].Revenue;

            for (int i = 1; i < stores.Count; i++)
            {
                if (stores[i].Revenue > max)
                {
                    max = stores[i].Revenue;
                }
            }

            return max;
        }
    }
}