namespace ChristmasMarket;

// Step 1: a waffle costs 3 €, every 4th waffle in one order is free.
// Step 2: the waffle iron needs 2000 watts.
public class WaffleStall : AStall
{
    public WaffleStall(string number, string owner) : base(number, owner)
    {
    }

    public override int PriceFor(int count)
    {
        throw new NotImplementedException(); // Step 1
    }
}
