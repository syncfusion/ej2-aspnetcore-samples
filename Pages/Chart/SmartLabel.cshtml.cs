using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EJ2CoreSampleBrowser.Pages.Chart
{
    public class SmartLabelModel : PageModel
    {
        public GdpData Data { get; set; }
        public string[] Overflow { get; set; }
        public string[] Connectors { get; set; }
        public string[] LabelTexts { get; set; }

        public void OnGet()
        {
            Data = WorldGdp.Load();
            Overflow = new string[] { "Ellipsis", "Clip", "Wrap" };
            Connectors = new string[] { "Line", "Curve" };
            LabelTexts = new string[] { "Economy", "Economy and share" };
        }
    }

    public class Economy
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public int Year { get; set; }
        public double Gdp { get; set; }
        public int Rank { get; set; }
        /// <summary>GDP in billions of US dollars. This is the value plotted on the pie.</summary>
        public double Billions { get; set; }
    }

    public class GdpData
    {
        public List<Economy> Economies { get; set; }
        public int LatestYear { get; set; }
    }

    /// <summary>World GDP by economy (World Bank, NY.GDP.MKTP.CD): static snapshot.</summary>
    public static class WorldGdp
    {
        private static GdpData cache;

        public static string FormatUsd(double value)
        {
            if (value >= 1e12) { return "$" + (value / 1e12).ToString("N2", CultureInfo.InvariantCulture) + " T"; }
            if (value >= 1e9) { return "$" + (value / 1e9).ToString("N1", CultureInfo.InvariantCulture) + " B"; }
            return "$" + (value / 1e6).ToString("N0", CultureInfo.InvariantCulture) + " M";
        }

        public static string FormatPct(double value)
        {
            return value.ToString(value < 0.1 ? "N2" : "N1", CultureInfo.InvariantCulture) + "%";
        }

        /// <summary>The embedded World Bank snapshot, built once and shared.</summary>
        public static GdpData Load()
        {
            if (cache == null) { cache = ToEconomies(SnapshotRows()); }
            return cache;
        }

        private class Row
        {
            public string Code;
            public string Name;
            public int Year;
            public double Gdp;
        }

        /// <summary>Ranks the rows by GDP, largest first.</summary>
        private static GdpData ToEconomies(IEnumerable<Row> rows)
        {
            var list = rows.ToList();
            int latestYear = list.Max(r => r.Year);
            var economies = list.OrderByDescending(r => r.Gdp)
                .Select(r => new Economy { Code = r.Code, Name = r.Name, Year = r.Year, Gdp = r.Gdp, Billions = r.Gdp / 1e9 }).ToList();
            for (int i = 0; i < economies.Count; i++) { economies[i].Rank = i + 1; }
            return new GdpData { Economies = economies, LatestYear = latestYear };
        }

        // World Bank GDP (current US$, NY.GDP.MKTP.CD, CC BY 4.0), latest value per economy: [ISO3 code, economy name, year, GDP in US$], regional and income aggregates already removed.
        private static IEnumerable<Row> SnapshotRows()
        {
            var data = new object[][]
            {
                new object[] { "USA", "United States", 2025, 30769700000000d },
                new object[] { "CHN", "China", 2025, 19498039388043d },
                new object[] { "DEU", "Germany", 2025, 5050922925047d },
                new object[] { "JPN", "Japan", 2025, 4435162999977d },
                new object[] { "GBR", "United Kingdom", 2025, 4002587541846d },
                new object[] { "IND", "India", 2025, 3956067115772d },
                new object[] { "FRA", "France", 2025, 3366315927447d },
                new object[] { "RUS", "Russian Federation", 2025, 2561310169359d },
                new object[] { "ITA", "Italy", 2025, 2551556954100d },
                new object[] { "CAN", "Canada", 2025, 2319899772426d },
                new object[] { "BRA", "Brazil", 2025, 2279920092492d },
                new object[] { "ESP", "Spain", 2025, 1906453309986d },
                new object[] { "KOR", "Korea, Rep.", 2025, 1872374961553d },
                new object[] { "MEX", "Mexico", 2025, 1832641364776d },
                new object[] { "AUS", "Australia", 2025, 1798518933689d },
                new object[] { "TUR", "Turkiye", 2025, 1597293229287d },
                new object[] { "IDN", "Indonesia", 2025, 1445642584164d },
                new object[] { "NLD", "Netherlands", 2025, 1332767651100d },
                new object[] { "SAU", "Saudi Arabia", 2025, 1276942933333d },
                new object[] { "CHE", "Switzerland", 2025, 1043529899251d },
                new object[] { "POL", "Poland", 2025, 1035491784197d },
                new object[] { "BEL", "Belgium", 2025, 725466462860d },
                new object[] { "IRL", "Ireland", 2025, 721701359046d },
                new object[] { "ARG", "Argentina", 2025, 683097891619d },
                new object[] { "SWE", "Sweden", 2025, 668998664082d },
                new object[] { "ISR", "Israel", 2025, 610777842874d },
                new object[] { "SGP", "Singapore", 2025, 603869516999d },
                new object[] { "AUT", "Austria", 2025, 579470021095d },
                new object[] { "THA", "Thailand", 2025, 577009981112d },
                new object[] { "ARE", "United Arab Emirates", 2024, 552324919096d },
                new object[] { "NOR", "Norway", 2025, 530755719439d },
                new object[] { "VNM", "Viet Nam", 2025, 514697215165d },
                new object[] { "PHL", "Philippines", 2025, 487086123720d },
                new object[] { "MYS", "Malaysia", 2025, 472193128645d },
                new object[] { "DNK", "Denmark", 2025, 462526660468d },
                new object[] { "COL", "Colombia", 2025, 457410034203d },
                new object[] { "BGD", "Bangladesh", 2025, 456319229256d },
                new object[] { "ROU", "Romania", 2025, 428677977855d },
                new object[] { "HKG", "Hong Kong SAR, China", 2025, 427310315922d },
                new object[] { "ZAF", "South Africa", 2025, 427184325997d },
                new object[] { "PAK", "Pakistan", 2025, 407307214476d },
                new object[] { "CZE", "Czechia", 2025, 391026962800d },
                new object[] { "EGY", "Egypt, Arab Rep.", 2025, 365254630180d },
                new object[] { "IRN", "Iran, Islamic Rep.", 2025, 362682115433d },
                new object[] { "CHL", "Chile", 2025, 357371159575d },
                new object[] { "PRT", "Portugal", 2025, 346639825142d },
                new object[] { "PER", "Peru", 2025, 334854659182d },
                new object[] { "FIN", "Finland", 2025, 317039368820d },
                new object[] { "KAZ", "Kazakhstan", 2025, 306239209650d },
                new object[] { "NGA", "Nigeria", 2025, 290794361542d },
                new object[] { "DZA", "Algeria", 2025, 287031225988d },
                new object[] { "GRC", "Greece", 2025, 280635521324d },
                new object[] { "NZL", "New Zealand", 2025, 264057413740d },
                new object[] { "IRQ", "Iraq", 2025, 254367293538d },
                new object[] { "HUN", "Hungary", 2025, 246490213513d },
                new object[] { "QAT", "Qatar", 2025, 215559615385d },
                new object[] { "UKR", "Ukraine", 2025, 214233312784d },
                new object[] { "MAR", "Morocco", 2025, 182374250612d },
                new object[] { "KWT", "Kuwait", 2025, 157209026926d },
                new object[] { "SVK", "Slovak Republic", 2025, 154530066507d },
                new object[] { "UZB", "Uzbekistan", 2025, 147038081129d },
                new object[] { "KEN", "Kenya", 2025, 135941278879d },
                new object[] { "BGR", "Bulgaria", 2025, 130777235530d },
                new object[] { "ECU", "Ecuador", 2025, 130320560400d },
                new object[] { "PRI", "Puerto Rico (US)", 2025, 129368484000d },
                new object[] { "DOM", "Dominican Republic", 2025, 127407463759d },
                new object[] { "ETH", "Ethiopia", 2025, 126358758448d },
                new object[] { "GTM", "Guatemala", 2025, 123306008821d },
                new object[] { "AGO", "Angola", 2025, 122174889424d },
                new object[] { "GHA", "Ghana", 2025, 114209905279d },
                new object[] { "OMN", "Oman", 2025, 109604780696d },
                new object[] { "LKA", "Sri Lanka", 2025, 108825231671d },
                new object[] { "HRV", "Croatia", 2025, 105060182186d },
                new object[] { "CRI", "Costa Rica", 2025, 102904921157d },
                new object[] { "LUX", "Luxembourg", 2025, 101157829491d },
                new object[] { "SRB", "Serbia", 2025, 99953324473d },
                new object[] { "CIV", "Cote d'Ivoire", 2025, 99773555666d },
                new object[] { "VEN", "Venezuela, RB", 2025, 99661244156d },
                new object[] { "LTU", "Lithuania", 2025, 95210150818d },
                new object[] { "BLR", "Belarus", 2025, 93397215864d },
                new object[] { "COD", "Congo, Dem. Rep.", 2025, 91030531317d },
                new object[] { "PAN", "Panama", 2025, 90462600000d },
                new object[] { "TZA", "Tanzania", 2025, 90143496090d },
                new object[] { "URY", "Uruguay", 2025, 85347696278d },
                new object[] { "MMR", "Myanmar", 2025, 81665773810d },
                new object[] { "SVN", "Slovenia", 2025, 79648204979d },
                new object[] { "AZE", "Azerbaijan", 2025, 75937647059d },
                new object[] { "BOL", "Bolivia", 2025, 64768947525d },
                new object[] { "UGA", "Uganda", 2025, 61985829288d },
                new object[] { "JOR", "Jordan", 2025, 61610052535d },
                new object[] { "SDN", "Sudan", 2025, 60162634574d },
                new object[] { "CMR", "Cameroon", 2025, 58933453924d },
                new object[] { "TUN", "Tunisia", 2025, 57502836548d },
                new object[] { "MAC", "Macao SAR, China", 2025, 52061007670d },
                new object[] { "KHM", "Cambodia", 2025, 51267065843d },
                new object[] { "ZWE", "Zimbabwe", 2025, 51215643906d },
                new object[] { "TKM", "Turkmenistan", 2025, 49828621356d },
                new object[] { "PRY", "Paraguay", 2025, 49278227554d },
                new object[] { "BHR", "Bahrain", 2025, 48965725532d },
                new object[] { "LVA", "Latvia", 2025, 48618869160d },
                new object[] { "LBY", "Libya", 2025, 48098909614d },
                new object[] { "EST", "Estonia", 2025, 47030833799d },
                new object[] { "NPL", "Nepal", 2025, 45489810283d },
                new object[] { "CYP", "Cyprus", 2025, 41225787247d },
                new object[] { "HND", "Honduras", 2025, 39601409103d },
                new object[] { "ISL", "Iceland", 2025, 38582528789d },
                new object[] { "GEO", "Georgia", 2025, 38143612855d },
                new object[] { "SEN", "Senegal", 2025, 37006536238d },
                new object[] { "SLV", "El Salvador", 2025, 36708110000d },
                new object[] { "BIH", "Bosnia and Herzegovina", 2025, 32599982936d },
                new object[] { "PNG", "Papua New Guinea", 2025, 32498658654d },
                new object[] { "HTI", "Haiti", 2025, 32077278409d },
                new object[] { "ALB", "Albania", 2025, 30540188271d },
                new object[] { "MLI", "Mali", 2025, 30069148581d },
                new object[] { "ARM", "Armenia", 2025, 29243452882d },
                new object[] { "ZMB", "Zambia", 2025, 28879806220d },
                new object[] { "GIN", "Guinea", 2025, 28346024753d },
                new object[] { "MLT", "Malta", 2025, 27771821561d },
                new object[] { "BFA", "Burkina Faso", 2025, 27627297461d },
                new object[] { "GUY", "Guyana", 2025, 27097477218d },
                new object[] { "LBN", "Lebanon", 2024, 25971643441d },
                new object[] { "TTO", "Trinidad and Tobago", 2025, 25942749718d },
                new object[] { "MNG", "Mongolia", 2025, 25369107325d },
                new object[] { "BEN", "Benin", 2025, 24566420904d },
                new object[] { "JAM", "Jamaica", 2025, 22704903218d },
                new object[] { "KGZ", "Kyrgyz Republic", 2025, 22623752095d },
                new object[] { "MOZ", "Mozambique", 2025, 22337997046d },
                new object[] { "NIC", "Nicaragua", 2025, 22237167113d },
                new object[] { "NER", "Niger", 2025, 21646191388d },
                new object[] { "TCD", "Chad", 2025, 21472835225d },
                new object[] { "GAB", "Gabon", 2025, 21427119323d },
                new object[] { "MDA", "Moldova", 2025, 20351796275d },
                new object[] { "BWA", "Botswana", 2025, 19928479839d },
                new object[] { "MDG", "Madagascar", 2025, 19620352036d },
                new object[] { "MKD", "North Macedonia", 2025, 19101199817d },
                new object[] { "LAO", "Lao PDR", 2025, 18302970219d },
                new object[] { "AFG", "Afghanistan", 2024, 17778508876d },
                new object[] { "TJK", "Tajikistan", 2025, 17660626562d },
                new object[] { "PSE", "West Bank and Gaza", 2025, 17167100000d },
                new object[] { "RWA", "Rwanda", 2025, 16372132990d },
                new object[] { "COG", "Congo, Rep.", 2025, 16306633779d },
                new object[] { "MUS", "Mauritius", 2025, 16157804492d },
                new object[] { "BHS", "Bahamas, The", 2024, 15832800000d },
                new object[] { "NAM", "Namibia", 2025, 15080340654d },
                new object[] { "BRN", "Brunei Darussalam", 2025, 15031980994d },
                new object[] { "MWI", "Malawi", 2025, 14918276698d },
                new object[] { "SOM", "Somalia, Fed. Rep.", 2025, 12995200000d },
                new object[] { "GNQ", "Equatorial Guinea", 2025, 12823210426d },
                new object[] { "XKX", "Kosovo", 2025, 12456403307d },
                new object[] { "TGO", "Togo", 2025, 11889949067d },
                new object[] { "MRT", "Mauritania", 2025, 11679910946d },
                new object[] { "MCO", "Monaco", 2024, 11125788838d },
                new object[] { "MNE", "Montenegro", 2025, 9232801465d },
                new object[] { "BMU", "Bermuda", 2024, 9194499000d },
                new object[] { "LIE", "Liechtenstein", 2024, 8905764270d },
                new object[] { "NCL", "New Caledonia", 2024, 8548919387d },
                new object[] { "BRB", "Barbados", 2025, 8016550000d },
                new object[] { "CYM", "Cayman Islands", 2024, 7765336505d },
                new object[] { "MDV", "Maldives", 2025, 7741066861d },
                new object[] { "SLE", "Sierra Leone", 2025, 7464157904d },
                new object[] { "PYF", "French Polynesia", 2024, 6323716355d },
                new object[] { "FJI", "Fiji", 2025, 6198013062d },
                new object[] { "LBR", "Liberia", 2025, 5245938900d },
                new object[] { "SWZ", "Eswatini", 2025, 5160679613d },
                new object[] { "DJI", "Djibouti", 2025, 4624533092d },
                new object[] { "SUR", "Suriname", 2025, 4523657797d },
                new object[] { "AND", "Andorra", 2025, 4500982732d },
                new object[] { "ABW", "Aruba", 2024, 4167588070d },
                new object[] { "FRO", "Faroe Islands", 2024, 4052937170d },
                new object[] { "BTN", "Bhutan", 2025, 3579320145d },
                new object[] { "CUW", "Curacao", 2024, 3561178212d },
                new object[] { "BDI", "Burundi", 2025, 3364713864d },
                new object[] { "BLZ", "Belize", 2025, 3326500000d },
                new object[] { "CAF", "Central African Republic", 2025, 3066109226d },
                new object[] { "CPV", "Cabo Verde", 2025, 3056630435d },
                new object[] { "LCA", "St. Lucia", 2025, 2656444444d },
                new object[] { "GMB", "Gambia, The", 2025, 2593673988d },
                new object[] { "LSO", "Lesotho", 2025, 2573572920d },
                new object[] { "GNB", "Guinea-Bissau", 2025, 2527930273d },
                new object[] { "SYC", "Seychelles", 2025, 2387022853d },
                new object[] { "ATG", "Antigua and Barbuda", 2025, 2338196296d },
                new object[] { "TLS", "Timor-Leste", 2025, 1902180258d },
                new object[] { "SXM", "Sint Maarten (Dutch part)", 2025, 1887728480d },
                new object[] { "COM", "Comoros", 2025, 1814920856d },
                new object[] { "SLB", "Solomon Islands", 2025, 1749572443d },
                new object[] { "TCA", "Turks and Caicos Islands", 2024, 1745378000d },
                new object[] { "GRD", "Grenada", 2025, 1420173229d },
                new object[] { "VUT", "Vanuatu", 2025, 1353658841d },
                new object[] { "WSM", "Samoa", 2025, 1287936622d },
                new object[] { "VCT", "St. Vincent and the Grenadines", 2025, 1255222222d },
                new object[] { "KNA", "St. Kitts and Nevis", 2025, 1183514815d },
                new object[] { "STP", "Sao Tome and Principe", 2025, 981293587d },
                new object[] { "DMA", "Dominica", 2025, 723859259d },
                new object[] { "TON", "Tonga", 2025, 679218219d },
                new object[] { "FSM", "Micronesia, Fed. Sts.", 2025, 501797600d },
                new object[] { "KIR", "Kiribati", 2025, 349227254d },
                new object[] { "PLW", "Palau", 2025, 345000000d },
                new object[] { "MHL", "Marshall Islands", 2025, 308000000d },
                new object[] { "NRU", "Naoero", 2025, 176040044d },
                new object[] { "TUV", "Tuvalu", 2025, 57345435d }
            };
            return data.Select(d => new Row { Code = (string)d[0], Name = (string)d[1], Year = (int)d[2], Gdp = Convert.ToDouble(d[3]) });
        }
    }
}
