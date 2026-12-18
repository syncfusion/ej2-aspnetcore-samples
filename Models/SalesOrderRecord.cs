using System;
using System.Collections.Generic;

namespace EJ2CoreSampleBrowser.Models
{
    public class SalesOrderRecord
    {
        public int OrderID { get; set; }
        public string Region { get; set; }
        public string Category { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public int Quantity { get; set; }
        public double Amount { get; set; }
        public string Status { get; set; }
        public string PaymentMethod { get; set; }

        public static List<SalesOrderRecord> GetAllRecords()
        {
            string[] regions = new[] { "North America", "Europe", "Asia Pacific", "Latin America", "Middle East" };
            string[] categories = new[] { "Electronics", "Furniture", "Office Supplies", "Apparel", "Groceries" };
            string[] customerNames = new[] { "Acme Retail", "Blue Sky Trading", "Cedar Grove Stores", "Delta Office", "Evergreen Market" };
            string[] statuses = new[] { "Delivered", "Shipped", "Processing", "Pending" };
            string[] paymentMethods = new[] { "Credit Card", "Wire Transfer", "PayPal", "Invoice" };

            var records = new List<SalesOrderRecord>();
            for (int i = 0; i < 100; i++)
            {
                records.Add(new SalesOrderRecord
                {
                    OrderID = 20001 + i,
                    Region = regions[(i * 3 + (i / 5)) % regions.Length],
                    Category = categories[(i * 7 + (i / 3)) % categories.Length],
                    CustomerName = customerNames[i % customerNames.Length],
                    OrderDate = new DateTime(2026, (i % 12) + 1, 1 + ((i * 5) % 28)),
                    Quantity = (i % 20) + 1,
                    Amount = Math.Round(120 + ((i * 137) % 4800) + (i % 10) / 10.0, 2),
                    Status = statuses[i % statuses.Length],
                    PaymentMethod = paymentMethods[i % paymentMethods.Length]
                });
            }
            return records;
        }
    }
}
