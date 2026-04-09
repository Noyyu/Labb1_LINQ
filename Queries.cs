using Labb1_LINQ.DTOs;
using Labb1_LINQ.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Labb1_LINQ
{
    public static class Queries
    {
        //Hämta alla produkter i kategorin "Electronics" och sortera dem efter pris (högst först)
        public static List<ProductListingDto> GetProductListings(EShopContext context, string categoryName)
        {
            return context.Products
                .Where(p => p.Category.Name == categoryName)
                .OrderByDescending(p => p.Price)
                .Select(p => new ProductListingDto(
                    p.Name,
                    p.Price,
                    p.Category.Name))
                .ToList();
        }


        //Lista alla leverantörer som har produkter med ett lagersaldo under 10 enheter
        public static List<SupplierProductBalaceDTO> GetSupplierProductBalance(EShopContext context, int currentProductMaxBalance)
        {
            return context.Products
                .Where(p => p.StockQuantity <= currentProductMaxBalance)
                .OrderBy(p => p.Supplier.Name)
                .Select(p => new SupplierProductBalaceDTO(
                    p.Supplier.Name,
                    p.Name,
                    p.StockQuantity))
                .ToList();
        }

        //Hitta de 3 mest sålda produkterna baserat på OrderDetail-data
        public static List<MostSoldProductDTO> GetMostSoldProducts(EShopContext context, int topProductCount)
        {
            return context.OrderDetails
                .GroupBy(od => od.Product.Name) //Sorterar dem efter namn samt gör namnen till en "nyckel"
                .Select(group => new //Anonym variabel
                {
                    Name = group.Key,
                    Count = group.Sum(od => od.Quantity)
                })
                .OrderByDescending(p => p.Count)
                .Take(topProductCount)
                .Select(p => new MostSoldProductDTO(p.Name, p.Count))
                .ToList();
        }

        //Lista alla kategorier och antalet produkter i varje kategori
        public static List<CategoryContentDto> GetCategoryContents(EShopContext context)
        {
            var categories = context.Categories
                .Select(c => c.Name)
                .ToList();
            var itemsInCategory = new List<CategoryContentDto>();

            foreach (var category in categories)
            {
                var items = context.Products
                    .Where(p => p.Category.Name == category)
                    .ToList();

                itemsInCategory.Add(new CategoryContentDto(category, items.Count));
            }

            return itemsInCategory;
        }

        //Beräkna det totala ordervärdet för alla ordrar gjorda under den senaste månaden
        public static void GetOrderMonthValue(EShopContext context)
        {
            DateTime oneMonthAgo = DateTime.Now.AddMonths(-1);

            var totalWorth = context.OrderDetails
                .Where(o => o.Order.OrderDate >= oneMonthAgo)
                .Sum(item => item.Quantity * item.UnitPrice);

            var totalProductsSold = context.OrderDetails
                .Where(o => o.Order.OrderDate >= oneMonthAgo)
                .Sum(item => item.Quantity);

            Console.WriteLine($"Total value of items sold this month: {totalWorth:C}");
            Console.WriteLine($"Total amount of items sold this month: {totalProductsSold}");
            Console.WriteLine();
        }

        public static List<CustomerOrderDto> GetOrdersByMinValue(EShopContext context, decimal minValue)
        {
            //Order Date            dateTime
            //Order Status          string
            //Items list            string list
            //Order Value           decimal
            //Customer Name         string
            //Customer phonenumber  stirng

            return context.Orders
                .Where(o => o.TotalAmount >= minValue) //nu har vi två keys så vi behöver definera vilken vi menar
                .Select(o => new CustomerOrderDto(
                    o.OrderDate,
                    o.Status,
                    context.OrderDetails
                        .Where(od => od.OrderId == o.Id) //matchar Order.id med OrderDetails.orderId 
                        .Select(od => od.Product.Name)
                        .ToList(),
                    o.TotalAmount,
                    o.Customer.Name,
                    o.Customer.Phone))
                    .ToList();
        }

        static public List<string> GetCategories(Models.EShopContext context)
        {
            return context.Categories
                .Select(c => c.Name)
                .ToList();
        }

        //Printing ALL the lists 
        public static void PrintList(object list)
        {
            string yellow = "\u001b[33m";
            string darkGray = "\u001b[90m";
            string reset = "\u001b[0m";


            if (list == null) {
                Console.WriteLine("No products found...");
                Console.ReadKey();
                return;
            }

            if (list is List<ProductListingDto> productList)
            {
                Console.Clear();
                string content4 = $"{darkGray}{"PRODUCT",-20} | {"PRICE",-20} | {"CATEGORY"}{reset}\n" +
                    string.Join("\n", productList.Select(item =>
                    $"{yellow}{item.Name,-20}{reset} {darkGray}|{reset} " +
                    $"{yellow}{item.Price.ToString("C"),-20}{reset} {darkGray}|{reset} " +
                    $"{yellow}{item.CategoryName}{reset}"));

                UI.DisplayMessage(content4);
                return;
            }

            if (list is List<SupplierProductBalaceDTO> supplierList)
            {
                Console.Clear();
                string content3 = $"{darkGray}{"SUPPLIER",-20} | {"PRODUCT",-20} | {"AMOUNT IN STOCK"}{reset}\n" +
                    string.Join("\n", supplierList.Select(item =>
                    $"{yellow}{item.SupplierName,-20}{reset} {darkGray}|{reset} " +
                    $"{yellow}{item.ProductName,-20}{reset} {darkGray}|{reset} " +
                    $"{yellow}{item.ProductBalance}{reset}"));

                UI.DisplayMessage(content3);
                return;
            }

            if (list is List<MostSoldProductDTO> mostSoldList)
            {
                Console.Clear();
                string content2 = $"{darkGray}{"PRODUCT NAME",-20} | {"TOTAL SOLD"}{reset}\n" +
                    string.Join("\n", mostSoldList.Select(item =>
                    $"{yellow}{item.ProductName,-20}{reset} {darkGray}|{reset} {yellow}{item.TotalSold}{reset}"));

                UI.DisplayMessage(content2);
                return;
            }

            if (list is List<CategoryContentDto> itemsInCategoryList)
            {
                Console.Clear();
                string content1 = $"{darkGray}{"CATEGORY",-20} | {"ITEMS IN CATEGORY"}{reset}\n" +
                    string.Join("\n", itemsInCategoryList.Select(item =>
                    $"{yellow}{item.Category,-20}{reset} {darkGray}|{reset} {yellow}{item.ItemsInCategory}{reset}"));

                UI.DisplayMessage(content1);
                return;
            }

            if (list is List<CustomerOrderDto> orderAndCustomerList)
            {
                Console.Clear();
                foreach (var item in orderAndCustomerList)
                {
                    UI.DisplayMessage(
                    $"\n" +
                    // Rubriker i mörkgrått - paddingen räknar bara på texten inuti måsvingarna
                    $"{darkGray}{"ORDER DATE",-20} | {"ORDER VALUE",-20} | {"ORDER STATUS"}{reset}\n" +

                    // Värden i gult - färgkoden ligger utanför måsvingen med paddingen
                    $"{yellow}{item.OrderDate.ToString("yyyy-MM-dd"),-20}{reset} {darkGray}|{reset} " +
                    $"{yellow}{item.OrderValue.ToString("C"),-20}{reset} {darkGray}|{reset} " +
                    $"{yellow}{item.OrderStatus}{reset}\n\n" +

                    // Kunduppgifter
                    $"{darkGray}{"CUSTOMER NAME",-20} | {"CUSTOMER PHONENUMBER"}{reset}\n" +
                    $"{yellow}{item.CustomerName,-20}{reset} {darkGray}|{reset} " +
                    $"{yellow}{item.CustomerPhoneNumber}{reset}\n\n" +

                    // Orderrader
                    $"{darkGray}ORDER ITEMS{reset}\n" +
                    $"" + string.Join("\n", item.Items.Select(product => $"- {product}")) + $"\n"
                );

                }
                Console.WriteLine();
                return;
            }  
        }
    }
}
