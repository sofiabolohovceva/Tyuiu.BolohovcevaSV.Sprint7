using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.IO;
using Tyuiu.BolohovcevaSV.Sprint7.Project.V2.Lib.Models;
using Tyuiu.BolohovcevaSV.Sprint7.Project.V2.Lib.Services;

namespace Tyuiu.BolohovcevaSV.Sprint7.Project.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void AddStoreTest()
        {
            DataService service = new DataService();

            Store_BSV store = new Store_BSV();
            store.Name = "Магазин 1";
            store.Revenue = 50000;

            service.AddStore(store);

            Assert.AreEqual(1, service.GetStores().Count);
        }

        [TestMethod]
        public void SaveAndLoadStoresTest()
        {
            CsvService_BSV csv = new CsvService_BSV();

            string path = "TestStores.csv";

            Store_BSV store = new Store_BSV();
            store.Id = 1;
            store.Name = "Магнит";
            store.Address = "Тюмень";
            store.Revenue = 50000;

            List<Store_BSV> stores = new List<Store_BSV>();
            stores.Add(store);

            csv.SaveStores(path, stores);

            List<Store_BSV> loadedStores = csv.LoadStores(path);

            Assert.AreEqual(1, loadedStores.Count);
            Assert.AreEqual("Магнит", loadedStores[0].Name);

            File.Delete(path);
        }

        [TestMethod]
        public void SaveAndLoadOwnersTest()
        {
            CsvService_BSV csv = new CsvService_BSV();

            string path = "TestOwners.csv";

            Owner_BSV owner = new Owner_BSV();
            owner.Id = 1;
            owner.FullName = "Иван Иванов";
            owner.Address = "Тюмень";
            owner.Phone = "89990000000";
            owner.Capital = 100000;

            List<Owner_BSV> owners = new List<Owner_BSV>();
            owners.Add(owner);

            csv.SaveOwners(path, owners);

            List<Owner_BSV> loadedOwners = csv.LoadOwners(path);

            Assert.AreEqual(1, loadedOwners.Count);
            Assert.AreEqual("Иван Иванов", loadedOwners[0].FullName);
            Assert.AreEqual("Тюмень", loadedOwners[0].Address);
            Assert.AreEqual(100000, loadedOwners[0].Capital);

            File.Delete(path);
        }

        [TestMethod]
        public void SaveAndLoadSuppliersTest()
        {
            CsvService_BSV csv = new CsvService_BSV();

            string path = "TestSuppliers.csv";

            Supplier_BSV supplier = new Supplier_BSV();
            supplier.Id = 1;
            supplier.FullName = "Иван Иванов";
            supplier.Address = "Тюмень";
            supplier.Phone = "89990000000";
            supplier.SupplyCost = 50000;

            List<Supplier_BSV> suppliers = new List<Supplier_BSV>();
            suppliers.Add(supplier);

            csv.SaveSuppliers(path, suppliers);

            List<Supplier_BSV> loadedSuppliers = csv.LoadSuppliers(path);

            Assert.AreEqual(1, loadedSuppliers.Count);
            Assert.AreEqual("Иван Иванов", loadedSuppliers[0].FullName);

            File.Delete(path);
        }
    }
}