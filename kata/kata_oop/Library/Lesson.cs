namespace kata_oop.Library;

public static class Lesson
{
    public static void Run()
    {
        Parcel parcel1 = new Parcel(id:"P-1", weightKg:21, destination:"Köln");
        Parcel parcel2 = new Parcel(id:"P-2", weightKg:20, destination:"Duisburg");
        
        Console.WriteLine(parcel1.Describe());
        Console.WriteLine(parcel2.Describe());
        
        Console.WriteLine(parcel1.IsHeavy());
        Console.WriteLine(parcel2.IsHeavy());
        
        // Ternary Version:
        var result = parcel1.IsHeavierThan(other: parcel2)
            ? "Parcel 1 is heavier than Parcel 2"
            : parcel2.IsHeavierThan(other: parcel1)
                ? "Parcel 1 is lighter than Parcel 2"
                : "Both Parcels have same Weight.";
        
        Console.WriteLine(result);
        
        // Basic version:
        // if(parcel1.IsHeavierThan(other: parcel2)) Console.WriteLine("Parcel 1 is heavier than Parcel 2");
        // else if(parcel2.IsHeavierThan(other: parcel1)) Console.WriteLine("Parcel 1 is lighter than Parcel 2");
        // else Console.WriteLine("Both Parcels have same Weight.");
        
        parcel2.Reroute(newDestination:"Bonn");
        Console.WriteLine(parcel2.Describe());
    }
}