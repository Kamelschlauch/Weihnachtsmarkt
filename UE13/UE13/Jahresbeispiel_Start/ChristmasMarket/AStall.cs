namespace ChristmasMarket;

// Given. A stall at the Christmas market. Every kind of stall has its own prices.
public abstract class AStall
{
    public string Number { get; }   // e.g. "P-07"
    public string Owner { get; }
    public int Sold { get; private set; }      // items sold so far
    public int Revenue { get; private set; }   // euros taken so far

    protected AStall(string number, string owner)
    {
        // Step 3: throw an ArgumentException if the number is not valid (StallNumber.IsValid).
        if (string.IsNullOrWhiteSpace(owner))
        {
            throw new ArgumentException("Every stall needs an owner.");
        }
        Number = number;
        Owner = owner;
    }

    // What count items cost together at this stall, in euros.
    public abstract int PriceFor(int count);

    public void Sell(int count)
    {
        if (count <= 0)
        {
            throw new ArgumentException("You can only sell 1 or more.");
        }
        Sold += count;
        Revenue += PriceFor(count);
    }

    public override string ToString() => $"{Number} {Owner} {Revenue} €";
}
