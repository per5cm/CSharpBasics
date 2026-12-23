namespace PotionLaboratory.Library;

public class HealthPotion
{
    private string Name { get; set; }
    private string Potency { get; set; }
    private int MaximumCapacity { get; set; }
    private int RemainingVolume { get; set; }

    internal HealthPotion(string name,string potency, int maximumCapacity, int remainingVolume)
    {
        Name = name;
        Potency = potency;
        MaximumCapacity = maximumCapacity;
        RemainingVolume = remainingVolume;
    }

    internal void Drink(int amount)
    {
        if (MaximumCapacity is < 0 or > 101)
        {
            Console.WriteLine($"Maximum amount reached!"); 
        }

        RemainingVolume -= amount;
        Console.WriteLine($"Drink success! Potion volume left: {RemainingVolume}");
    }

    internal void Refill(int amount)
    {
        if (MaximumCapacity is < 0 or > 101)
        {
            Console.WriteLine("Potion refill limit is 100 and cant be negative!");
        }

        RemainingVolume += amount;
        Console.WriteLine($"Potion was successfully refilled! amount: {RemainingVolume}");
    }

    internal string Inspect()
    {
        return $"Potion name: {Name}, Potency of the Potion: {Potency}, Capacity: {MaximumCapacity}, Remainder: {RemainingVolume}";
    }
}