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
        if (amount < 0)
        {
            Console.WriteLine("Cant be negative number.");
            return;
        }
        
        RemainingVolume -= amount;
        if (RemainingVolume > 0 || RemainingVolume == 0)
        {
            Console.WriteLine($"Drink success! Potion amount left: {RemainingVolume}");
        }
        else
        {
            RemainingVolume += amount;
            Console.WriteLine($"Maximum amount reached!");
        }
    }

    internal void Refill(int amount)
    {
        RemainingVolume += amount;
        
        if (MaximumCapacity == RemainingVolume || MaximumCapacity is < 0 or > 101)
        {
            Console.WriteLine($"Potion was successfully refilled! amount: {RemainingVolume}");
        }
        else
        {
            RemainingVolume -= amount;
            Console.WriteLine("Potion refill limit is 100 and cant be negative!");
        }
    }

    internal string Inspect()
    {
        return $"Potion name: {Name}, Potency of the Potion: {Potency}, Capacity: {MaximumCapacity}, Remainder: {RemainingVolume}";
    }
}