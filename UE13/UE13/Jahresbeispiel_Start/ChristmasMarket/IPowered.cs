namespace ChristmasMarket;

// Given. Step 2: only stalls that need electricity have this.
public interface IPowered
{
    int Watts { get; }
}
