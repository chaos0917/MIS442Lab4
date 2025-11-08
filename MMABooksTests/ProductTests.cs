using Microsoft.EntityFrameworkCore;
using MMABooksEFClasses.Models;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace MMABooksTests
{
    [TestFixture]
    public class ProductTests
    {
        private MMABooksContext _db;

        [SetUp] public void Setup() => _db = new MMABooksContext();
        [TearDown] public void Teardown() => _db?.Dispose();

        // 1) GetAll – ordered by Description
        [Test]
        public void GetAll_Products_OrderedByDescription()
        {
            List<product> list = _db.products
                .OrderBy(p => p.Description)
                .ToList();

            Assert.GreaterOrEqual(list.Count, 1);
            TestContext.Out.WriteLine($"Products: {list.Count}");
        }

        // 2) GetByPrimaryKey – re-find by ProductCode
        [Test]
        public void GetByPrimaryKey_Product_FindsSameProduct()
        {
            var first = _db.products.FirstOrDefault();
            Assert.IsNotNull(first, "No products found.");

            var found = _db.products.Find(first.ProductCode);
            Assert.IsNotNull(found);
            Assert.AreEqual(first.ProductCode, found.ProductCode);
            Assert.AreEqual(first.Description, found.Description);
        }

        // 3) Where – filter by price (pick a simple predicate)
        [Test]
        public void Where_Products_UnderCertainPrice()
        {
            decimal threshold = 100m;

            var cheap = _db.products
                .Where(p => p.UnitPrice < threshold)
                .OrderBy(p => p.Description)
                .ToList();

            Assert.GreaterOrEqual(cheap.Count, 1);
            TestContext.Out.WriteLine($"Products under {threshold:C}: {cheap.Count}");
        }

        // 4) Include – product with its invoice line items
        [Test]
        public void Include_Product_WithLineItems()
        {
            var prod = _db.products
                .Include(p => p.invoicelineitems)
                .FirstOrDefault();

            Assert.IsNotNull(prod, "No products returned.");
            Assert.IsNotNull(prod!.invoicelineitems, "Line items nav was null.");
            Assert.GreaterOrEqual(prod.invoicelineitems.Count, 0);
            TestContext.Out.WriteLine($"{prod.Description} line items: {prod.invoicelineitems.Count}");
        }

        // -------------------- CUD for Products --------------------

        // 5) CREATE – insert a new Product
        [Test]
        public void Create_Product_InsertsRow()
        {
            var p = new product
            {
                ProductCode = "ZTEST",
                Description = "Unit Test Product",
                UnitPrice = 9.99m
            };

            _db.products.Add(p);
            _db.SaveChanges();

            var fromDb = _db.products.Find(p.ProductCode);
            Assert.IsNotNull(fromDb);
            Assert.AreEqual("Unit Test Product", fromDb!.Description);

            // cleanup
            _db.products.Remove(fromDb);
            _db.SaveChanges();
        }

        // 6) UPDATE – change a field and persist
        [Test]
        public void Update_Product_ChangesPersist()
        {
            var p = new product
            {
                ProductCode = "ZUPDT",
                Description = "Temp Desc",
                UnitPrice = 1.00m
            };
            _db.products.Add(p);
            _db.SaveChanges();

            p.Description = "New Desc";
            p.UnitPrice = 2.50m;
            _db.products.Update(p);
            _db.SaveChanges();

            var reloaded = _db.products.Find(p.ProductCode);
            Assert.IsNotNull(reloaded);
            Assert.AreEqual("New Desc", reloaded!.Description);
            Assert.AreEqual(2.50m, reloaded.UnitPrice);

            // cleanup
            _db.products.Remove(reloaded);
            _db.SaveChanges();
        }

        // 7) DELETE – remove a row
        [Test]
        public void Delete_Product_RemovesRow()
        {
            var p = new product
            {
                ProductCode = "ZDEL1",
                Description = "Delete Me",
                UnitPrice = 3.33m
            };
            _db.products.Add(p);
            _db.SaveChanges();

            _db.products.Remove(p);
            _db.SaveChanges();

            var shouldBeNull = _db.products.Find(p.ProductCode);
            Assert.IsNull(shouldBeNull);
        }
    }
}
