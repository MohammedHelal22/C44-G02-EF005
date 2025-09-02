using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;

namespace EntityFrameworkDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello from EF Demo!");
            // Call demo methods here
            // TPC_Demo();
            // TPH_Demo();
            // TPT_Demo();
            // Local_Demo();
            // DatabaseFirstCommands_Demo();
            // DatabaseFirstEFPowerTool_Demo();
            // RawSQLQueries_Demo();
            // MappingView_Demo();

            Console.ReadKey();
        }

        #region 1. Table-per-Concrete-Type (TPC)
        public abstract class TPC_BaseEntity
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        [Table("TPC_Employee")]
        public class TPC_Employee : TPC_BaseEntity
        {
            public decimal Salary { get; set; }
        }

        [Table("TPC_Manager")]
        public class TPC_Manager : TPC_Employee
        {
            public string Department { get; set; }
        }

        public class TPC_Context : DbContext
        {
            public TPC_Context() : base("name=TPC_Connection") { }
            public DbSet<TPC_Employee> Employees { get; set; }
            public DbSet<TPC_Manager> Managers { get; set; }

            protected override void OnModelCreating(DbModelBuilder modelBuilder)
            {
                modelBuilder.Entity<TPC_Employee>().Map(m => m.ToTable("TPC_Employee"));
                modelBuilder.Entity<TPC_Manager>().Map(m => m.ToTable("TPC_Manager"));
                base.OnModelCreating(modelBuilder);
            }
        }

        static void TPC_Demo()
        {
            Console.WriteLine("\n--- TPC Demo ---");
            using (var db = new TPC_Context())
            {
                db.Database.CreateIfNotExists();
                // Add data and save changes
                // db.Employees.Add(new TPC_Employee { Name = "Ahmed", Salary = 5000 });
                // db.Managers.Add(new TPC_Manager { Name = "Sara", Salary = 8000, Department = "IT" });
                // db.SaveChanges();
                Console.WriteLine("TPC setup done. Check your database tables.");
            }
        }
        #endregion

        #region 2. Table-per-Hierarchy (TPH)
        public abstract class TPH_Person
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        public class TPH_Student : TPH_Person
        {
            public string Major { get; set; }
        }

        public class TPH_Instructor : TPH_Person
        {
            public decimal Salary { get; set; }
        }

        public class TPH_Context : DbContext
        {
            public TPH_Context() : base("name=TPH_Connection") { }
            public DbSet<TPH_Person> People { get; set; }

            protected override void OnModelCreating(DbModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);
            }
        }

        static void TPH_Demo()
        {
            Console.WriteLine("\n--- TPH Demo ---");
            using (var db = new TPH_Context())
            {
                db.Database.CreateIfNotExists();
                // db.People.Add(new TPH_Student { Name = "Ali", Major = "CS" });
                // db.People.Add(new TPH_Instructor { Name = "Mona", Salary = 10000 });
                // db.SaveChanges();
                Console.WriteLine("TPH setup done. Check your database table (People) and Discriminator column.");
            }
        }
        #endregion

        #region 3. Table-per-Type (TPT)
        [Table("TPT_Person")]
        public class TPT_Person
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        [Table("TPT_Employee")]
        public class TPT_Employee : TPT_Person
        {
            public decimal Salary { get; set; }
        }

        [Table("TPT_Customer")]
        public class TPT_Customer : TPT_Person
        {
            public string Address { get; set; }
        }

        public class TPT_Context : DbContext
        {
            public TPT_Context() : base("name=TPT_Connection") { }
            public DbSet<TPT_Person> People { get; set; }
            public DbSet<TPT_Employee> Employees { get; set; }
            public DbSet<TPT_Customer> Customers { get; set; }

            protected override void OnModelCreating(DbModelBuilder modelBuilder)
            {
                modelBuilder.Entity<TPT_Employee>().ToTable("TPT_Employee");
                modelBuilder.Entity<TPT_Customer>().ToTable("TPT_Customer");
                base.OnModelCreating(modelBuilder);
            }
        }

        static void TPT_Demo()
        {
            Console.WriteLine("\n--- TPT Demo ---");
            using (var db = new TPT_Context())
            {
                db.Database.CreateIfNotExists();
                // db.People.Add(new TPT_Employee { Name = "Khaled", Salary = 6000 });
                // db.People.Add(new TPT_Customer { Name = "Nour", Address = "Cairo" });
                // db.SaveChanges();
                Console.WriteLine("TPT setup done. Check your database tables (TPT_Person, TPT_Employee, TPT_Customer).");
            }
        }
        #endregion

        #region 4. Local
        public class Local_Entity
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        public class Local_Context : DbContext
        {
            public Local_Context() : base("name=Local_Connection") { }
            public DbSet<Local_Entity> Entities { get; set; }
        }

        static void Local_Demo()
        {
            Console.WriteLine("\n--- Local Demo ---");
            using (var db = new Local_Context())
            {
                db.Database.CreateIfNotExists();

                var newEntity = new Local_Entity { Name = "Temp Item" };
                db.Entities.Add(newEntity);

                Console.WriteLine($"Entities in Local collection (before SaveChanges): {db.Entities.Local.Count}");
                foreach (var item in db.Entities.Local)
                {
                    Console.WriteLine($"Local Item: {item.Name}");
                }

                // db.SaveChanges();

                Console.WriteLine($"Entities in Local collection (after potential SaveChanges): {db.Entities.Local.Count}");
            }
        }
        #endregion

        #region 5. DataBaseFirst [Commands]
        static void DatabaseFirstCommands_Demo()
        {
            Console.WriteLine("\n--- Database First (Commands) Demo ---");
            Console.WriteLine("Refer to comments for Database First setup using commands.");
        }
        #endregion

        #region 6. DataBaseFirst [EF Power Tool]
        static void DatabaseFirstEFPowerTool_Demo()
        {
            Console.WriteLine("\n--- Database First (EF Power Tool) Demo ---");
            Console.WriteLine("Refer to comments for Database First setup using EF Power Tools.");
        }
        #endregion

        #region 7. Running raw SQL queries
        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
        }

        public class ProductContext : DbContext
        {
            public ProductContext() : base("name=ProductConnection") { }
            public DbSet<Product> Products { get; set; }
        }

        static void RawSQLQueries_Demo()
        {
            Console.WriteLine("\n--- Raw SQL Queries Demo ---");
            using (var db = new ProductContext())
            {
                db.Database.CreateIfNotExists();
                // db.Products.Add(new Product { Name = "Laptop", Price = 12000 });
                // db.Products.Add(new Product { Name = "Mouse", Price = 200 });
                // db.SaveChanges();

                var products = db.Products.SqlQuery("SELECT * FROM Products WHERE Price > {0}", 500).ToList();
                Console.WriteLine("Products with price > 500:");
                foreach (var p in products)
                {
                    Console.WriteLine($"- {p.Name} ({p.Price})");
                }

                // db.Database.ExecuteSqlCommand("UPDATE Products SET Price = Price * 1.1 WHERE Name = \'Laptop\'");
            }
        }
        #endregion

        #region 8. Mapping View
        static void MappingView_Demo()
        {
            Console.WriteLine("\n--- Mapping View Demo ---");
            Console.WriteLine("Mapping View helps understand how EF maps classes to database tables.");
            Console.WriteLine("Can be seen via EF Power Tools or Model Cache during debug.");
        }
        #endregion
    }
}
