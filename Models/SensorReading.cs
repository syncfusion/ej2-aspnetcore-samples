using System;
using System.Collections.Generic;

namespace EJ2CoreSampleBrowser.Models
{
    public class SensorReading
    {
        public string SensorID { get; set; }
        public string Location { get; set; }
        public double Temperature { get; set; }
        public double Pressure { get; set; }
        public int Humidity { get; set; }
        public double Voltage { get; set; }
        public double Current { get; set; }
        public int SignalStrength { get; set; }

        private static readonly string[] Locations =
        {
            "Seattle Hub", "Austin Node", "Berlin Relay", "Toronto Gate", "London Node",
            "Bengaluru Hub", "Sydney Link", "Chicago Relay", "Paris Gateway", "Mumbai Unit",
            "Denver Station", "Singapore Core", "São Paulo Node", "Tokyo Mesh", "Phoenix Grid",
            "New York Hub", "Melbourne Link", "Madrid Relay", "Dallas Node", "Osaka Core",
            "Dublin Point", "Cape Town Link", "Vancouver Node", "Dubai Beacon", "Helsinki Relay",
            "Kuala Lumpur Core", "Mexico City Hub", "Zurich Station", "Auckland Mesh", "Riyadh Gateway",
            "Rome Pulse", "Lisbon Grid", "Busan Link", "Santiago Node", "Bogotá Beacon",
            "Manchester Relay", "Jakarta Core", "Brisbane Hub", "Warsaw Station", "Oslo Link",
            "Chennai Node", "Lyon Grid", "Pretoria Beacon", "Glasgow Relay", "Hanoi Core",
            "Perth Hub", "Brussels Link", "Budapest Node", "Doha Gateway"
        };

        // Values use integer arithmetic scaled by 10 or 100 so the decimals match the JavaScript sample exactly.
        public static List<SensorReading> GetAllReadings()
        {
            var readings = new List<SensorReading>();
            for (int index = 0; index < 300; index++)
            {
                int locationIndex = (index * 17 + (index % 11) * 7 + index / 4) % Locations.Length;
                int baseTemperature = 16 + (index * 7) % 18;

                readings.Add(new SensorReading
                {
                    SensorID = "SEN-" + (1001 + index),
                    Location = Locations[locationIndex],
                    Temperature = (baseTemperature * 10 + (index % 5) * 3) / 10.0,
                    Pressure = (995 + (index * 13) % 30) / 10.0,
                    Humidity = 35 + index % 31,
                    Voltage = (324 + (index * 9) % 16) / 100.0,
                    Current = (80 + (index * 5) % 25) / 100.0,
                    SignalStrength = 72 + index % 20
                });
            }
            return readings;
        }
    }
}
