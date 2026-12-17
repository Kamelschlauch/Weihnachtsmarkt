namespace ChristmasMarket;

// Step 1: a cup of punch costs 4 €.
// Step 2: the punch pot needs 3000 watts.
public class PunchStall : AStall
{
    public PunchStall(string number, string owner) : base(number, owner)
    {
    }

    public override int PriceFor(int count)
    {
        throw new NotImplementedException(); // Step 1
    }
}
