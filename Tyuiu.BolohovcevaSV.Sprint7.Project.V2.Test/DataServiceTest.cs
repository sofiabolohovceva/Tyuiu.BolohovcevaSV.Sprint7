using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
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
            store.Id = 1;
            store.Name = "Магазин 1";
            store.Revenue = 50000;

            service.AddStore(store);

            Assert.AreEqual(1, service.GetStores().Count);
        }

        [TestMethod]
        public void DeleteStoreTest()
        {
            DataService service = new DataService();

            Store_BSV store = new Store_BSV();
            store.Id = 1;
            store.Name = "Магазин 1";

            service.AddStore(store);
            service.DeleteStore(1);

            Assert.AreEqual(0, service.GetStores().Count);
        }

        [TestMethod]
        public void SearchStoresTest()
        {
            DataService service = new DataService();

            Store_BSV store = new Store_BSV();
            store.Id = 1;
            store.Name = "Магнит";

            service.AddStore(store);

            var result = service.SearchStores("маг");

            Assert.AreEqual(1, result.Count);
        }

        [TestMethod]
        public void SortStoresTest()
        {
            DataService service = new DataService();

            Store_BSV store1 = new Store_BSV();
            store1.Id = 1;
            store1.Name = "Яблоко";

            Store_BSV store2 = new Store_BSV();
            store2.Id = 2;
            store2.Name = "Апельсин";

            service.AddStore(store1);
            service.AddStore(store2);

            service.SortStores();

            Assert.AreEqual("Апельсин", service.GetStores()[0].Name);
        }

        [TestMethod]
        public void FilterStoresByRevenueTest()
        {
            DataService service = new DataService();

            Store_BSV store1 = new Store_BSV();
            store1.Id = 1;
            store1.Name = "Магазин 1";
            store1.Revenue = 50000;

            Store_BSV store2 = new Store_BSV();
            store2.Id = 2;
            store2.Name = "Магазин 2";
            store2.Revenue = 100000;

            service.AddStore(store1);
            service.AddStore(store2);

            var result = service.FilterStoresByRevenue(70000);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Магазин 2", result[0].Name);
        }

        [TestMethod]
        public void GetTotalRevenueTest()
        {
            DataService service = new DataService();

            Store_BSV store1 = new Store_BSV();
            store1.Revenue = 50000;

            Store_BSV store2 = new Store_BSV();
            store2.Revenue = 100000;

            service.AddStore(store1);
            service.AddStore(store2);

            Assert.AreEqual(150000, service.GetTotalRevenue());
        }

        [TestMethod]
        public void GetAverageRevenueTest()
        {
            DataService service = new DataService();

            Store_BSV store1 = new Store_BSV();
            store1.Revenue = 50000;

            Store_BSV store2 = new Store_BSV();
            store2.Revenue = 100000;

            service.AddStore(store1);
            service.AddStore(store2);

            Assert.AreEqual(75000, service.GetAverageRevenue());
        }

        [TestMethod]
        public void GetMinRevenueTest()
        {
            DataService service = new DataService();

            Store_BSV store1 = new Store_BSV();
            store1.Revenue = 50000;

            Store_BSV store2 = new Store_BSV();
            store2.Revenue = 100000;

            service.AddStore(store1);
            service.AddStore(store2);

            Assert.AreEqual(50000, service.GetMinRevenue());
        }

        [TestMethod]
        public void GetMaxRevenueTest()
        {
            DataService service = new DataService();

            Store_BSV store1 = new Store_BSV();
            store1.Revenue = 50000;

            Store_BSV store2 = new Store_BSV();
            store2.Revenue = 100000;

            service.AddStore(store1);
            service.AddStore(store2);

            Assert.AreEqual(100000, service.GetMaxRevenue());
        }

        [TestMethod]
        public void UpdateStoreTest()
        {
            DataService service = new DataService();

            Store_BSV store = new Store_BSV();
            store.Id = 1;
            store.Name = "Старый магазин";

            service.AddStore(store);

            Store_BSV newStore = new Store_BSV();
            newStore.Name = "Новый магазин";

            service.UpdateStore(1, newStore);

            Assert.AreEqual("Новый магазин", service.GetStores()[0].Name);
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
            owner.Phone = "89990000000";
            owner.Email = "ivan@mail.ru";

            List<Owner_BSV> owners = new List<Owner_BSV>();
            owners.Add(owner);

            csv.SaveOwners(path, owners);

            List<Owner_BSV> loadedOwners = csv.LoadOwners(path);

            Assert.AreEqual(1, loadedOwners.Count);
            Assert.AreEqual("Иван Иванов", loadedOwners[0].FullName);

            File.Delete(path);
        }

        [TestMethod]
        public void SaveAndLoadSuppliersTest()
        {
            CsvService_BSV csv = new CsvService_BSV();

            string path = "TestSuppliers.csv";

            Supplier_BSV supplier = new Supplier_BSV();
            supplier.Id = 1;
            supplier.Name = "Поставщик 1";
            supplier.ContactPerson = "Иван Иванов";
            supplier.Phone = "89990000000";
            supplier.Email = "supplier@mail.ru";
            supplier.SuppliedGoods = "Продукты";

            List<Supplier_BSV> suppliers = new List<Supplier_BSV>();
            suppliers.Add(supplier);

            csv.SaveSuppliers(path, suppliers);

            List<Supplier_BSV> loadedSuppliers = csv.LoadSuppliers(path);

            Assert.AreEqual(1, loadedSuppliers.Count);
            Assert.AreEqual("Поставщик 1", loadedSuppliers[0].Name);

            File.Delete(path);
        }
    }
}