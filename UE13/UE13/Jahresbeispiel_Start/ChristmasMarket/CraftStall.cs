namespace ChristmasMarket;

// Step 1: every craft stall sets its own price per item. Without a price it is 12 €.
// Needs no power.
public class CraftStall : AStall
{
    public int ItemPrice { get; }

    public CraftStall(string number, string owner, int itemPrice) : base(number, owner)
    {
        // Step 1: ArgumentException if itemPrice is 0 or less, otherwise store it in ItemPrice
    }

    // Step 1: this constructor must call the other one with the price 12. Use : this(...) instead of : base(...)
    public CraftStall(string number, string owner) : base(number, owner)
    {
    }

    public override int PriceFor(int count)
    {
        throw new NotImplementedException(); // Step 1
    }
}
