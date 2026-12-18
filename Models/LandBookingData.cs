namespace EJ2CoreSampleBrowser.Models;

public class LandBookingData
{
    private static readonly string[] CustomerNames =
    {
        "John Miller", "Emily Clark", "Michael Scott", "Sophia Adams", "David Johnson",
        "Olivia Brown", "James Wilson", "Ava Martinez", "William Taylor", "Mia Anderson",
        "Daniel Thomas", "Charlotte White", "Matthew Harris", "Amelia Martin", "Christopher Lee",
        "Harper Walker", "Joshua Hall", "Evelyn Allen", "Andrew Young", "Abigail King"
    };

    private static readonly string[] PropertyAreas =
    {
        "Grand Canyon Estate", "Niagara Falls Ridge", "Lake District Meadows",
        "Sydney Coastal Plains", "Bavarian Highlands", "Provence Fields",
        "Barcelona Coastline", "Tuscany Vineyards", "Amsterdam Canal View",
        "Stockholm Archipelago", "Oslo Fjord Lands", "Swiss Alps Valley",
        "Vienna Countryside", "Brussels Green Zone", "Copenhagen Harbor Side",
        "Helsinki Forest Edge", "Dublin Countryside", "Queenstown Hills",
        "Mount Fuji Base Lands", "Jeju Island Estates"
    };

    private static readonly string[] Locations =
    {
        "USA", "Canada", "UK", "Australia", "Germany",
        "France", "Spain", "Italy", "Netherlands", "Sweden",
        "Norway", "Switzerland", "Austria", "Belgium", "Denmark",
        "Finland", "Ireland", "New Zealand", "Japan", "South Korea"
    };

    public string BookingID { get; set; }
    public string CustomerName { get; set; }
    public string PropertyArea { get; set; }
    public string Location { get; set; }
    public DateTime BookingDate { get; set; }
    public string PaymentStatus { get; set; }
    public int PaymentAmount { get; set; }
    public double CustomerRating { get; set; }

    public static List<LandBookingData> GetAllBookings()
    {
        string[] paymentStatuses = { "Paid", "Pending", "Failed" };

        return Enumerable.Range(0, 300)
            .Select(index => new LandBookingData
            {
                BookingID = $"BK{1001 + index}",
                CustomerName = CustomerNames[index % CustomerNames.Length],
                PropertyArea = PropertyAreas[index % PropertyAreas.Length],
                Location = Locations[index % Locations.Length],
                BookingDate = new DateTime(
                    2025 + index % 2,
                    (index * 7 % 12) + 1,
                    (index * 13 % 28) + 1),
                PaymentStatus = paymentStatuses[index % paymentStatuses.Length],
                PaymentAmount = 250 + ((index * 17) % 450),
                CustomerRating = Math.Round(3.5 + ((index * 7) % 15) * 0.1, 1)
            })
            .ToList();
    }
}
