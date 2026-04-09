using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Labb1_LINQ.Models
{
    public class EShopContext : DbContext
    {
        //Kom ihåg att skriva ALLA variablerna i PLURAL nästa gång, Nikki >:( 
        public DbSet<Products> Products { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }


        public EShopContext()
        {
        }

        public EShopContext(DbContextOptions<EShopContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Use the current directory so tools and runtime can find appsettings.json reliably
                var config = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .Build();

                var connectionString = config.GetConnectionString("DefaultConnection");

                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Categories>().HasData(
                new Categories { Id = 1, Name = "Electronics", Description = "Elektronik och tekniska produkter" },
                new Categories { Id = 2, Name = "Home & Kitchen", Description = "Produkter för hemmet och köket" },
                new Categories { Id = 3, Name = "Clothing", Description = "Kläder och accessoarer" },
                new Categories { Id = 4, Name = "Sports", Description = "Sportutrustning och träningsprodukter" },
                new Categories { Id = 5, Name = "Books", Description = "Böcker och litteratur" }
            );

            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { Id = 1, Name = "TechVision AB", ContactPerson = "Anna Lindberg", Email = "anna@techvision.se", Phone = "070-123-4567" },
                new Supplier { Id = 2, Name = "HomeStyle", ContactPerson = "Johan Bergman", Email = "johan@homestyle.se", Phone = "073-234-5678" },
                new Supplier { Id = 3, Name = "Fashion First", ContactPerson = "Maria Ek", Email = "maria@fashionfirst.se", Phone = "076-345-6789" },
                new Supplier { Id = 4, Name = "SportMax", ContactPerson = "Erik Strand", Email = "erik@sportmax.se", Phone = "072-456-7890" },
                new Supplier { Id = 5, Name = "Nordic Electronics", ContactPerson = "Karl Holm", Email = "karl@nordicelec.se", Phone = "070-567-8901" },
                new Supplier { Id = 6, Name = "Global Gadgets", ContactPerson = "Lisa Björk", Email = "lisa@globalgadgets.se", Phone = "073-678-9012" }
            );

            modelBuilder.Entity<Products>().HasData(
                new Products { Id = 1, Name = "iPhone 13 Pro", Description = "Smartphone", Price = 11999, StockQuantity = 15, CategoryId = 1, SupplierId = 1 },
                new Products { Id = 2, Name = "Samsung TV 55\"", Description = "4K Smart TV", Price = 8999, StockQuantity = 8, CategoryId = 1, SupplierId = 5 },
                new Products { Id = 3, Name = "Sony WH-1000XM4", Description = "Hörlurar", Price = 3499, StockQuantity = 7, CategoryId = 1, SupplierId = 5 },
                new Products { Id = 4, Name = "MacBook Air", Description = "Laptop", Price = 12499, StockQuantity = 12, CategoryId = 1, SupplierId = 1 },
                new Products { Id = 5, Name = "Espressomaskin", Description = "Kaffemaskin", Price = 4995, StockQuantity = 6, CategoryId = 2, SupplierId = 2 },
                new Products { Id = 6, Name = "Matberedare", Description = "Köksmaskin", Price = 1299, StockQuantity = 20, CategoryId = 2, SupplierId = 2 },
                new Products { Id = 7, Name = "Vinterjacka", Description = "Varm jacka", Price = 1999, StockQuantity = 25, CategoryId = 3, SupplierId = 3 },
                new Products { Id = 8, Name = "Löparskor", Description = "Skor", Price = 1499, StockQuantity = 18, CategoryId = 4, SupplierId = 4 },
                new Products { Id = 9, Name = "Yogamatta", Description = "Matta", Price = 349, StockQuantity = 30, CategoryId = 4, SupplierId = 4 },
                new Products { Id = 10, Name = "Bestsellerroman", Description = "Bok", Price = 249, StockQuantity = 40, CategoryId = 5, SupplierId = 2 },
                new Products { Id = 11, Name = "Gaming PC", Description = "Dator", Price = 18999, StockQuantity = 5, CategoryId = 1, SupplierId = 6 },
                new Products { Id = 12, Name = "Tablet", Description = "Surfplatta", Price = 4299, StockQuantity = 9, CategoryId = 1, SupplierId = 5 },
                new Products { Id = 13, Name = "Bluetooth-högtalare", Description = "Högtalare", Price = 899, StockQuantity = 22, CategoryId = 1, SupplierId = 6 },
                new Products { Id = 14, Name = "Kaffebryggare", Description = "Bryggare", Price = 799, StockQuantity = 14, CategoryId = 2, SupplierId = 2 },
                new Products { Id = 15, Name = "Träningströja", Description = "Tröja", Price = 499, StockQuantity = 35, CategoryId = 3, SupplierId = 3 }
            );

            modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Anders Svensson", Email = "anders@example.com", Phone = "070-111-2233", Address = "Storgatan 1, Stockholm" },
            new Customer { Id = 2, Name = "Emma Johansson", Email = "emma@example.com", Phone = "073-222-3344", Address = "Kungsgatan 15, Göteborg" },
            new Customer { Id = 3, Name = "Lars Nilsson", Email = "lars@example.com", Phone = "076-333-4455", Address = "Drottninggatan 8, Malmö" },
            new Customer { Id = 4, Name = "Sofia Lindgren", Email = "sofia@example.com", Phone = "072-444-5566", Address = "Sveavägen 22, Uppsala" },
            new Customer { Id = 5, Name = "Peter Karlsson", Email = "peter@example.com", Phone = "070-555-6677", Address = "Järntorget 5, Göteborg" }
            );

            modelBuilder.Entity<Orders>().HasData(
                new Orders { Id = 1, OrderDate = new DateTime(2026, 03, 01), CustomerId = 1, TotalAmount = 11999, Status = "Levererad" },
                new Orders { Id = 2, OrderDate = new DateTime(2026, 03, 05), CustomerId = 2, TotalAmount = 9695, Status = "Levererad" },
                new Orders { Id = 3, OrderDate = new DateTime(2026, 03, 10), CustomerId = 3, TotalAmount = 18999, Status = "Behandlas" },
                new Orders { Id = 4, OrderDate = new DateTime(2026, 03, 12), CustomerId = 4, TotalAmount = 3499, Status = "Levererad" },
                new Orders { Id = 5, OrderDate = new DateTime(2026, 03, 15), CustomerId = 5, TotalAmount = 17494, Status = "Skickad" },
                new Orders { Id = 6, OrderDate = new DateTime(2026, 02, 20), CustomerId = 1, TotalAmount = 899, Status = "Levererad" },
                new Orders { Id = 7, OrderDate = new DateTime(2026, 02, 25), CustomerId = 3, TotalAmount = 2546, Status = "Levererad" },
                new Orders { Id = 8, OrderDate = new DateTime(2026, 03, 18), CustomerId = 2, TotalAmount = 3496, Status = "Skickad" },
                new Orders { Id = 9, OrderDate = new DateTime(2026, 03, 20), CustomerId = 4, TotalAmount = 11896, Status = "Behandlas" },
                new Orders { Id = 10, OrderDate = new DateTime(2026, 03, 22), CustomerId = 5, TotalAmount = 1299, Status = "Behandlas" }
            );

            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { Id = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 11999 },
                new OrderDetail { Id = 2, OrderId = 2, ProductId = 3, Quantity = 2, UnitPrice = 3499 },
                new OrderDetail { Id = 3, OrderId = 2, ProductId = 13, Quantity = 3, UnitPrice = 899 },
                new OrderDetail { Id = 4, OrderId = 3, ProductId = 11, Quantity = 1, UnitPrice = 18999 },
                new OrderDetail { Id = 5, OrderId = 4, ProductId = 3, Quantity = 1, UnitPrice = 3499 },
                new OrderDetail { Id = 6, OrderId = 5, ProductId = 4, Quantity = 1, UnitPrice = 12499 },
                new OrderDetail { Id = 7, OrderId = 5, ProductId = 5, Quantity = 1, UnitPrice = 4995 },
                new OrderDetail { Id = 8, OrderId = 6, ProductId = 13, Quantity = 1, UnitPrice = 899 },
                new OrderDetail { Id = 9, OrderId = 7, ProductId = 8, Quantity = 1, UnitPrice = 1499 },
                new OrderDetail { Id = 10, OrderId = 7, ProductId = 9, Quantity = 3, UnitPrice = 349 },
                new OrderDetail { Id = 11, OrderId = 8, ProductId = 7, Quantity = 1, UnitPrice = 1999 },
                new OrderDetail { Id = 12, OrderId = 8, ProductId = 15, Quantity = 3, UnitPrice = 499 },
                new OrderDetail { Id = 13, OrderId = 9, ProductId = 2, Quantity = 1, UnitPrice = 8999 },
                new OrderDetail { Id = 14, OrderId = 9, ProductId = 6, Quantity = 1, UnitPrice = 1299 },
                new OrderDetail { Id = 15, OrderId = 9, ProductId = 14, Quantity = 2, UnitPrice = 799 },
                new OrderDetail { Id = 16, OrderId = 10, ProductId = 6, Quantity = 1, UnitPrice = 1299 }
            );
        }
    }
}
