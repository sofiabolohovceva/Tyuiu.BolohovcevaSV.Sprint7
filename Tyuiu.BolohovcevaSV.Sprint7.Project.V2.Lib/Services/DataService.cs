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
            owner.Id = owners.Count + 1;
            owners.Add(owner);
        }

        public List<Owner_BSV> GetOwners()
        {
            return owners;
        }

        public void AddStore(Store_BSV store)
        {
            store.Id = stores.Count + 1;
            stores.Add(store);
        }

        public List<Store_BSV> GetStores()
        {
            return stores;
        }

        public void AddSupplier(Supplier_BSV supplier)
        {
            supplier.Id = suppliers.Count + 1;
            suppliers.Add(supplier);
        }

        public List<Supplier_BSV> GetSuppliers()
        {
            return suppliers;
        }
    }
}