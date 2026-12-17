namespace ChristmasMarket;

// Step 4: a crate holds at most Capacity things of type T. Take gives back the one put in last.
// Capacity 0 or less: ArgumentException. Put into a full crate, Take from an empty crate:
// InvalidOperationException.
public class Crate<T>
{
    // Step 4: where do the things go? One field is enough.

    public int Capacity { get; }

    public Crate(int capacity)
    {
        throw new NotImplementedException(); // Step 4
    }

    public int Count => throw new NotImplementedException(); // Step 4

    public bool IsFull => throw new NotImplementedException(); // Step 4

    public void Put(T item)
    {
        throw new NotImplementedException(); // Step 4
    }

    public T Take()
    {
        throw new NotImplementedException(); // Step 4
    }
}
