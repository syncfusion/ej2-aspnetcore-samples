using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EJ2CoreSampleBrowser.Models
{
    public class BankingPortfolioData
    {
        public BankingPortfolioData()
        {

        }

        public BankingPortfolioData(string accountId, string fullName, string state, string portfolioType, double balanceUsd, double ytdReturnPct, string riskLevel)
        {
            this.AccountId = accountId;
            this.FullName = fullName;
            this.State = state;
            this.PortfolioType = portfolioType;
            this.BalanceUsd = balanceUsd;
            this.YtdReturnPct = ytdReturnPct;
            this.RiskLevel = riskLevel;
        }

        public string AccountId { get; set; }
        public string FullName { get; set; }
        public string State { get; set; }
        public string PortfolioType { get; set; }
        public double BalanceUsd { get; set; }
        public double YtdReturnPct { get; set; }
        public string RiskLevel { get; set; }

        public static List<BankingPortfolioData> GetAllRecords()
        {
            List<BankingPortfolioData> accounts = new List<BankingPortfolioData>();

            accounts.Add(new BankingPortfolioData("ACC-2026-000001", "Joshua Torres", "Pennsylvania", "ESG", 117666.76, -0.12, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000002", "George Roberts", "Missouri", "Growth", 135333.52, -0.09, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000003", "Linda Wright", "Indiana", "Dividend", 153000.28, -0.06, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000004", "Steven Hernández", "Florida", "Index", 170667.04, -0.03, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000005", "Edward Miller", "Tennessee", "Income", 188333.80, 0.00, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000006", "David Rodriguez", "Hawaii", "Aggressive", 206000.56, 0.03, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000007", "Isabella Harris", "Texas", "Balanced", 221419.69, 0.06, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000008", "Laura Schneider", "Arizona", "Conservative", 239086.45, 0.09, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000009", "Mary Lewis", "Georgia", "ESG", 256753.21, 0.12, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000010", "Amelia Lee", "West Virginia", "Growth", 274419.97, 0.15, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000011", "Barbara Carter", "Pennsylvania", "Dividend", 292086.73, -0.15, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000012", "Donald Mehta", "Missouri", "Index", 309753.49, -0.12, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000013", "Charles Stewart", "Indiana", "Income", 327420.25, -0.09, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000014", "Kenneth Thompson", "Florida", "Aggressive", 342839.38, -0.06, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000015", "Jeffrey Edwards", "Tennessee", "Balanced", 360506.14, -0.03, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000016", "James Hall", "Hawaii", "Conservative", 378172.90, 0.00, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000017", "Cynthia OConnor", "Texas", "ESG", 395839.66, 0.03, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000018", "Kathleen Reyes", "Arizona", "Growth", 413506.42, 0.06, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000019", "Patricia Taylor", "Georgia", "Dividend", 431173.18, 0.09, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000020", "Anthony Clark", "West Virginia", "Index", 448839.94, 0.12, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000021", "Susan Rodrigues", "Pennsylvania", "Income", 464259.07, 0.15, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000022", "Brian Perez", "Missouri", "Aggressive", 481925.83, -0.15, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000023", "Angela Jones", "Indiana", "Balanced", 499592.59, -0.12, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000024", "Olivia Turner", "Florida", "Conservative", 517259.35, -0.09, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000025", "Rahul Tanaka", "Tennessee", "ESG", 534926.11, -0.06, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000026", "Yuki Allen", "Hawaii", "Growth", 552592.87, -0.03, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000027", "Lukas Hernandez", "Texas", "Dividend", 570259.63, 0.00, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000028", "Camila Collins", "Arizona", "Index", 585678.76, 0.03, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000029", "Sofia Bennett", "Georgia", "Income", 603345.52, 0.06, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000030", "Liam Johnson", "West Virginia", "Aggressive", 621012.28, 0.09, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000031", "Joshua Torres", "Pennsylvania", "Balanced", 638679.04, 0.12, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000032", "George Roberts", "Missouri", "Conservative", 656345.80, 0.15, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000033", "Linda Wright", "Indiana", "ESG", 674012.56, -0.15, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000034", "Steven Hernández", "Florida", "Growth", 691679.32, -0.12, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000035", "Edward Miller", "Tennessee", "Dividend", 707098.45, -0.09, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000036", "David Rodriguez", "Hawaii", "Index", 724765.21, -0.06, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000037", "Isabella Harris", "Texas", "Income", 742431.97, -0.03, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000038", "Laura Schneider", "Arizona", "Aggressive", 760098.73, 0.00, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000039", "Mary Lewis", "Georgia", "Balanced", 777765.49, 0.03, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000040", "Amelia Lee", "West Virginia", "Conservative", 795432.25, 0.06, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000041", "Barbara Carter", "Pennsylvania", "ESG", 813099.01, 0.09, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000042", "Donald Mehta", "Missouri", "Growth", 828518.14, 0.12, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000043", "Charles Stewart", "Indiana", "Dividend", 846184.90, 0.15, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000044", "Kenneth Thompson", "Florida", "Index", 863851.66, -0.15, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000045", "Jeffrey Edwards", "Tennessee", "Income", 881518.42, -0.12, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000046", "James Hall", "Hawaii", "Aggressive", 899185.18, -0.09, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000047", "Cynthia OConnor", "Texas", "Balanced", 916851.94, -0.06, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000048", "Kathleen Reyes", "Arizona", "Conservative", 934518.70, -0.03, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000049", "Patricia Taylor", "Georgia", "ESG", 949937.83, 0.00, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000050", "Anthony Clark", "West Virginia", "Growth", 967604.59, 0.03, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000051", "Susan Rodrigues", "Pennsylvania", "Dividend", 985271.35, 0.06, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000052", "Brian Perez", "Missouri", "Index", 1002938.11, 0.09, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000053", "Angela Jones", "Indiana", "Income", 1020604.87, 0.12, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000054", "Olivia Turner", "Florida", "Aggressive", 1038271.63, 0.15, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000055", "Rahul Tanaka", "Tennessee", "Balanced", 1055938.39, -0.15, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000056", "Yuki Allen", "Hawaii", "Conservative", 1071357.52, -0.12, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000057", "Lukas Hernandez", "Texas", "ESG", 1089024.28, -0.09, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000058", "Camila Collins", "Arizona", "Growth", 1106691.04, -0.06, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000059", "Sofia Bennett", "Georgia", "Dividend", 1124357.80, -0.03, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000060", "Liam Johnson", "West Virginia", "Index", 1142024.56, 0.00, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000061", "Joshua Torres", "Pennsylvania", "Income", 1159691.32, 0.03, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000062", "George Roberts", "Missouri", "Aggressive", 1177358.08, 0.06, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000063", "Linda Wright", "Indiana", "Balanced", 1192777.21, 0.09, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000064", "Steven Hernández", "Florida", "Conservative", 1210443.97, 0.12, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000065", "Edward Miller", "Tennessee", "ESG", 1228110.73, 0.15, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000066", "David Rodriguez", "Hawaii", "Growth", 1245777.49, -0.15, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000067", "Isabella Harris", "Texas", "Dividend", 1263444.25, -0.12, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000068", "Laura Schneider", "Arizona", "Index", 1281111.01, -0.09, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000069", "Mary Lewis", "Georgia", "Income", 1298777.77, -0.06, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000070", "Amelia Lee", "West Virginia", "Aggressive", 1314196.90, -0.03, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000071", "Barbara Carter", "Pennsylvania", "Balanced", 1331863.66, 0.00, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000072", "Donald Mehta", "Missouri", "Conservative", 1349530.42, 0.03, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000073", "Charles Stewart", "Indiana", "ESG", 1367197.18, 0.06, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000074", "Kenneth Thompson", "Florida", "Growth", 1384863.94, 0.09, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000075", "Jeffrey Edwards", "Tennessee", "Dividend", 1402530.70, 0.12, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000076", "James Hall", "Hawaii", "Index", 1420197.46, 0.15, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000077", "Cynthia OConnor", "Texas", "Income", 1435616.59, -0.15, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000078", "Kathleen Reyes", "Arizona", "Aggressive", 1453283.35, -0.12, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000079", "Patricia Taylor", "Georgia", "Balanced", 1470950.11, -0.09, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000080", "Anthony Clark", "West Virginia", "Conservative", 1488616.87, -0.06, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000081", "Susan Rodrigues", "Pennsylvania", "ESG", 1506283.63, -0.03, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000082", "Brian Perez", "Missouri", "Growth", 1523950.39, 0.00, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000083", "Angela Jones", "Indiana", "Dividend", 1541617.15, 0.03, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000084", "Olivia Turner", "Florida", "Index", 1557036.28, 0.06, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000085", "Rahul Tanaka", "Tennessee", "Income", 1574703.04, 0.09, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000086", "Yuki Allen", "Hawaii", "Aggressive", 1592369.80, 0.12, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000087", "Lukas Hernandez", "Texas", "Balanced", 1610036.56, 0.15, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000088", "Camila Collins", "Arizona", "Conservative", 1627703.32, -0.15, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000089", "Sofia Bennett", "Georgia", "ESG", 1645370.08, -0.12, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000090", "Liam Johnson", "West Virginia", "Growth", 1663036.84, -0.09, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000091", "Joshua Torres", "Pennsylvania", "Dividend", 1678455.97, -0.06, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000092", "George Roberts", "Missouri", "Index", 1696122.73, -0.03, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000093", "Linda Wright", "Indiana", "Income", 1713789.49, 0.00, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000094", "Steven Hernández", "Florida", "Aggressive", 1731456.25, 0.03, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000095", "Edward Miller", "Tennessee", "Balanced", 1749123.01, 0.06, "Low"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000096", "David Rodriguez", "Hawaii", "Conservative", 1766789.77, 0.09, "High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000097", "Isabella Harris", "Texas", "ESG", 1784456.53, 0.12, "Very High"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000098", "Laura Schneider", "Arizona", "Growth", 1799875.66, 0.15, "Medium"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000099", "Mary Lewis", "Georgia", "Dividend", 1817542.42, -0.15, "Speculative"));
            accounts.Add(new BankingPortfolioData("ACC-2026-000100", "Amelia Lee", "West Virginia", "Index", 1835209.18, -0.12, "Low"));

            return accounts;
        }
    }
}