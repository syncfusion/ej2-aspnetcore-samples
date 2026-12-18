using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EJ2CoreSampleBrowser.Models
{
    public class WarehouseShipmentData
    {
        public WarehouseShipmentData()
        {
        }

        public WarehouseShipmentData(string shipmentID, DateTime date, string warehouseLocation, string itemDescription, int quantity, string status, string carrierName, string shipmentMethod, DateTime expectedDeliveryDate)
        {
            ShipmentID = shipmentID;
            Date = date;
            WarehouseLocation = warehouseLocation;
            ItemDescription = itemDescription;
            Quantity = quantity;
            Status = status;
            CarrierName = carrierName;
            ShipmentMethod = shipmentMethod;
            ExpectedDeliveryDate = expectedDeliveryDate;
        }

        public string ShipmentID { get; set; }
        public DateTime Date { get; set; }
        public string WarehouseLocation { get; set; }
        public string ItemDescription { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; }
        public string CarrierName { get; set; }
        public string ShipmentMethod { get; set; }
        public DateTime ExpectedDeliveryDate { get; set; }

        public static List<WarehouseShipmentData> GetAllRecords()
        {
            List<WarehouseShipmentData> shipments = new List<WarehouseShipmentData>();
            shipments.Add(new WarehouseShipmentData("SHP-0001", new DateTime(2023, 5, 12), "Chicago", "Phone Case", 34, "In Transit", "UPS", "Air", new DateTime(2023, 5, 19)));
            shipments.Add(new WarehouseShipmentData("SHP-0002", new DateTime(2023, 5, 12), "Seattle", "Laptop Sleeve", 72, "Cancelled", "USPS", "Air", new DateTime(2023, 5, 22)));
            shipments.Add(new WarehouseShipmentData("SHP-0003", new DateTime(2023, 5, 14), "Phoenix", "Phone Case", 11, "Cancelled", "FedEx", "Air", new DateTime(2023, 5, 21)));
            shipments.Add(new WarehouseShipmentData("SHP-0004", new DateTime(2023, 6, 11), "Miami", "Phone Case", 89, "Pending", "DHL", "Air", new DateTime(2023, 6, 17)));
            shipments.Add(new WarehouseShipmentData("SHP-0005", new DateTime(2023, 6, 2), "Miami", "Monitor Stand", 38, "Delivered", "USPS", "Sea", new DateTime(2023, 6, 7)));
            shipments.Add(new WarehouseShipmentData("SHP-0006", new DateTime(2023, 5, 18), "Chicago", "Keyboard", 50, "Pending", "DHL", "Air", new DateTime(2023, 5, 20)));
            shipments.Add(new WarehouseShipmentData("SHP-0007", new DateTime(2023, 5, 22), "Phoenix", "Keyboard", 92, "Pending", "DHL", "Air", new DateTime(2023, 5, 24)));
            shipments.Add(new WarehouseShipmentData("SHP-0008", new DateTime(2023, 6, 5), "Seattle", "Laptop Sleeve", 88, "In Transit", "USPS", "Sea", new DateTime(2023, 6, 14)));
            shipments.Add(new WarehouseShipmentData("SHP-0009", new DateTime(2023, 6, 11), "Phoenix", "Phone Case", 24, "Pending", "FedEx", "Ground", new DateTime(2023, 6, 18)));
            shipments.Add(new WarehouseShipmentData("SHP-0010", new DateTime(2023, 6, 7), "Phoenix", "Monitor Stand", 11, "In Transit", "DHL", "Sea", new DateTime(2023, 6, 17)));
            shipments.Add(new WarehouseShipmentData("SHP-0011", new DateTime(2023, 5, 15), "Phoenix", "Keyboard", 22, "Delivered", "FedEx", "Air", new DateTime(2023, 5, 18)));
            shipments.Add(new WarehouseShipmentData("SHP-0012", new DateTime(2023, 6, 6), "Seattle", "Laptop Sleeve", 37, "Cancelled", "DHL", "Sea", new DateTime(2023, 6, 11)));
            shipments.Add(new WarehouseShipmentData("SHP-0013", new DateTime(2023, 6, 10), "Miami", "Phone Case", 32, "Cancelled", "DHL", "Ground", new DateTime(2023, 6, 14)));
            shipments.Add(new WarehouseShipmentData("SHP-0014", new DateTime(2023, 5, 23), "Dallas", "Keyboard", 56, "Pending", "DHL", "Air", new DateTime(2023, 5, 31)));
            shipments.Add(new WarehouseShipmentData("SHP-0015", new DateTime(2023, 5, 22), "Miami", "Monitor Stand", 83, "Pending", "FedEx", "Sea", new DateTime(2023, 5, 31)));
            shipments.Add(new WarehouseShipmentData("SHP-0016", new DateTime(2023, 5, 30), "Dallas", "Phone Case", 77, "Delivered", "DHL", "Sea", new DateTime(2023, 6, 2)));
            shipments.Add(new WarehouseShipmentData("SHP-0017", new DateTime(2023, 5, 27), "Phoenix", "Laptop Sleeve", 61, "Cancelled", "USPS", "Ground", new DateTime(2023, 5, 31)));
            shipments.Add(new WarehouseShipmentData("SHP-0018", new DateTime(2023, 5, 18), "Phoenix", "Monitor Stand", 39, "In Transit", "DHL", "Sea", new DateTime(2023, 5, 20)));
            shipments.Add(new WarehouseShipmentData("SHP-0019", new DateTime(2023, 5, 21), "Miami", "Monitor Stand", 31, "Cancelled", "DHL", "Sea", new DateTime(2023, 5, 25)));
            shipments.Add(new WarehouseShipmentData("SHP-0020", new DateTime(2023, 5, 14), "Seattle", "Phone Case", 11, "Cancelled", "DHL", "Air", new DateTime(2023, 5, 20)));
            shipments.Add(new WarehouseShipmentData("SHP-0021", new DateTime(2023, 5, 19), "Chicago", "Phone Case", 24, "Delivered", "UPS", "Sea", new DateTime(2023, 5, 22)));
            shipments.Add(new WarehouseShipmentData("SHP-0022", new DateTime(2023, 6, 1), "Seattle", "Laptop Sleeve", 94, "In Transit", "UPS", "Air", new DateTime(2023, 6, 3)));
            shipments.Add(new WarehouseShipmentData("SHP-0023", new DateTime(2023, 5, 13), "Dallas", "Keyboard", 50, "Pending", "DHL", "Ground", new DateTime(2023, 5, 21)));
            shipments.Add(new WarehouseShipmentData("SHP-0024", new DateTime(2023, 5, 25), "Chicago", "Monitor Stand", 53, "Delivered", "FedEx", "Ground", new DateTime(2023, 6, 4)));
            shipments.Add(new WarehouseShipmentData("SHP-0025", new DateTime(2023, 5, 18), "Miami", "Phone Case", 48, "Cancelled", "USPS", "Sea", new DateTime(2023, 5, 24)));
            shipments.Add(new WarehouseShipmentData("SHP-0026", new DateTime(2023, 6, 11), "Seattle", "Wireless Mouse", 43, "Pending", "USPS", "Ground", new DateTime(2023, 6, 17)));
            shipments.Add(new WarehouseShipmentData("SHP-0027", new DateTime(2023, 5, 12), "Dallas", "Laptop Sleeve", 23, "Pending", "USPS", "Ground", new DateTime(2023, 5, 14)));
            shipments.Add(new WarehouseShipmentData("SHP-0028", new DateTime(2023, 5, 31), "Miami", "Monitor Stand", 49, "Delivered", "USPS", "Sea", new DateTime(2023, 6, 10)));
            shipments.Add(new WarehouseShipmentData("SHP-0029", new DateTime(2023, 6, 5), "Chicago", "Monitor Stand", 54, "Cancelled", "USPS", "Sea", new DateTime(2023, 6, 9)));
            shipments.Add(new WarehouseShipmentData("SHP-0030", new DateTime(2023, 5, 22), "Dallas", "Keyboard", 64, "In Transit", "USPS", "Air", new DateTime(2023, 5, 25)));
            shipments.Add(new WarehouseShipmentData("SHP-0031", new DateTime(2023, 6, 8), "Chicago", "Laptop Sleeve", 38, "In Transit", "USPS", "Air", new DateTime(2023, 6, 12)));
            shipments.Add(new WarehouseShipmentData("SHP-0032", new DateTime(2023, 5, 20), "Dallas", "Monitor Stand", 86, "Cancelled", "FedEx", "Air", new DateTime(2023, 5, 22)));
            shipments.Add(new WarehouseShipmentData("SHP-0033", new DateTime(2023, 6, 1), "Dallas", "Phone Case", 63, "Delivered", "FedEx", "Ground", new DateTime(2023, 6, 4)));
            shipments.Add(new WarehouseShipmentData("SHP-0034", new DateTime(2023, 6, 5), "Chicago", "Laptop Sleeve", 81, "In Transit", "DHL", "Sea", new DateTime(2023, 6, 13)));
            shipments.Add(new WarehouseShipmentData("SHP-0035", new DateTime(2023, 6, 2), "Dallas", "Phone Case", 69, "In Transit", "USPS", "Air", new DateTime(2023, 6, 6)));
            shipments.Add(new WarehouseShipmentData("SHP-0036", new DateTime(2023, 5, 16), "Dallas", "Keyboard", 81, "Pending", "DHL", "Sea", new DateTime(2023, 5, 22)));
            shipments.Add(new WarehouseShipmentData("SHP-0037", new DateTime(2023, 5, 15), "Seattle", "Monitor Stand", 23, "Pending", "DHL", "Ground", new DateTime(2023, 5, 21)));
            shipments.Add(new WarehouseShipmentData("SHP-0038", new DateTime(2023, 5, 27), "Dallas", "Keyboard", 58, "Cancelled", "DHL", "Ground", new DateTime(2023, 6, 3)));
            shipments.Add(new WarehouseShipmentData("SHP-0039", new DateTime(2023, 5, 31), "Dallas", "Wireless Mouse", 11, "Pending", "UPS", "Sea", new DateTime(2023, 6, 5)));
            shipments.Add(new WarehouseShipmentData("SHP-0040", new DateTime(2023, 5, 21), "Dallas", "Phone Case", 11, "Cancelled", "USPS", "Ground", new DateTime(2023, 5, 27)));
            shipments.Add(new WarehouseShipmentData("SHP-0041", new DateTime(2023, 5, 17), "Phoenix", "Keyboard", 52, "Pending", "UPS", "Ground", new DateTime(2023, 5, 25)));
            shipments.Add(new WarehouseShipmentData("SHP-0042", new DateTime(2023, 6, 3), "Seattle", "Keyboard", 97, "In Transit", "DHL", "Ground", new DateTime(2023, 6, 13)));
            shipments.Add(new WarehouseShipmentData("SHP-0043", new DateTime(2023, 5, 23), "Seattle", "Wireless Mouse", 27, "Cancelled", "UPS", "Air", new DateTime(2023, 5, 25)));
            shipments.Add(new WarehouseShipmentData("SHP-0044", new DateTime(2023, 5, 31), "Seattle", "Keyboard", 41, "In Transit", "FedEx", "Ground", new DateTime(2023, 6, 2)));
            shipments.Add(new WarehouseShipmentData("SHP-0045", new DateTime(2023, 5, 12), "Seattle", "Monitor Stand", 51, "Delivered", "FedEx", "Ground", new DateTime(2023, 5, 21)));
            shipments.Add(new WarehouseShipmentData("SHP-0046", new DateTime(2023, 5, 20), "Seattle", "Wireless Mouse", 20, "Pending", "DHL", "Air", new DateTime(2023, 5, 27)));
            shipments.Add(new WarehouseShipmentData("SHP-0047", new DateTime(2023, 5, 24), "Seattle", "Phone Case", 35, "Pending", "FedEx", "Air", new DateTime(2023, 5, 27)));
            shipments.Add(new WarehouseShipmentData("SHP-0048", new DateTime(2023, 5, 12), "Seattle", "Laptop Sleeve", 32, "Cancelled", "DHL", "Air", new DateTime(2023, 5, 19)));
            shipments.Add(new WarehouseShipmentData("SHP-0049", new DateTime(2023, 5, 25), "Chicago", "Wireless Mouse", 28, "Delivered", "UPS", "Sea", new DateTime(2023, 6, 3)));
            shipments.Add(new WarehouseShipmentData("SHP-0050", new DateTime(2023, 5, 25), "Phoenix", "Keyboard", 100, "Delivered", "DHL", "Ground", new DateTime(2023, 6, 2)));
            shipments.Add(new WarehouseShipmentData("SHP-0051", new DateTime(2023, 6, 7), "Seattle", "Phone Case", 34, "In Transit", "UPS", "Air", new DateTime(2023, 6, 12)));
            shipments.Add(new WarehouseShipmentData("SHP-0052", new DateTime(2023, 5, 27), "Chicago", "Keyboard", 11, "Pending", "UPS", "Ground", new DateTime(2023, 6, 2)));
            shipments.Add(new WarehouseShipmentData("SHP-0053", new DateTime(2023, 6, 6), "Chicago", "Keyboard", 25, "Pending", "FedEx", "Sea", new DateTime(2023, 6, 13)));
            shipments.Add(new WarehouseShipmentData("SHP-0054", new DateTime(2023, 5, 17), "Miami", "Wireless Mouse", 85, "In Transit", "DHL", "Ground", new DateTime(2023, 5, 19)));
            shipments.Add(new WarehouseShipmentData("SHP-0055", new DateTime(2023, 5, 12), "Dallas", "Phone Case", 55, "In Transit", "UPS", "Air", new DateTime(2023, 5, 21)));
            shipments.Add(new WarehouseShipmentData("SHP-0056", new DateTime(2023, 5, 31), "Dallas", "Laptop Sleeve", 60, "In Transit", "USPS", "Air", new DateTime(2023, 6, 9)));
            shipments.Add(new WarehouseShipmentData("SHP-0057", new DateTime(2023, 6, 5), "Seattle", "Wireless Mouse", 15, "Delivered", "UPS", "Ground", new DateTime(2023, 6, 12)));
            shipments.Add(new WarehouseShipmentData("SHP-0058", new DateTime(2023, 6, 7), "Phoenix", "Phone Case", 78, "Delivered", "FedEx", "Sea", new DateTime(2023, 6, 13)));
            shipments.Add(new WarehouseShipmentData("SHP-0059", new DateTime(2023, 6, 6), "Dallas", "Laptop Sleeve", 44, "Delivered", "DHL", "Air", new DateTime(2023, 6, 10)));
            shipments.Add(new WarehouseShipmentData("SHP-0060", new DateTime(2023, 5, 21), "Phoenix", "Laptop Sleeve", 39, "Pending", "FedEx", "Sea", new DateTime(2023, 5, 24)));
            return shipments;
        }
    }
}