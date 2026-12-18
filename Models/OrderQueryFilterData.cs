namespace EJ2CoreSampleBrowser.Models;

public class OrderQueryFilterData
{
    public int OrderID { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Product { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public double Amount { get; set; }

    public static List<OrderQueryFilterData> GetAllRecords()
    {
        return new List<OrderQueryFilterData>
        {
            new() { OrderID = 1001, CustomerName = "Eve Green", Product = "Laptop", Status = "Shipped", Region = "North", OrderDate = new DateTime(2025, 4, 25), Amount = 148.14 },
            new() { OrderID = 1002, CustomerName = "Jack Black", Product = "Bag", Status = "Canceled", Region = "South", OrderDate = new DateTime(2025, 1, 17), Amount = 39.50 },
            new() { OrderID = 1003, CustomerName = "David Brown", Product = "Shoe", Status = "Pending", Region = "East", OrderDate = new DateTime(2025, 10, 15), Amount = 206.85 },
            new() { OrderID = 1004, CustomerName = "Olivia Purple", Product = "Headphone", Status = "Ready To Ship", Region = "West", OrderDate = new DateTime(2025, 10, 29), Amount = 285.41 },
            new() { OrderID = 1005, CustomerName = "Alice Johnson", Product = "Tablet", Status = "In Transit", Region = "Central", OrderDate = new DateTime(2025, 5, 23), Amount = 163.92 },
            new() { OrderID = 1006, CustomerName = "Grace Lee", Product = "Bag", Status = "In Transit", Region = "North", OrderDate = new DateTime(2025, 2, 19), Amount = 365.39 },
            new() { OrderID = 1007, CustomerName = "Noah Green", Product = "Laptop", Status = "Pending", Region = "South", OrderDate = new DateTime(2025, 8, 24), Amount = 540.87 },
            new() { OrderID = 1008, CustomerName = "Henry Taylor", Product = "Shoe", Status = "Pending", Region = "East", OrderDate = new DateTime(2025, 11, 18), Amount = 622.33 },
            new() { OrderID = 1009, CustomerName = "Kelly Gray", Product = "Headphone", Status = "Pending", Region = "West", OrderDate = new DateTime(2025, 1, 24), Amount = 664.65 },
            new() { OrderID = 1010, CustomerName = "Henry Taylor", Product = "Headphone", Status = "Pending", Region = "Central", OrderDate = new DateTime(2025, 7, 14), Amount = 285.19 },
            new() { OrderID = 1011, CustomerName = "Alice Johnson", Product = "Phone", Status = "Out For Delivery", Region = "North", OrderDate = new DateTime(2025, 4, 18), Amount = 673.47 },
            new() { OrderID = 1012, CustomerName = "Noah Green", Product = "Watch", Status = "Canceled", Region = "South", OrderDate = new DateTime(2025, 3, 25), Amount = 467.64 },
            new() { OrderID = 1013, CustomerName = "Jack Black", Product = "Headphone", Status = "In Transit", Region = "East", OrderDate = new DateTime(2025, 1, 29), Amount = 236.76 },
            new() { OrderID = 1014, CustomerName = "Mia Blue", Product = "Tablet", Status = "Ready To Ship", Region = "West", OrderDate = new DateTime(2025, 2, 3), Amount = 218.87 },
            new() { OrderID = 1015, CustomerName = "Carol Davis", Product = "Camera", Status = "Delivered", Region = "Central", OrderDate = new DateTime(2025, 11, 26), Amount = 464.26 },
            new() { OrderID = 1016, CustomerName = "Frank Miller", Product = "Headphone", Status = "Ready To Ship", Region = "North", OrderDate = new DateTime(2025, 10, 27), Amount = 434.15 },
            new() { OrderID = 1017, CustomerName = "Rose Pink", Product = "Headphone", Status = "Shipped", Region = "South", OrderDate = new DateTime(2025, 9, 18), Amount = 498.58 },
            new() { OrderID = 1018, CustomerName = "Grace Lee", Product = "Watch", Status = "Shipped", Region = "East", OrderDate = new DateTime(2025, 12, 15), Amount = 427.94 },
            new() { OrderID = 1019, CustomerName = "Quinn Yellow", Product = "Tablet", Status = "Ready To Ship", Region = "West", OrderDate = new DateTime(2025, 9, 28), Amount = 258.90 },
            new() { OrderID = 1020, CustomerName = "Grace Lee", Product = "Shoe", Status = "Shipped", Region = "Central", OrderDate = new DateTime(2025, 11, 25), Amount = 346.77 },
            new() { OrderID = 1021, CustomerName = "Olivia Purple", Product = "Watch", Status = "Shipped", Region = "North", OrderDate = new DateTime(2025, 1, 2), Amount = 954.28 },
            new() { OrderID = 1022, CustomerName = "Ivy White", Product = "Watch", Status = "Pending", Region = "South", OrderDate = new DateTime(2025, 11, 17), Amount = 305.46 },
            new() { OrderID = 1023, CustomerName = "Noah Green", Product = "Headphone", Status = "Shipped", Region = "East", OrderDate = new DateTime(2025, 7, 11), Amount = 764.89 },
            new() { OrderID = 1024, CustomerName = "Ivy White", Product = "Shirt", Status = "Out For Delivery", Region = "West", OrderDate = new DateTime(2025, 9, 8), Amount = 29.28 },
            new() { OrderID = 1025, CustomerName = "Bob Wilson", Product = "Headphone", Status = "Pending", Region = "Central", OrderDate = new DateTime(2025, 5, 4), Amount = 879.23 },
            new() { OrderID = 1026, CustomerName = "Henry Taylor", Product = "Camera", Status = "Pending", Region = "North", OrderDate = new DateTime(2025, 9, 30), Amount = 768.18 },
            new() { OrderID = 1027, CustomerName = "Paul Orange", Product = "Shoe", Status = "Shipped", Region = "South", OrderDate = new DateTime(2025, 5, 16), Amount = 532.40 },
            new() { OrderID = 1028, CustomerName = "Carol Davis", Product = "Shoe", Status = "Canceled", Region = "East", OrderDate = new DateTime(2025, 6, 9), Amount = 405.00 },
            new() { OrderID = 1029, CustomerName = "Leo Red", Product = "Shoe", Status = "Shipped", Region = "West", OrderDate = new DateTime(2025, 3, 3), Amount = 255.43 },
            new() { OrderID = 1030, CustomerName = "Mia Blue", Product = "Shirt", Status = "Shipped", Region = "Central", OrderDate = new DateTime(2025, 10, 29), Amount = 228.02 }
        };
    }
}
