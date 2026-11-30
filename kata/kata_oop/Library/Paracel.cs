namespace kata_oop.Library;

public class Parcel
{
    public required string Id;
    private readonly double _weightKg;
    public required string Destination;

    public Parcel(string id, double weightKg, string destination)
    {
        Id = id;
        _weightKg = weightKg;
        Destination = destination;
    }

    public string Describe()
    {
        return $"Package: {Id}, Weight: {_weightKg}, Destination: {Destination}";
    }

    public bool IsHeavy()
    {
        return _weightKg >= 21;
    }

    public bool IsHeavierThan(Parcel other)
    {
        throw new NotImplementedException();
    }

    public void Reroute(string newDestination)
    {
        throw new NotImplementedException();
    }
}