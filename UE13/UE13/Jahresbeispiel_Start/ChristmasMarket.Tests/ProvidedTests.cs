using ChristmasMarket;

namespace ChristmasMarket.Tests;

// Given tests. Do not change them. Your own tests go into MyTests.cs.
public class ProvidedTests
{
    // Punch 10 cups = 40 €, waffles 8 in one order = 18 €, crafts 2 at 15 € = 30 €. Together 88 €.
    private static Market SampleMarket()
    {
        var punch = new PunchStall("P-07", "Hofer");
        var waffles = new WaffleStall("W-12", "Gruber");
        var crafts = new CraftStall("K-03", "Leitner", 15);
        punch.Sell(10);
        waffles.Sell(8);
        crafts.Sell(2);
        var market = new Market();
        market.Add(punch);
        market.Add(waffles);
        market.Add(crafts);
        return market;
    }

    private static Market MarketWith(int punchStalls, int waffleStalls, int craftStalls)
    {
        var market = new Market();
        for (int i = 1; i <= punchStalls; i++)
        {
            market.Add(new PunchStall("P-0" + i, "Owner"));
        }
        for (int i = 1; i <= waffleStalls; i++)
        {
            market.Add(new WaffleStall("W-0" + i, "Owner"));
        }
        for (int i = 1; i <= craftStalls; i++)
        {
            market.Add(new CraftStall("K-0" + i, "Owner"));
        }
        return market;
    }

    private static CraftStall SoldFor(string number, int revenue)
    {
        var stall = new CraftStall(number, "Owner", revenue);
        stall.Sell(1);
        return stall;
    }

    private static string Numbers(AStall[] stalls) => string.Join(" ", stalls.Select(s => s.Number));

    // ---------- Step 1: three kinds of stalls ----------

    [Test]
    public void Step1_PunchStall_ThreeCups_12Euros()
    {
        var punch = new PunchStall("P-07", "Hofer");

        Assert.That(punch.PriceFor(3), Is.EqualTo(12));
    }

    [Test]
    public void Step1_WaffleStall_FourWaffles_9Euros()
    {
        var waffles = new WaffleStall("W-12", "Gruber");

        Assert.That(waffles.PriceFor(4), Is.EqualTo(9));
    }

    [Test]
    public void Step1_WaffleStall_FreeWaffleOnlyInOneOrder()
    {
        var twoOrders = new WaffleStall("W-12", "Gruber");
        twoOrders.Sell(3);
        twoOrders.Sell(3);
        var oneOrder = new WaffleStall("W-13", "Gruber");
        oneOrder.Sell(6);

        Assert.That(twoOrders.Revenue, Is.EqualTo(18));
        Assert.That(oneOrder.Revenue, Is.EqualTo(15));
    }

    [Test]
    public void Step1_CraftStall_OwnPrice()
    {
        var crafts = new CraftStall("K-03", "Leitner", 15);

        Assert.That(crafts.PriceFor(2), Is.EqualTo(30));
    }

    [Test]
    public void Step1_CraftStall_WithoutPrice_12Euros()
    {
        var crafts = new CraftStall("K-04", "Aigner");

        Assert.That(crafts.ItemPrice, Is.EqualTo(12));
        Assert.That(crafts.PriceFor(1), Is.EqualTo(12));
    }

    [Test]
    public void Step1_Sell_AddsUp()
    {
        var punch = new PunchStall("P-07", "Hofer");
        punch.Sell(2);
        punch.Sell(3);

        Assert.That(punch.Sold, Is.EqualTo(5));
        Assert.That(punch.Revenue, Is.EqualTo(20));
    }

    [Test]
    public void Step1_Market_TotalRevenue_88()
    {
        Assert.That(SampleMarket().TotalRevenue(), Is.EqualTo(88));
    }

    // ---------- Step 2: interface IPowered ----------

    [Test]
    public void Step2_PunchStall_Needs3000Watts()
    {
        AStall punch = new PunchStall("P-07", "Hofer");

        Assert.That(punch, Is.InstanceOf<IPowered>());
        Assert.That(((IPowered)punch).Watts, Is.EqualTo(3000));
    }

    [Test]
    public void Step2_WaffleStall_Needs2000Watts()
    {
        AStall waffles = new WaffleStall("W-12", "Gruber");

        Assert.That(waffles, Is.InstanceOf<IPowered>());
        Assert.That(((IPowered)waffles).Watts, Is.EqualTo(2000));
    }

    [Test]
    public void Step2_CraftStall_NeedsNoPower()
    {
        AStall crafts = new CraftStall("K-03", "Leitner");

        Assert.That(crafts, Is.Not.InstanceOf<IPowered>());
    }

    [Test]
    public void Step2_TotalWatts_SampleMarket_5000()
    {
        Assert.That(SampleMarket().TotalWatts(), Is.EqualTo(5000));
    }

    [TestCase(2, 2, 0, true)]    // exactly 10000 watts
    [TestCase(0, 5, 3, true)]    // 10000 watts, craft stalls need nothing
    [TestCase(3, 1, 0, false)]   // 11000 watts
    [TestCase(0, 0, 9, true)]
    public void Step2_PowerOk(int punchStalls, int waffleStalls, int craftStalls, bool expected)
    {
        Market market = MarketWith(punchStalls, waffleStalls, craftStalls);

        Assert.That(market.PowerOk(), Is.EqualTo(expected));
    }

    // ---------- Step 3: stall number with Regex ----------

    [TestCase("P-07")]
    [TestCase("W-12")]
    [TestCase("K-40")]
    public void Step3_IsValid_Fits(string number)
    {
        Assert.That(StallNumber.IsValid(number), Is.True);
    }

    [TestCase("P7")]
    [TestCase("p-07")]
    [TestCase("X-07")]
    [TestCase("P-007")]
    [TestCase("PW-07")]
    [TestCase("P-07 ")]
    [TestCase("")]
    public void Step3_IsValid_DoesNotFit(string number)
    {
        Assert.That(StallNumber.IsValid(number), Is.False);
    }

    [Test]
    public void Step3_NewStall_WrongNumber_Throws()
    {
        Assert.Throws<ArgumentException>(() => new PunchStall("P7", "Hofer"));
    }

    // ---------- Step 4: generic class Crate<T> ----------

    [Test]
    public void Step4_NewCrate_IsEmpty()
    {
        var crate = new Crate<string>(3);

        Assert.That(crate.Count, Is.EqualTo(0));
        Assert.That(crate.IsFull, Is.False);
    }

    [Test]
    public void Step4_Take_GivesTheLastOne()
    {
        var crate = new Crate<string>(3);
        crate.Put("heart: for mum");
        crate.Put("heart: best friend");

        Assert.That(crate.Take(), Is.EqualTo("heart: best friend"));
        Assert.That(crate.Count, Is.EqualTo(1));
    }

    [Test]
    public void Step4_TwoOfTwo_IsFull()
    {
        var crate = new Crate<string>(2);
        crate.Put("star");
        crate.Put("ball");

        Assert.That(crate.IsFull, Is.True);
    }

    [Test]
    public void Step4_PutIntoFullCrate_Throws()
    {
        var crate = new Crate<string>(1);
        crate.Put("star");

        Assert.Throws<InvalidOperationException>(() => crate.Put("ball"));
    }

    [Test]
    public void Step4_CrateOfInt_TakePlusOne()
    {
        var crate = new Crate<int>(5);
        crate.Put(41);

        Assert.That(crate.Take() + 1, Is.EqualTo(42));
    }

    [Test]
    public void Step4_CapacityZero_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Crate<int>(0));
    }

    // ---------- Step 5: recursion ----------

    [TestCase(1, "*")]
    [TestCase(3, "*-*-*")]
    public void Step5_Garland(int stars, string expected)
    {
        Assert.That(Decoration.Garland(stars), Is.EqualTo(expected));
    }

    [Test]
    public void Step5_Garland_NoStars_Throws()
    {
        Assert.Throws<ArgumentException>(() => Decoration.Garland(0));
    }

    [Test]
    public void Step5_RevenueFrom0_IsTheTotal()
    {
        Assert.That(SampleMarket().RevenueFrom(0), Is.EqualTo(88));
    }

    [Test]
    public void Step5_RevenueFromLastStall()
    {
        Assert.That(SampleMarket().RevenueFrom(2), Is.EqualTo(30));
    }

    [Test]
    public void Step5_RevenueFrom_BehindTheLastStall_0()
    {
        Assert.That(SampleMarket().RevenueFrom(3), Is.EqualTo(0));
    }

    // ---------- Step 6: Merge-Sort by revenue, highest first ----------

    [Test]
    public void Step6_Merge_TwoRankings()
    {
        AStall[] left = [SoldFor("K-01", 40), SoldFor("K-02", 30)];
        AStall[] right = [SoldFor("K-03", 35), SoldFor("K-04", 10)];

        Assert.That(Numbers(Ranking.Merge(left, right)), Is.EqualTo("K-01 K-03 K-02 K-04"));
    }

    [Test]
    public void Step6_Merge_LeftEmpty()
    {
        AStall[] right = [SoldFor("K-03", 35), SoldFor("K-04", 10)];

        Assert.That(Numbers(Ranking.Merge([], right)), Is.EqualTo("K-03 K-04"));
    }

    [Test]
    public void Step6_Merge_SameRevenue_LeftStaysFirst()
    {
        AStall[] left = [SoldFor("K-01", 30)];
        AStall[] right = [SoldFor("K-02", 30)];

        Assert.That(Numbers(Ranking.Merge(left, right)), Is.EqualTo("K-01 K-02"));
    }

    [Test]
    public void Step6_MergeSort_SampleMarket()
    {
        Assert.That(Numbers(SampleMarket().RankingByRevenue()), Is.EqualTo("P-07 K-03 W-12"));
    }

    [Test]
    public void Step6_MergeSort_SameRevenue_KeepsOrder()
    {
        // K-01 came first, then K-02 ... Same revenue: the one that came first stays first.
        AStall[] stalls =
        [
            SoldFor("K-01", 20), SoldFor("K-02", 50), SoldFor("K-03", 20), SoldFor("K-04", 35),
            SoldFor("K-05", 50), SoldFor("K-06", 20), SoldFor("K-07", 35)
        ];

        Assert.That(Numbers(Ranking.MergeSort(stalls)), Is.EqualTo("K-02 K-05 K-04 K-07 K-01 K-03 K-06"));
    }

    [Test]
    public void Step6_MergeSort_Empty()
    {
        Assert.That(Ranking.MergeSort([]), Is.Empty);
    }

    // ---------- Step 7: Binary Search by stall number ----------

    private static AStall[] Directory()
    {
        var market = new Market();
        string[] numbers = ["W-12", "P-01", "K-11", "W-30", "P-07", "K-03", "W-02"];
        foreach (string number in numbers)
        {
            market.Add(new CraftStall(number, "Owner " + number));
        }
        return market.ByNumber(); // K-03 K-11 P-01 P-07 W-02 W-12 W-30
    }

    [TestCase("K-03", 0)]
    [TestCase("P-07", 3)]
    [TestCase("W-02", 4)]
    [TestCase("W-30", 6)]
    public void Step7_IndexOfNumber_Found(string number, int expected)
    {
        AStall[] sorted = Directory();

        Assert.That(Search.IndexOfNumber(sorted, number, 0, sorted.Length - 1), Is.EqualTo(expected));
    }

    [TestCase("K-01")]
    [TestCase("P-05")]
    [TestCase("W-99")]
    public void Step7_IndexOfNumber_Missing(string number)
    {
        AStall[] sorted = Directory();

        Assert.That(Search.IndexOfNumber(sorted, number, 0, sorted.Length - 1), Is.EqualTo(-1));
    }

    [Test]
    public void Step7_Find_GivesTheStall()
    {
        AStall? found = SampleMarket().Find("W-12");

        Assert.That(found, Is.Not.Null);
        Assert.That(found!.Owner, Is.EqualTo("Gruber"));
    }

    [Test]
    public void Step7_Find_Missing_IsNull()
    {
        Assert.That(SampleMarket().Find("W-13"), Is.Null);
    }

    // ---------- Step 8: find the bug with a breakpoint ----------

    [Test]
    public void Step8_BestStall_InTheMiddle()
    {
        var market = new Market();
        market.Add(SoldFor("K-01", 20));
        market.Add(SoldFor("K-02", 50));
        market.Add(SoldFor("K-03", 30));

        Assert.That(market.BestStall().Number, Is.EqualTo("K-02"));
    }

    [Test]
    public void Step8_BestStall_AtTheEnd()
    {
        var market = new Market();
        market.Add(SoldFor("K-01", 20));
        market.Add(SoldFor("K-02", 30));
        market.Add(SoldFor("K-03", 50));

        Assert.That(market.BestStall().Number, Is.EqualTo("K-03"));
    }
}
