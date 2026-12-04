namespace kata_oop.Library;

public static class Lesson
{
    public static void Run()
    {
        Parcel parcel1 = new Parcel(id:"P-1", weightKg:3, destination:"Köln");
        Parcel parcel2 = new Parcel(id:"P-2", weightKg:5, destination:"Duisburg");
        
        Console.WriteLine(parcel1.Describe());
        Console.WriteLine(parcel2.Describe());


        var results = parcel1.IsHeavierThan(other: parcel2)
            ? "Parcel 1 is heavier than Parcel 2"
            : "Parcel 1 is lighter than Parcel 2";
        
        Console.WriteLine(results);
    }
}