namespace ChristmasMarket;

public class Market
{
    public const int PowerLimit = 10000;   // watts for the whole market

    private readonly List<AStall> stalls = new List<AStall>();

    public int Count => stalls.Count;

    public void Add(AStall stall)
    {
        stalls.Add(stall);
    }

    // Step 1: the revenue of all stalls together.
    public int TotalRevenue()
    {
        throw new NotImplementedException(); // Step 1
    }

    // Step 2: the watts of all stalls that need power.
    public int TotalWatts()
    {
        throw new NotImplementedException(); // Step 2
    }

    // Step 2: true if the market stays within the power limit.
    public bool PowerOk()
    {
        throw new NotImplementedException(); // Step 2
    }

    // Step 5: the revenue of the stall at index and of all stalls after it. Recursive, no loop.
    public int RevenueFrom(int index)
    {
        throw new NotImplementedException(); // Step 5
    }

    // Given. Step 6: uses your MergeSort.
    public AStall[] RankingByRevenue()
    {
        return Ranking.MergeSort(stalls.ToArray());
    }

    // Given. Step 7: all stalls sorted by number.
    public AStall[] ByNumber()
    {
        return stalls.OrderBy(stall => stall.Number, StringComparer.Ordinal).ToArray();
    }

    // Step 7: the stall with this number, or null if there is none. Use Search.IndexOfNumber.
    public AStall? Find(string number)
    {
        throw new NotImplementedException(); // Step 7
    }

    // Given. The stall with the highest revenue.
    public AStall BestStall()
    {
        AStall best = stalls[0];
        for (int i = 1; i < stalls.Count - 1; i++)
        {
            if (stalls[i].Revenue > best.Revenue)
            {
                best = stalls[i];
            }
        }
        return best;
    }
}
