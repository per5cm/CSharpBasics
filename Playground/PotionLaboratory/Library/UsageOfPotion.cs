namespace PotionLaboratory.Library;

public static class UsageOfPotion
{
    public static void Run()
    {
        HealthPotion potion1 = new(name: "Big Health Potion", potency: "Very Strong", maximumCapacity: 100,
            remainingVolume: 90);
        HealthPotion potion2 = new(name: "Small Health Potion", potency: "Very Weak", maximumCapacity: 100,
            remainingVolume: 20);
        
        Console.WriteLine(potion1.Inspect());
        Console.WriteLine(potion2.Inspect());

        
        // potion1.Refill(amount:10);
        // potion1.Refill(amount:10);
        // potion1.Refill(amount:10);
        // Console.WriteLine(potion1.Inspect());

        potion2.Drink(amount:-10);
        potion2.Drink(amount:-10);
        potion2.Drink(amount:-10);
        Console.WriteLine(potion2.Inspect());
    }
}