using ChristmasMarket;

// Try your classes here: dotnet run --project ChristmasMarket
// Remove the // in front of the lines of a step once its tests are green.

var punch = new PunchStall("P-01", "Hofer");
var waffles = new WaffleStall("W-02", "Gruber");
var crafts = new CraftStall("K-03", "Leitner", 15);

var market = new Market();
market.Add(punch);
market.Add(waffles);
market.Add(crafts);
Console.WriteLine("Stalls: " + market.Count);

// Step 1
// punch.Sell(10);
// waffles.Sell(4);
// crafts.Sell(2);
// Console.WriteLine("Revenue: " + market.TotalRevenue() + " euros");

// Step 2
// Console.WriteLine("Watts: " + market.TotalWatts() + ", ok: " + market.PowerOk());

// Step 5
// Console.WriteLine(Decoration.Garland(5));

// Step 6
// foreach (AStall stall in market.RankingByRevenue())
// {
//     Console.WriteLine(stall);
// }

// Step 7
// Console.WriteLine(market.Find("W-02"));
