namespace EJ2CoreSampleBrowser.Models;

public class MarketStockData
{
    public string StockId { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string Exchange { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public long Volume { get; set; }
    public decimal NetChange { get; set; }
    public decimal ChangePercent { get; set; }
    public string Rating { get; set; } = string.Empty;
    public DateTime LastUpdated { get; set; }

    public static List<MarketStockData> GetAllRecords()
    {
        var lastUpdated = new DateTime(2026, 3, 14, 9, 30, 0);

        return new List<MarketStockData>
        {
            new() { StockId = "STK-101", Symbol = "NVST", CompanyName = "Northstar Venture Group", Exchange = "NASDAQ", Country = "United States", City = "New York", Sector = "Financial Services", Price = 184.50m, Volume = 42300, NetChange = 2.35m, ChangePercent = 1.29m, Rating = "Strong Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-102", Symbol = "BFRD", CompanyName = "Bluefjord Logistics", Exchange = "NYSE", Country = "United States", City = "Seattle", Sector = "Logistics", Price = 92.15m, Volume = 28400, NetChange = -1.10m, ChangePercent = -1.18m, Rating = "Hold", LastUpdated = lastUpdated },
            new() { StockId = "STK-103", Symbol = "AETR", CompanyName = "Aether Cloud Systems", Exchange = "NASDAQ", Country = "United States", City = "Austin", Sector = "Cloud Infrastructure", Price = 310.80m, Volume = 51200, NetChange = 4.60m, ChangePercent = 1.50m, Rating = "Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-104", Symbol = "APEX", CompanyName = "Apex Precision Tools", Exchange = "NYSE", Country = "United States", City = "Chicago", Sector = "Manufacturing", Price = 64.20m, Volume = 19800, NetChange = 0.85m, ChangePercent = 1.34m, Rating = "Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-105", Symbol = "CRST", CompanyName = "Crestline Medical Labs", Exchange = "NASDAQ", Country = "United States", City = "Boston", Sector = "Healthcare", Price = 145.75m, Volume = 15300, NetChange = -2.40m, ChangePercent = -1.62m, Rating = "Underperform", LastUpdated = lastUpdated },
            new() { StockId = "STK-106", Symbol = "SNMS", CompanyName = "Sunmesa Foods Corp", Exchange = "NYSE", Country = "United States", City = "Denver", Sector = "Consumer Staples", Price = 78.40m, Volume = 22100, NetChange = 1.15m, ChangePercent = 1.49m, Rating = "Hold", LastUpdated = lastUpdated },
            new() { StockId = "STK-107", Symbol = "VRDT", CompanyName = "Verdant Clean Tech", Exchange = "LSE", Country = "United Kingdom", City = "London", Sector = "Clean Energy", Price = 52.30m, Volume = 34100, NetChange = 1.45m, ChangePercent = 2.85m, Rating = "Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-108", Symbol = "INNO", CompanyName = "InnoTech Automotive", Exchange = "XETRA", Country = "Germany", City = "Munich", Sector = "Automotive", Price = 118.90m, Volume = 17800, NetChange = -0.95m, ChangePercent = -0.79m, Rating = "Hold", LastUpdated = lastUpdated },
            new() { StockId = "STK-109", Symbol = "SMRA", CompanyName = "Samudra Maritime Port", Exchange = "NSE", Country = "India", City = "Mumbai", Sector = "Maritime", Price = 44.60m, Volume = 62400, NetChange = 0.70m, ChangePercent = 1.59m, Rating = "Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-110", Symbol = "KITA", CompanyName = "Kita Robotics Robotics", Exchange = "TSE", Country = "Japan", City = "Tokyo", Sector = "Robotics", Price = 205.10m, Volume = 39500, NetChange = 3.20m, ChangePercent = 1.58m, Rating = "Strong Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-111", Symbol = "SLAR", CompanyName = "Solaria Solar Energy", Exchange = "B3", Country = "Brazil", City = "Sao Paulo", Sector = "Renewable Energy", Price = 38.75m, Volume = 27900, NetChange = -0.65m, ChangePercent = -1.65m, Rating = "Underperform", LastUpdated = lastUpdated },
            new() { StockId = "STK-112", Symbol = "AURN", CompanyName = "Aurora BioTherapeutics", Exchange = "TSX", Country = "Canada", City = "Toronto", Sector = "Biotechnology", Price = 87.60m, Volume = 18700, NetChange = 1.80m, ChangePercent = 2.10m, Rating = "Strong Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-113", Symbol = "OASIS", CompanyName = "Oasis Desalination Systems", Exchange = "ADX", Country = "United Arab Emirates", City = "Abu Dhabi", Sector = "Utilities", Price = 63.40m, Volume = 21300, NetChange = 0.50m, ChangePercent = 0.79m, Rating = "Hold", LastUpdated = lastUpdated },
            new() { StockId = "STK-114", Symbol = "KAPL", CompanyName = "Kalahari Copper Mining", Exchange = "JSE", Country = "South Africa", City = "Johannesburg", Sector = "Materials", Price = 49.20m, Volume = 33800, NetChange = -1.30m, ChangePercent = -2.57m, Rating = "Underperform", LastUpdated = lastUpdated },
            new() { StockId = "STK-115", Symbol = "PACF", CompanyName = "Pacific Rim Freightlines", Exchange = "ASX", Country = "Australia", City = "Sydney", Sector = "Shipping", Price = 112.50m, Volume = 24600, NetChange = 2.10m, ChangePercent = 1.90m, Rating = "Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-116", Symbol = "GRNV", CompanyName = "Greenvale Energy", Exchange = "NASDAQ", Country = "United States", City = "Portland", Sector = "Renewable Energy", Price = 76.35m, Volume = 31700, NetChange = 1.25m, ChangePercent = 1.67m, Rating = "Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-117", Symbol = "MDRN", CompanyName = "Modern Materials Group", Exchange = "NYSE", Country = "United States", City = "Houston", Sector = "Materials", Price = 132.60m, Volume = 24600, NetChange = -0.85m, ChangePercent = -0.64m, Rating = "Hold", LastUpdated = lastUpdated },
            new() { StockId = "STK-118", Symbol = "CLDX", CompanyName = "Cloudex Digital Services", Exchange = "NASDAQ", Country = "United States", City = "San Francisco", Sector = "Cloud Infrastructure", Price = 248.90m, Volume = 58700, NetChange = 5.40m, ChangePercent = 2.22m, Rating = "Strong Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-119", Symbol = "NORD", CompanyName = "Nordic Harbor Systems", Exchange = "OMX", Country = "Sweden", City = "Stockholm", Sector = "Logistics", Price = 91.25m, Volume = 19400, NetChange = 0.60m, ChangePercent = 0.66m, Rating = "Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-120", Symbol = "MEDA", CompanyName = "Medaxis Research", Exchange = "LSE", Country = "United Kingdom", City = "Cambridge", Sector = "Biotechnology", Price = 67.80m, Volume = 22800, NetChange = -1.35m, ChangePercent = -1.95m, Rating = "Underperform", LastUpdated = lastUpdated },
            new() { StockId = "STK-121", Symbol = "VOLT", CompanyName = "Volterra Mobility", Exchange = "XETRA", Country = "Germany", City = "Berlin", Sector = "Automotive", Price = 156.40m, Volume = 36200, NetChange = 2.75m, ChangePercent = 1.79m, Rating = "Strong Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-122", Symbol = "PACR", CompanyName = "Pacific Crest Foods", Exchange = "ASX", Country = "Australia", City = "Melbourne", Sector = "Consumer Staples", Price = 42.15m, Volume = 15300, NetChange = 0.25m, ChangePercent = 0.60m, Rating = "Hold", LastUpdated = lastUpdated },
            new() { StockId = "STK-123", Symbol = "RIVR", CompanyName = "Riverstone Water Utilities", Exchange = "TSX", Country = "Canada", City = "Vancouver", Sector = "Utilities", Price = 58.70m, Volume = 28700, NetChange = 1.05m, ChangePercent = 1.82m, Rating = "Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-124", Symbol = "ORBT", CompanyName = "Orbit Aerospace", Exchange = "NYSE", Country = "United States", City = "Orlando", Sector = "Aerospace", Price = 203.50m, Volume = 41900, NetChange = -3.20m, ChangePercent = -1.55m, Rating = "Hold", LastUpdated = lastUpdated },
            new() { StockId = "STK-125", Symbol = "HZNK", CompanyName = "Horizon Bankshares", Exchange = "NSE", Country = "India", City = "Bengaluru", Sector = "Financial Services", Price = 36.95m, Volume = 73800, NetChange = 0.90m, ChangePercent = 2.50m, Rating = "Strong Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-126", Symbol = "KAIJ", CompanyName = "Kaiju Robotics", Exchange = "TSE", Country = "Japan", City = "Osaka", Sector = "Robotics", Price = 174.30m, Volume = 30600, NetChange = 2.15m, ChangePercent = 1.25m, Rating = "Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-127", Symbol = "CSTL", CompanyName = "Castile BioLabs", Exchange = "BME", Country = "Spain", City = "Madrid", Sector = "Healthcare", Price = 83.10m, Volume = 17700, NetChange = -0.70m, ChangePercent = -0.84m, Rating = "Hold", LastUpdated = lastUpdated },
            new() { StockId = "STK-128", Symbol = "DELT", CompanyName = "Delta Maritime Holdings", Exchange = "SGX", Country = "Singapore", City = "Singapore", Sector = "Shipping", Price = 109.60m, Volume = 25600, NetChange = 1.70m, ChangePercent = 1.58m, Rating = "Buy", LastUpdated = lastUpdated },
            new() { StockId = "STK-129", Symbol = "AURA", CompanyName = "Aurora Mining Corporation", Exchange = "JSE", Country = "South Africa", City = "Cape Town", Sector = "Mining", Price = 47.85m, Volume = 33200, NetChange = -1.10m, ChangePercent = -2.25m, Rating = "Underperform", LastUpdated = lastUpdated },
            new() { StockId = "STK-130", Symbol = "NOVA", CompanyName = "Novacore Technology Group", Exchange = "NASDAQ", Country = "United States", City = "Raleigh", Sector = "Technology", Price = 294.75m, Volume = 64100, NetChange = 6.25m, ChangePercent = 2.16m, Rating = "Strong Buy", LastUpdated = lastUpdated }
        };
    }
}
