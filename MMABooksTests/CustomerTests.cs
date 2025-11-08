using Microsoft.EntityFrameworkCore;
using MMABooksEFClasses.Models;   // scaffolded Models namespace
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace MMABooksTests
{
    [TestFixture]
    public class CustomerTests
    {
        private MMABooksContext _db;

        [SetUp] public void Setup() => _db = new MMABooksContext();
        [TearDown] public void Teardown() => _db?.Dispose();

        // 1) GetAll – ordered by Name
        [Test]
        public void GetAll_Customers_OrderedByName()
        {
            List<customer> customers = _db.customers
                .OrderBy(c => c.Name)
                .ToList();

            Assert.GreaterOrEqual(customers.Count, 1);
            TestContext.Out.WriteLine($"Customers: {customers.Count}");
        }

        // 2) GetByPrimaryKey – re-find by PK
        [Test]
        public void GetByPrimaryKey_Customer_FindsSameCustomer()
        {
            var any = _db.customers.FirstOrDefault();
            Assert.IsNotNull(any, "No customers in database.");

            var found = _db.customers.Find(any.CustomerID);
            Assert.IsNotNull(found);
            Assert.AreEqual(any.CustomerID, found.CustomerID);
            Assert.AreEqual(any.Name, found.Name);
        }

        // 3) Where – filter by State (uses a value that exists)
        [Test]
        public void Where_Customers_InExistingState()
        {
            var state = _db.customers.Select(c => c.State).FirstOrDefault();
            Assert.IsNotNull(state, "No customer state found.");

            var list = _db.customers
                .Where(c => c.State == state)
                .OrderBy(c => c.Name)
                .ToList();

            Assert.GreaterOrEqual(list.Count, 1);
            TestContext.Out.WriteLine($"{state} count: {list.Count}");
        }

        // 4) Include – customer with their invoices
        [Test]
        public void Include_Customer_WithInvoices()
        {
            var cust = _db.customers
                .Include(c => c.invoices)
                .FirstOrDefault();

            Assert.IsNotNull(cust, "No customers returned.");
            Assert.IsNotNull(cust!.invoices, "Invoices nav was null.");
            Assert.GreaterOrEqual(cust.invoices.Count, 0);
            TestContext.Out.WriteLine($"Invoices for {cust.Name}: {cust.invoices.Count}");
        }

        // -------------------- CUD for Customers --------------------

        // 5) CREATE – insert a new Customer
        [Test]
        public void Create_Customer_InsertsRow()
        {
            var stateCode = _db.states.Select(s => s.StateCode).First();

            var c = new customer
            {
                Name = "Unit Test Customer",
                Address = "123 Test Ave",
                City = "Testville",
                State = stateCode,
                ZipCode = "00000"
            };

            _db.customers.Add(c);
            _db.SaveChanges();

            var fromDb = _db.customers.Find(c.CustomerID);
            Assert.IsNotNull(fromDb);
            Assert.AreEqual("Unit Test Customer", fromDb!.Name);

            // cleanup
            _db.customers.Remove(fromDb);
            _db.SaveChanges();
        }

        // 6) UPDATE – modify a field and persist
        [Test]
        public void Update_Customer_ChangesPersist()
        {
            var stateCode = _db.states.Select(s => s.StateCode).First();

            // arrange: create a temporary row
            var c = new customer
            {
                Name = "Temp Name",
                Address = "1 A St",
                City = "OldCity",
                State = stateCode,
                ZipCode = "11111"
            };
            _db.customers.Add(c);
            _db.SaveChanges();

            // act: change City and save
            c.City = "NewCity";
            _db.customers.Update(c);
            _db.SaveChanges();

            // assert
            var reloaded = _db.customers.Find(c.CustomerID);
            Assert.IsNotNull(reloaded);
            Assert.AreEqual("NewCity", reloaded!.City);

            // cleanup
            _db.customers.Remove(reloaded);
            _db.SaveChanges();
        }

        // 7) DELETE – remove a row
        [Test]
        public void Delete_Customer_RemovesRow()
        {
            var stateCode = _db.states.Select(s => s.StateCode).First();

            // arrange: insert one to delete
            var c = new customer
            {
                Name = "Delete Me",
                Address = "9 Gone Rd",
                City = "Bye",
                State = stateCode,
                ZipCode = "22222"
            };
            _db.customers.Add(c);
            _db.SaveChanges();

            // act: delete it
            _db.customers.Remove(c);
            _db.SaveChanges();

            // assert
            var shouldBeNull = _db.customers.Find(c.CustomerID);
            Assert.IsNull(shouldBeNull);
        }
    }
}