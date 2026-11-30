namespace kata_oop.Library;

public class Parcel
{
    private readonly string _id;
    private readonly double _weightKg;
    private string _destination;

    public Parcel(string id, double weightKg, string destination)
    {
        _id = id;
        _weightKg = weightKg;
        _destination = destination;
    }

    public string Describe()
    {
        return $"Package: {_id}, Weight: {_weightKg}, Destination: {_destination}";
    }

    public bool IsHeavy()
    {
        return _weightKg >= 21;
    }

    public bool IsHeavierThan(Parcel other)
    {
        return this._weightKg > other._weightKg;
    }

    public void Reroute(string newDestination)
    {
        Console.WriteLine(_destination = newDestination);
    }
}