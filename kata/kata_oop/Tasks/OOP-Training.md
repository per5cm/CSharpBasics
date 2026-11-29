# OOP Fundamentals: C# Training (Parcel Logistics)

> Each module below is one `.cs` file. Copy the code block into your project under that file name.
> The setup files (`Check.cs`, `Program.cs`, `.csproj`) are in the appendix at the end.

Every module uses the same world: a parcel company with parcels, vehicles and a depot.
Each module builds on the one before it, and Module 08 puts all of them together.

## The big map

```
                        ┌─────────────────────────────┐
                        │   08  CAPSTONE: Depot       │  you design it, checks are given
                        └──────────────┬──────────────┘
                                       │ uses everything below
        ┌──────────────────┬───────────┴──────┬──────────────────────┐
        │                  │                  │                      │
  05 POLYMORPHISM    06 ABSTRACTION     07 COMPOSITION         (all of them
  one call, each     abstract class +   "has-a": Van HAS       stand on ↓)
  object answers     interfaces =       an IEngine, swap
  its own way        contracts          it at runtime
        │                  │
        └────────┬─────────┘
          04 INHERITANCE        Van / Truck / CargoBike  IS-A  Vehicle
                 │
     ┌───────────┴───────────┐
 02 ENCAPSULATION      03 STATIC vs INSTANCE
 object guards its     shared by the class vs
 own rules             owned by each object
     └───────────┬───────────┘
          01 CLASSES & OBJECTS   blueprint vs thing, references
```

| #  | Module               | Main class(es)                          | The question it answers                         |
|----|----------------------|-----------------------------------------|-------------------------------------------------|
| 01 | Classes & objects    | `Parcel`                                | What is an object, and what does a variable hold? |
| 02 | Encapsulation        | `Parcel` + status flow                  | How does an object stop bad data getting in?     |
| 03 | Static vs instance   | `Parcel` with auto Ids                  | What belongs to the class and what to the object? |
| 04 | Inheritance          | `Vehicle` → `Van`, `Truck`, `CargoBike` | How do I share code between related types?       |
| 05 | Polymorphism         | `virtual` / `override`, `Fleet`         | How does one line act differently per object?    |
| 06 | Abstraction          | `IShippable`, `ITrackable`, `Shipment`  | Abstract class or interface, and when?           |
| 07 | Composition          | `Van` has-a `IEngine`                   | When is "has-a" better than "is-a"?              |
| 08 | Capstone             | `Depot`, `DispatchReport`               | Can I design it myself?                          |

## How to use it

1. Open `OopTraining.csproj` in Rider (.NET 8).
2. Run it to get the menu: pick a module, or `a` to run all of them.
   From the terminal, `dotnet run -- 4` runs Module 4 directly.
3. Go through the module file from top to bottom: read the map, then do the `// TODO`s in order.
4. Run it again after each TODO.

The project **compiles from the start**, and each check prints one of these:

| Output   | Meaning                                                      |
|----------|--------------------------------------------------------------|
| `[TODO]` | you reached a `throw new NotImplementedException()`, so it isn't written yet |
| `[FAIL]` | it runs but gives the wrong result (the message says why)    |
| `[PASS]` | done                                                         |

## Compile checks

Some lessons are about what the compiler **should refuse**. They look like this:

```csharp
// sample.Status = ParcelStatus.Delivered;     // ❌ why?
```

Uncomment **one line at a time**. A ❌ line has to give a compile error. If it compiles anyway, something
is leaking. Read the error message and then comment the line out again.

Some TODOs (`CargoBike` in 04, `Letter` in 06) tell you to uncomment a class that **doesn't compile yet**.
Reading that error is the exercise.

## Rules

- Don't change the checks in `Run()` or the given signatures. The checks are the spec.
- `PREDICT` checks: decide PASS or FAIL **before** you run them, then work out why.
- `(think)` TODOs have no check. Answer them in your own words, in a comment if you like.
- These exercises teach the mechanics. They are not production code.


## Contents

- [Module 01: Classes & Objects](#module-01)
- [Module 02: Encapsulation](#module-02)
- [Module 03: Static vs Instance](#module-03)
- [Module 04: Inheritance](#module-04)
- [Module 05: Polymorphism](#module-05)
- [Module 06: Abstraction & Interfaces](#module-06)
- [Module 07: Composition](#module-07)
- [Module 08: Capstone: The Depot](#module-08)
- [Appendix: setup files](#appendix-setup-files)


---

<a id="module-01"></a>
## Module 01: Classes & Objects

**File:** `M01_ClassesAndObjects.cs`

### The map

```text
 =====================================================================
  MODULE 01 — CLASSES & OBJECTS
 =====================================================================
  THE MAP

      class Parcel                 <- blueprint: written once, in code
      ┌────────────────────────┐
      │ Id, WeightKg,          │   data     = what it IS
      │ Destination            │
      ├────────────────────────┤
      │ Parcel(...)            │   ctor     = how it's BORN
      ├────────────────────────┤
      │ Describe(), IsHeavy(), │   methods  = what it DOES
      │ Reroute(), ...         │
      └────────────────────────┘
               │  new Parcel(...)
         ┌─────┴─────┐
      parcelA     parcelB          <- objects: live in memory, each has its OWN data

  A variable does not HOLD the object — it POINTS to it (reference).
  Two variables can point to the same object.

  Fields are public here ON PURPOSE. Module 02 shows why that's a problem.
 =====================================================================
```

### Code

```csharp
namespace OopTraining.Module01;

public class Parcel
{
    public string Id;
    public double WeightKg;
    public string Destination;

    public Parcel(string id, double weightKg, string destination)
    {
        // TODO 1: store the three parameters in the fields.
        //         Hint: what if the parameter had the same name as the field?
        //         What would `this.` point at?
        throw new NotImplementedException();
    }

    public string Describe()
    {
        // TODO 2: return e.g. "P-1: 3 kg -> Köln"
        throw new NotImplementedException();
    }

    public bool IsHeavy()
    {
        // TODO 3: heavy = more than 20 kg
        throw new NotImplementedException();
    }

    public bool IsHeavierThan(Parcel other)
    {
        // TODO 4: compare THIS parcel with ANOTHER parcel object.
        //         Inside this method: whose WeightKg is `WeightKg`, whose is `other.WeightKg`?
        throw new NotImplementedException();
    }

    public void Reroute(string newDestination)
    {
        // TODO 5: change the destination. (A method that changes the object's state.)
        throw new NotImplementedException();
    }
}

public static class Lesson
{
    public static void Run()
    {
        Check.That("ctor stores Id",          () => new Parcel("P-1", 3, "Köln").Id == "P-1");
        Check.That("ctor stores WeightKg",    () => new Parcel("P-1", 3, "Köln").WeightKg == 3);
        Check.That("ctor stores Destination", () => new Parcel("P-1", 3, "Köln").Destination == "Köln");

        Check.That("Describe() format",       () => new Parcel("P-1", 3, "Köln").Describe() == "P-1: 3 kg -> Köln");

        Check.That("21 kg is heavy",          () => new Parcel("P-1", 21, "Köln").IsHeavy());
        Check.That("20 kg is NOT heavy (boundary)", () => !new Parcel("P-1", 20, "Köln").IsHeavy());

        Check.That("IsHeavierThan", () =>
        {
            var big = new Parcel("P-1", 10, "Köln");
            var small = new Parcel("P-2", 2, "Bonn");
            return big.IsHeavierThan(small) && !small.IsHeavierThan(big);
        });

        Check.That("Reroute changes destination", () =>
        {
            var p = new Parcel("P-1", 3, "Köln");
            p.Reroute("Frechen");
            return p.Destination == "Frechen";
        });

        Check.That("two objects keep separate data", () =>
        {
            var a = new Parcel("P-1", 3, "Köln");
            var b = new Parcel("P-2", 3, "Köln");
            a.WeightKg = 99;
            return b.WeightKg == 3;
        });

        // TODO 6 (predict BEFORE you run): PASS or FAIL? Why?
        Check.That("PREDICT: b = a, then change b", () =>
        {
            var a = new Parcel("P-1", 3, "Köln");
            var b = a;
            b.WeightKg = 50;
            return a.WeightKg == 50;
        });

        // TODO 7 (think): nothing stops this line from compiling. Why is that bad
        //                 for a logistics company? → That's Module 02.
        //   new Parcel("P-1", -500, "").WeightKg = -9999;
    }
}
```


---

<a id="module-02"></a>
## Module 02: Encapsulation

**File:** `M02_Encapsulation.cs`

### The map

```text
 =====================================================================
  MODULE 02 — ENCAPSULATION
 =====================================================================
  THE MAP

      outside world                    │  inside Parcel
      ─────────────────────────────────┼─────────────────────────────
      can READ:  Id, WeightKg,         │  private set   -> only Parcel writes
                 Status, History       │  private _history list
      can ASK:   Ship(), Deliver(),    │  methods CHECK the rules first,
                 Repack()              │  then change the data
      can NOT:   p.Status = Delivered  │  (compiler blocks it)

  Idea: the object protects its own rules ("invariants").
  A parcel can never be -5 kg. It can never be Delivered before it was shipped.

  Status flow (only these moves are allowed):

      Registered ──Ship()──▶ InTransit ──Deliver()──▶ Delivered

  Guard clause = check at the TOP of a method, throw if wrong, then do the work.
 =====================================================================
```

### Code

```csharp
namespace OopTraining.Module02;

public enum ParcelStatus { Registered, InTransit, Delivered }

public class Parcel
{
    public const double MaxWeightKg = 31.5;

    public string Id { get; }
    public double WeightKg { get; private set; }
    public ParcelStatus Status { get; private set; } = ParcelStatus.Registered;

    private readonly List<string> _history = new();
    public IReadOnlyList<string> History => _history;

    public Parcel(string id, double weightKg)
    {
        // TODO 1: guard clauses first:
        //           - id null/empty/whitespace       -> ArgumentException
        //           - weight <= 0 or > MaxWeightKg   -> ArgumentOutOfRangeException
        //         then store the values and add "Registered" to the history.
        throw new NotImplementedException();
    }

    public void Ship()
    {
        // TODO 2: only allowed from Registered, else InvalidOperationException.
        //         Set the status, log "InTransit".
        throw new NotImplementedException();
    }

    public void Deliver()
    {
        // TODO 3: only allowed from InTransit, else InvalidOperationException.
        //         Set the status, log "Delivered".
        throw new NotImplementedException();
    }

    public void Repack(double newWeightKg)
    {
        // TODO 4: only while Registered (InvalidOperationException otherwise).
        //         Same weight rules as the ctor. Log "Repacked".
        throw new NotImplementedException();
    }

    // TODO 5 (optional): after TODO 4 the weight rule lives in TWO places.
    //         Pull it into ONE private method. What does it take, what does it do?
}

public static class Lesson
{
    public static void Run()
    {
        Check.That("valid parcel is Registered", () => new Parcel("P-1", 2).Status == ParcelStatus.Registered);
        Check.That("history starts with 'Registered'", () => new Parcel("P-1", 2).History[0] == "Registered");

        Check.Throws<ArgumentException>("empty id rejected",             () => new Parcel("  ", 2));
        Check.Throws<ArgumentOutOfRangeException>("0 kg rejected",        () => new Parcel("P-1", 0));
        Check.Throws<ArgumentOutOfRangeException>("31.6 kg rejected",     () => new Parcel("P-1", 31.6));
        Check.That("31.5 kg allowed (boundary)", () => new Parcel("P-1", 31.5).WeightKg == 31.5);

        Check.That("Ship -> Deliver works", () =>
        {
            var p = new Parcel("P-1", 2);
            p.Ship();
            p.Deliver();
            return p.Status == ParcelStatus.Delivered
                && p.History.Count == 3
                && p.History[2] == "Delivered";
        });

        Check.Throws<InvalidOperationException>("Deliver before Ship rejected", () => new Parcel("P-1", 2).Deliver());
        Check.Throws<InvalidOperationException>("Ship twice rejected", () =>
        {
            var p = new Parcel("P-1", 2);
            p.Ship();
            p.Ship();
        });

        Check.That("Repack while Registered", () =>
        {
            var p = new Parcel("P-1", 2);
            p.Repack(5);
            return p.WeightKg == 5 && p.History.Count == 2;
        });
        Check.Throws<InvalidOperationException>("Repack after Ship rejected", () =>
        {
            var p = new Parcel("P-1", 2);
            p.Ship();
            p.Repack(5);
        });
        Check.Throws<ArgumentOutOfRangeException>("Repack to 40 kg rejected", () => new Parcel("P-1", 2).Repack(40));
    }

    // Never called — it only exists so the compiler reads these lines.
    private static void CompileChecks()
    {
        // ---------------------------------------------------------------
        // COMPILE CHECKS — uncomment ONE line at a time.
        // Each ❌ line must give a compile error. If it compiles, something leaks.
        // ---------------------------------------------------------------
        var sample = new Parcel("P-1", 2);
        // sample.Status = ParcelStatus.Delivered;     // ❌ why?
        // sample.Id = "hacked";                       // ❌ why? (different reason than the line above)
        // sample._history.Add("fake entry");          // ❌
        // sample.History.Add("fake entry");           // ❌ — but History IS the list... so why?

        // TODO 6 (think): this one COMPILES — and would even WORK at runtime. Why?
        //                 What would you change in Parcel to stop it?
        // ((List<string>)sample.History).Add("sneaky");
        _ = sample;
    }
}
```


---

<a id="module-03"></a>
## Module 03: Static vs Instance

**File:** `M03_StaticVsInstance.cs`

### The map

```text
 =====================================================================
  MODULE 03 — STATIC vs INSTANCE
 =====================================================================
  THE MAP

      class Parcel
      ┌───────────────────────────────────────┐
      │ STATIC  (one copy, belongs to CLASS)  │   Parcel.TotalCreated
      │   _nextNumber, TotalCreated           │   Parcel.CreateLetter()
      │   CreateLetter(), TotalWeight(...)    │   (no object needed)
      ├───────────────────────────────────────┤
      │ INSTANCE (one copy PER OBJECT)        │   p.Id, p.WeightKg
      │   Id, WeightKg                        │   (needs an object)
      └───────────────────────────────────────┘
                 │new        │new        │new
              P-0001       P-0002       P-0003     <- each own Id/Weight,
                                                      all SHARE _nextNumber

  Rule of thumb: if a method doesn't touch any instance data,
  it CAN be static. If it needs "this parcel's" data, it can't.
 =====================================================================
```

### Code

```csharp
namespace OopTraining.Module03;

public class Parcel
{
    private static int _nextNumber = 1;
    public static int TotalCreated { get; private set; }

    public string Id { get; }
    public double WeightKg { get; }

    public Parcel(double weightKg)
    {
        // TODO 1: give every parcel an automatic Id: "P-0001", "P-0002", ...
        //         using the shared counter. Also count TotalCreated.
        //         Hint: $"{number:D4}" pads with zeros.
        throw new NotImplementedException();
    }

    public static Parcel CreateLetter()
    {
        // TODO 2: "factory method" — returns a new parcel with 0.5 kg.
        //         Question: does the letter still get a proper Id? Why?
        throw new NotImplementedException();
    }

    public static double TotalWeight(IEnumerable<Parcel> parcels)
    {
        // TODO 3: sum of all weights.
        //         Question: why can this be static? What does it NOT need?
        throw new NotImplementedException();
    }

    // Given — only so the checks can start from zero.
    public static void ResetCounter()
    {
        _nextNumber = 1;
        TotalCreated = 0;
    }
}

public static class Lesson
{
    public static void Run()
    {
        Parcel.ResetCounter();

        Check.That("first three Ids are P-0001..P-0003", () =>
        {
            Parcel.ResetCounter();
            var a = new Parcel(1);
            var b = new Parcel(2);
            var c = new Parcel(3);
            return a.Id == "P-0001" && b.Id == "P-0002" && c.Id == "P-0003";
        });

        Check.That("TotalCreated counts all objects", () =>
        {
            Parcel.ResetCounter();
            _ = new Parcel(1);
            _ = new Parcel(1);
            return Parcel.TotalCreated == 2;
        });

        Check.That("CreateLetter: 0.5 kg and a real Id", () =>
        {
            Parcel.ResetCounter();
            _ = new Parcel(1);
            var letter = Parcel.CreateLetter();
            return letter.WeightKg == 0.5 && letter.Id == "P-0002";
        });

        Check.That("TotalWeight", () =>
        {
            var list = new List<Parcel> { new(1), new(2.5), new(4) };
            return Parcel.TotalWeight(list) == 7.5;
        });

        // ---------------------------------------------------------------
        // COMPILE CHECKS — uncomment one at a time, read the error.
        // ---------------------------------------------------------------
        // var x = Parcel.WeightKg;                 // ❌ which parcel's weight would that be?
        // var y = new Parcel(1).TotalCreated;      // ❌ C# wants you to say Parcel.TotalCreated
        //
        // TODO 4: put `return WeightKg;` inside TotalWeight() for a moment. Error? Why?

        // TODO 5 (think): your Depot app has TWO depots, Köln and Bonn,
        //                 both creating parcels. What happens to the Ids?
        //                 Is a static counter still a good idea then?
    }
}
```


---

<a id="module-04"></a>
## Module 04: Inheritance

**File:** `M04_Inheritance.cs`

### The map

```text
 =====================================================================
  MODULE 04 — INHERITANCE
 =====================================================================
  THE MAP

                       Vehicle                 <- base class: shared stuff
              ┌──────────────────────────┐
              │ Plate, MaxLoadKg         │  public    -> everyone sees
              │ CurrentLoadKg            │  protected -> Vehicle + children see
              │ TryLoad(), Unload(),     │
              │ Describe()               │
              └────────────┬─────────────┘
                 ┌─────────┼──────────┐        "is-a":  a Van IS A Vehicle
                Van      Truck     CargoBike
              1200 kg   18000 kg    150 kg
                       +HasLiftgate

  Children get everything from Vehicle for free, and add their own extras.
  A child MUST call a base constructor:   : base(plate, maxLoad)

  Access cheat sheet:
     public     -> everyone
     protected  -> this class + child classes
     private    -> only this class (children too are locked out!)
 =====================================================================
```

### Code

```csharp
namespace OopTraining.Module04;

public class Vehicle
{
    public string Plate { get; }
    public double MaxLoadKg { get; }
    protected double CurrentLoadKg { get; private set; }   // children read, only Vehicle writes

    public Vehicle(string plate, double maxLoadKg)
    {
        // TODO 1: guards: empty plate -> ArgumentException,
        //                 maxLoadKg <= 0 -> ArgumentOutOfRangeException.
        //         Then store.
        throw new NotImplementedException();
    }

    public double FreeCapacityKg => MaxLoadKg - CurrentLoadKg;   // given

    public bool TryLoad(double kg)
    {
        // TODO 2: kg <= 0 -> ArgumentOutOfRangeException.
        //         Fits?  add it, return true.
        //         Doesn't fit? change NOTHING, return false.
        throw new NotImplementedException();
    }

    public void Unload() => CurrentLoadKg = 0;   // given

    public string Describe() => $"{GetType().Name} {Plate}: {CurrentLoadKg}/{MaxLoadKg} kg";   // given
}

// Given — use it as the example for the others.
public class Van : Vehicle
{
    public Van(string plate) : base(plate, 1200) { }
}

public class Truck : Vehicle
{
    public bool HasLiftgate { get; }

    // TODO 3: the 0 is wrong — a truck carries 18 000 kg. Fix it, and store hasLiftgate.
    public Truck(string plate, bool hasLiftgate) : base(plate, 0)
    {
    }

    public bool IsMoreThanHalfFull()
    {
        // TODO 4: uses the PROTECTED CurrentLoadKg. Why can Truck read it,
        //         but Lesson.Run() below can't?
        throw new NotImplementedException();
    }

    // TODO 5 (compile check): write  CurrentLoadKg = 5;  inside IsMoreThanHalfFull.
    //         Error? Which word in Vehicle causes it?
}

// TODO 6: uncomment CargoBike. It will NOT compile — read the error first.
//         What is the compiler asking for? Fix it: max load 150 kg, ctor takes only the plate.
//         Then uncomment the CargoBike checks in Run().
//
// public class CargoBike : Vehicle
// {
// }

public static class Lesson
{
    public static void Run()
    {
        Check.That("Van max load 1200",           () => new Van("K-VA 1").MaxLoadKg == 1200);
        Check.That("Truck max load 18000",        () => new Truck("K-TR 1", true).MaxLoadKg == 18000);
        Check.That("Truck stores HasLiftgate",    () => new Truck("K-TR 1", true).HasLiftgate);

        Check.Throws<ArgumentException>("empty plate rejected",          () => new Van(""));
        Check.Throws<ArgumentOutOfRangeException>("max load 0 rejected",  () => new Vehicle("X", 0));

        Check.That("TryLoad 500 fits", () =>
        {
            var v = new Van("K-VA 1");
            return v.TryLoad(500) && v.FreeCapacityKg == 700;
        });
        Check.That("TryLoad 1300 doesn't fit, nothing changes", () =>
        {
            var v = new Van("K-VA 1");
            return !v.TryLoad(1300) && v.FreeCapacityKg == 1200;
        });
        Check.That("TryLoad exactly to the limit (boundary)", () =>
        {
            var v = new Van("K-VA 1");
            return v.TryLoad(1000) && v.TryLoad(200) && v.FreeCapacityKg == 0;
        });
        Check.Throws<ArgumentOutOfRangeException>("TryLoad -5 rejected", () => new Van("K-VA 1").TryLoad(-5));

        Check.That("Truck half full", () =>
        {
            var t = new Truck("K-TR 1", false);
            t.TryLoad(9001);
            return t.IsMoreThanHalfFull();
        });

        Check.That("a Truck IS a Vehicle", () =>
        {
            Vehicle v = new Truck("K-TR 1", false);
            v.TryLoad(100);
            return v.Describe() == "Truck K-TR 1: 100/18000 kg";
        });

        // --- CargoBike (TODO 6) ---
        // Check.That("CargoBike max load 150", () => new CargoBike("BIKE-1").MaxLoadKg == 150);
        // Check.That("CargoBike can't take 151 kg", () => !new CargoBike("BIKE-1").TryLoad(151));

        // COMPILE CHECK:
        // var t2 = new Truck("K-TR 2", true);
        // var load = t2.CurrentLoadKg;      // ❌ why? (compare with TODO 4)
    }
}
```


---

<a id="module-05"></a>
## Module 05: Polymorphism

**File:** `M05_Polymorphism.cs`

### The map

```text
 =====================================================================
  MODULE 05 — POLYMORPHISM
 =====================================================================
  THE MAP

      Vehicle  ──  virtual CostPerKm => 0.30     "children MAY replace this"
         │         virtual CanCarry(kg) => true
         │         TripCost(km) = CostPerKm * km  (NOT virtual — still changes! why?)
         │
         ├── Van        override CostPerKm => 0.45
         │     └── ElectricVan   override: 40% cheaper than base Van
         ├── Truck      override CostPerKm => 1.10
         └── CargoBike  override CostPerKm => 0.05
                        override CanCarry: max 25 kg per item

      List<Vehicle> fleet = { van, truck, bike };
      foreach (var v in fleet) total += v.TripCost(100);
                                        ▲
                     ONE line of code, each object answers in its OWN way.
                     No if/switch on the type. That's polymorphism.

  The question C# asks at runtime:  "what object is REALLY behind this variable?"
     virtual + override  -> the real object decides
     new (hiding)        -> the VARIABLE TYPE decides  (trap, see bottom)
 =====================================================================
```

### Code

```csharp
namespace OopTraining.Module05;

public class Vehicle
{
    public string Plate { get; }

    public Vehicle(string plate) { Plate = plate; }

    public virtual decimal CostPerKm => 0.30m;
    public virtual bool CanCarry(double itemKg) => true;

    public decimal TripCost(double km) => CostPerKm * (decimal)km;

    public string Hello() => "I'm a vehicle";
}

public class Van : Vehicle
{
    public Van(string plate) : base(plate) { }

    // TODO 1: override CostPerKm -> 0.45m
}

public class Truck : Vehicle
{
    public Truck(string plate) : base(plate) { }

    // TODO 2: override CostPerKm -> 1.10m
}

public class CargoBike : Vehicle
{
    public CargoBike(string plate) : base(plate) { }

    // TODO 3: override CostPerKm -> 0.05m
    //         override CanCarry   -> only items up to 25 kg
}

public class ElectricVan : Van
{
    public ElectricVan(string plate) : base(plate) { }

    // TODO 4: 40% cheaper than a normal Van.
    //         Don't type 0.27 — if Van's price changes, ElectricVan should follow.
    //         Hint: how do you reach the PARENT's version of a member?
}

// Given — the trap.
public class Trap : Vehicle
{
    public Trap(string plate) : base(plate) { }
    public new string Hello() => "I'm a trap";
}

public static class Fleet
{
    public static decimal TotalCost(List<Vehicle> vehicles, double km)
    {
        // TODO 5: total trip cost of all vehicles. One loop, NO if/switch on the type.
        throw new NotImplementedException();
    }

    public static Vehicle? CheapestFor(List<Vehicle> vehicles, double itemKg, double km)
    {
        // TODO 6: the cheapest vehicle that CanCarry the item. null if none can.
        throw new NotImplementedException();
    }
}

public static class Lesson
{
    public static void Run()
    {
        Check.That("base Vehicle 100 km = 30",  () => new Vehicle("V").TripCost(100) == 30m);
        Check.That("Van 100 km = 45",           () => new Van("V").TripCost(100) == 45m);
        Check.That("Truck 100 km = 110",        () => new Truck("T").TripCost(100) == 110m);
        Check.That("CargoBike 100 km = 5",      () => new CargoBike("B").TripCost(100) == 5m);
        Check.That("ElectricVan 100 km = 27",   () => new ElectricVan("E").TripCost(100) == 27m);

        Check.That("Van behind a Vehicle variable still costs 45", () =>
        {
            Vehicle v = new Van("V");
            return v.TripCost(100) == 45m;
        });

        Check.That("bike carries 25 kg",        () => new CargoBike("B").CanCarry(25));
        Check.That("bike refuses 26 kg",        () => !new CargoBike("B").CanCarry(26));
        Check.That("van carries 26 kg",         () => new Van("V").CanCarry(26));

        var fleet = new List<Vehicle> { new Van("V"), new Truck("T"), new CargoBike("B") };
        Check.That("TotalCost van+truck+bike 100 km = 160", () => Fleet.TotalCost(fleet, 100) == 160m);

        var mixed = new List<Vehicle> { new Truck("T"), new Van("V"), new ElectricVan("E"), new CargoBike("B") };
        Check.That("cheapest for 10 kg = bike", () => Fleet.CheapestFor(mixed, 10, 50)?.Plate == "B");
        Check.That("cheapest for 30 kg = e-van", () => Fleet.CheapestFor(mixed, 30, 50)?.Plate == "E");
        Check.That("empty fleet -> null",        () => Fleet.CheapestFor(new List<Vehicle>(), 10, 50) == null);

        // ---------------------------------------------------------------
        // TODO 7 — PREDICT before running. Both checks are about Trap.
        // ---------------------------------------------------------------
        Check.That("PREDICT: Trap in a Trap variable says 'I'm a trap'", () =>
        {
            Trap t = new Trap("X");
            return t.Hello() == "I'm a trap";
        });
        Check.That("PREDICT: Trap in a Vehicle variable says ... 'I'm a vehicle'?!", () =>
        {
            Vehicle v = new Trap("X");
            return v.Hello() == "I'm a vehicle";
        });
        // Same object, two answers. Why? What would you change in Vehicle + Trap
        // so it says "I'm a trap" both times? (Try it — then the 2nd check should FAIL.)

        // TODO 8 (think): TripCost() is NOT virtual, but gives a different result per vehicle.
        //                 How? Which part of it is virtual?

        // TODO 9 (compile check): add `sealed` to CargoBike, then try
        //                 `class TurboBike : CargoBike { ... }`. What does sealed stop?
    }
}
```


---

<a id="module-06"></a>
## Module 06: Abstraction & Interfaces

**File:** `M06_AbstractionAndInterfaces.cs`

### The map

```text
 =====================================================================
  MODULE 06 — ABSTRACTION: ABSTRACT CLASSES & INTERFACES
 =====================================================================
  THE MAP

      «interface» IShippable           «interface» ITrackable
      Label, WeightKg, IsFragile       TrackingCode, LastLocation, Scan()
            ▲          ▲                      ▲
            │          └─────────────┐        │
      «abstract» Shipment            │        │
      Label (shared code)            │        │
      abstract WeightKg   <- "every child MUST answer this"
      virtual IsFragile = false      │        │
            ▲          ▲             │        │
            │          │             │        │
         Pallet      Parcel ─────────┼────────┘   Parcel signs BOTH contracts
        (holds         (trackable)   │
         items)                    Letter          Letter is NOT a Shipment,
                                  (TODO 9)         but it IS shippable

      Loader.TotalWeight(IEnumerable<IShippable> items)
         -> doesn't care WHAT the things are, only that they're shippable.

  abstract class = shared code + "children, you fill in the blanks".
                   You can't `new` it. A class has ONE parent.
  interface      = pure contract ("can do X"). No shared data.
                   A class can sign MANY.
 =====================================================================
```

### Code

```csharp
namespace OopTraining.Module06;

public interface IShippable
{
    string Label { get; }
    double WeightKg { get; }
    bool IsFragile { get; }
}

public interface ITrackable
{
    string TrackingCode { get; }
    string? LastLocation { get; }
    void Scan(string location);
}

// Given.
public abstract class Shipment : IShippable
{
    public string Label { get; }

    protected Shipment(string label)
    {
        if (string.IsNullOrWhiteSpace(label))
            throw new ArgumentException("Label is required.", nameof(label));
        Label = label;
    }

    public abstract double WeightKg { get; }
    public virtual bool IsFragile => false;
}

public class Parcel : Shipment, ITrackable
{
    private readonly double _weightKg;
    private readonly bool _fragile;
    private readonly List<string> _scans = new();

    public string TrackingCode { get; }

    public Parcel(string label, double weightKg, string trackingCode, bool fragile = false) : base(label)
    {
        // TODO 1: store weight, tracking code and fragile flag.
        throw new NotImplementedException();
    }

    // TODO 2: the abstract member from Shipment
    public override double WeightKg => throw new NotImplementedException();

    // TODO 3: fragile if the flag says so
    public override bool IsFragile => throw new NotImplementedException();

    // TODO 4: null if never scanned, else the most recent location
    public string? LastLocation => throw new NotImplementedException();

    // TODO 5: remember the location
    public void Scan(string location) => throw new NotImplementedException();
}

public class Pallet : Shipment
{
    public const double OwnWeightKg = 25;

    private readonly List<IShippable> _items = new();
    public IReadOnlyList<IShippable> Items => _items;

    public Pallet(string label) : base(label) { }

    public void Add(IShippable item)
    {
        // TODO 6: add the item (null -> ArgumentNullException)
        throw new NotImplementedException();
    }

    // TODO 7: pallet's own weight + all items
    public override double WeightKg => throw new NotImplementedException();

    // TODO 8: fragile if ANY item is fragile
    public override bool IsFragile => throw new NotImplementedException();
}

// TODO 9: uncomment Letter. It won't compile — read the error.
//         What does "does not implement interface member" mean?
//         A letter weighs 0.02 kg and is never fragile. Then uncomment its checks.
//
// public class Letter : IShippable
// {
//     public Letter(string label) { }
// }

public static class Loader
{
    public static double TotalWeight(IEnumerable<IShippable> items)
    {
        // TODO 10
        throw new NotImplementedException();
    }

    public static List<string> FragileLabels(IEnumerable<IShippable> items)
    {
        // TODO 11: labels of all fragile items, in list order
        throw new NotImplementedException();
    }

    public static void ScanAll(IEnumerable<IShippable> items, string location)
    {
        // TODO 12: scan only the items that are ALSO trackable. Others: skip, no crash.
        //          Hint: `if (item is ITrackable t)`
        throw new NotImplementedException();
    }
}

public static class Lesson
{
    public static void Run()
    {
        Check.That("Parcel weight", () => new Parcel("Books", 3, "TRK-1").WeightKg == 3);
        Check.That("Parcel fragile flag", () => new Parcel("Glass", 1, "TRK-2", fragile: true).IsFragile);
        Check.That("Parcel not fragile by default", () => !new Parcel("Books", 3, "TRK-1").IsFragile);

        Check.That("LastLocation null before any scan", () => new Parcel("Books", 3, "TRK-1").LastLocation == null);
        Check.That("LastLocation = latest scan", () =>
        {
            var p = new Parcel("Books", 3, "TRK-1");
            p.Scan("Köln Hub");
            p.Scan("Frechen");
            return p.LastLocation == "Frechen";
        });

        Check.That("empty pallet = 25 kg", () => new Pallet("PAL-1").WeightKg == 25);
        Check.That("pallet with 3 + 4 kg = 32 kg", () =>
        {
            var pal = new Pallet("PAL-1");
            pal.Add(new Parcel("A", 3, "T-A"));
            pal.Add(new Parcel("B", 4, "T-B"));
            return pal.WeightKg == 32;
        });
        Check.That("pallet fragile if one item is", () =>
        {
            var pal = new Pallet("PAL-1");
            pal.Add(new Parcel("A", 3, "T-A"));
            pal.Add(new Parcel("Glass", 1, "T-G", fragile: true));
            return pal.IsFragile;
        });
        Check.Throws<ArgumentNullException>("pallet rejects null", () => new Pallet("PAL-1").Add(null!));

        // TODO 13 — PREDICT: you never wrote code for "pallet inside a pallet". Does it work?
        Check.That("PREDICT: pallet in pallet = 25 + 25 + 5", () =>
        {
            var inner = new Pallet("INNER");
            inner.Add(new Parcel("A", 5, "T-A"));
            var outer = new Pallet("OUTER");
            outer.Add(inner);
            return outer.WeightKg == 55;
        });

        // Built fresh inside each check, so a TODO in Parcel can't crash the whole lesson.
        static List<IShippable> Mixed() => new()
        {
            new Parcel("Books", 3, "T-1"),
            new Parcel("Glass", 1, "T-2", fragile: true),
            new Pallet("PAL-1"),
        };
        Check.That("Loader.TotalWeight mixed list = 29", () => Loader.TotalWeight(Mixed()) == 29);
        Check.That("Loader.FragileLabels", () => Loader.FragileLabels(Mixed()).SequenceEqual(new[] { "Glass" }));
        Check.That("Loader.ScanAll scans parcels, skips pallet", () =>
        {
            var mixed = Mixed();
            Loader.ScanAll(mixed, "Bonn");
            return ((Parcel)mixed[0]).LastLocation == "Bonn"
                && ((Parcel)mixed[1]).LastLocation == "Bonn";
        });

        Check.That("a Parcel IS trackable",     () => (IShippable)new Parcel("A", 1, "T") is ITrackable);
        Check.That("a Pallet is NOT trackable", () => (IShippable)new Pallet("P") is not ITrackable);

        // --- Letter (TODO 9) ---
        // Check.That("Letter weighs 0.02", () => new Letter("Bill").WeightKg == 0.02);
        // Check.That("Letter counts in Loader", () =>
        //     Loader.TotalWeight(new List<IShippable> { new Letter("Bill"), new Pallet("P") }) == 25.02);

        // COMPILE CHECKS:
        // var s = new Shipment("x");               // ❌ why?
        // IShippable box = new Pallet("P");
        // var items = box.Items;                   // ❌ the object HAS Items... why can't you see them?
    }
}
```


---

<a id="module-07"></a>
## Module 07: Composition

**File:** `M07_Composition.cs`

### The map

```text
 =====================================================================
  MODULE 07 — COMPOSITION ("has-a" instead of "is-a")
 =====================================================================
  THE MAP

  With only inheritance, every combination becomes a new class:

      Vehicle
       ├─ DieselVan      ├─ DieselTruck      ├─ ...
       ├─ ElectricVan    ├─ ElectricTruck        add Hydrogen?
       └─ HydrogenVan?   └─ HydrogenTruck?       -> 2 more classes. Again. And again.

  With composition, the vehicle HAS an engine, and the engine is swappable:

      Van ──has-a──▶ «interface» IEngine
                       Name, CostPerKm, RangeKm
                         ▲         ▲          ▲
                    DieselEngine ElectricEngine HydrogenEngine (TODO 6)

      van.TripCost(km)  ->  asks its engine  ->  engine.CostPerKm * km
                            ("delegation": Van passes the question on)

  Test for choosing:
     "A Van IS A Vehicle"         -> inheritance makes sense
     "A Van IS A DieselEngine"    -> nonsense. It HAS one. -> composition
 =====================================================================
```

### Code

```csharp
namespace OopTraining.Module07;

public interface IEngine
{
    string Name { get; }
    decimal CostPerKm { get; }
    double RangeKm { get; }
}

// Given — the example.
public class DieselEngine : IEngine
{
    public string Name => "Diesel";
    public decimal CostPerKm => 0.40m;
    public double RangeKm => 900;
}

public class ElectricEngine : IEngine
{
    // TODO 1: "Electric", 0.15 per km, 250 km range
    public string Name => throw new NotImplementedException();
    public decimal CostPerKm => throw new NotImplementedException();
    public double RangeKm => throw new NotImplementedException();
}

public class Van
{
    private IEngine _engine;

    public string Plate { get; }

    public Van(string plate, IEngine engine)
    {
        // TODO 2: store both. engine null -> ArgumentNullException.
        throw new NotImplementedException();
    }

    // TODO 3: the van's engine name (ask the engine)
    public string EngineName => throw new NotImplementedException();

    public decimal TripCost(double km)
    {
        // TODO 4: delegate to the engine
        throw new NotImplementedException();
    }

    public bool CanReach(double km)
    {
        // TODO 5: within the engine's range? (exactly the range counts as reachable)
        throw new NotImplementedException();
    }

    public void SwapEngine(IEngine newEngine)
    {
        // TODO 6a: replace the engine at runtime (null -> ArgumentNullException)
        throw new NotImplementedException();
    }
}

// TODO 6b: write a HydrogenEngine with your own numbers — WITHOUT touching Van.
//          That's the whole point: Van never has to change.

// TODO 7 (optional): write a Truck class that ALSO uses IEngine.
//          How much of the engine code do you have to repeat?

public static class Lesson
{
    public static void Run()
    {
        Check.That("diesel van 100 km = 40", () => new Van("V-1", new DieselEngine()).TripCost(100) == 40m);
        Check.That("electric van 100 km = 15", () => new Van("V-2", new ElectricEngine()).TripCost(100) == 15m);
        Check.That("EngineName", () => new Van("V-2", new ElectricEngine()).EngineName == "Electric");

        Check.That("diesel reaches 300 km",     () => new Van("V-1", new DieselEngine()).CanReach(300));
        Check.That("electric can't reach 300",  () => !new Van("V-2", new ElectricEngine()).CanReach(300));
        Check.That("electric reaches exactly 250 (boundary)", () => new Van("V-2", new ElectricEngine()).CanReach(250));

        Check.That("swap engine changes behaviour", () =>
        {
            var van = new Van("V-1", new DieselEngine());
            decimal before = van.TripCost(100);
            van.SwapEngine(new ElectricEngine());
            return before == 40m && van.TripCost(100) == 15m && van.EngineName == "Electric";
        });

        Check.Throws<ArgumentNullException>("null engine in ctor rejected", () => new Van("V-1", null!));
        Check.Throws<ArgumentNullException>("null engine in swap rejected", () => new Van("V-1", new DieselEngine()).SwapEngine(null!));

        // --- HydrogenEngine (TODO 6b) — fill in YOUR numbers ---
        // Check.That("hydrogen van works", () => new Van("V-3", new HydrogenEngine()).EngineName == "Hydrogen");

        // TODO 8 (think): with inheritance, can a DieselVan object BECOME an ElectricVan
        //                 at runtime? With composition it took one method call. Why the difference?
    }
}
```


---

<a id="module-08"></a>
## Module 08: Capstone: The Depot

**File:** `M08_Capstone.cs`

### The map

```text
 =====================================================================
  MODULE 08 — CAPSTONE: THE DEPOT
 =====================================================================
  No skeleton this time. You build the classes yourself.
  Only the NAMES below are fixed, because the checks use them.
  Everything else (private fields, helper methods, extra classes) is your call.

  THE MAP

      Depot "Köln-Sülz"
      ┌─────────────────────────────────────────────┐
      │ queue: [P-1 10kg] [P-2 30kg] [P-3 5kg] ...  │  Register(parcel)
      │ fleet: Van V-1, CargoBike B-1               │  AddVehicle(vehicle)
      └──────────────────────┬──────────────────────┘
                             │ Dispatch()
                             ▼
      heaviest parcel first ─▶ cheapest vehicle that CanCarry it AND has space
                             ▼
      DispatchReport { AssignedCount, Unassigned }
      Unassigned parcels STAY in the queue for the next Dispatch().

  CONTRACT (the checks rely on exactly these):

    Parcel(string id, double weightKg)
        Id, WeightKg
        Same rules as Module 02: id required, 0 < weight <= 31.5

    abstract Vehicle(string plate, double maxLoadKg)
        Plate, MaxLoadKg
        abstract decimal CostPerKm
        virtual bool CanCarry(Parcel parcel)       -> true by default
        bool TryLoad(Parcel parcel)                -> respects CanCarry AND capacity
        IReadOnlyList<Parcel> Cargo

    Van(string plate)        -> 1200 kg, 0.45 per km
    CargoBike(string plate)  ->  150 kg, 0.05 per km, max 25 kg per parcel

    Depot(string name)
        void AddVehicle(Vehicle vehicle)
        void Register(Parcel parcel)               -> duplicate Id -> ArgumentException
        int QueuedCount
        DispatchReport Dispatch()

    DispatchReport
        int AssignedCount
        IReadOnlyList<Parcel> Unassigned

  Which module does which part use? Before you start, write it down
  next to each class (encapsulation? inheritance? polymorphism? ...).

  When your classes exist: uncomment the checks in Run(), one block at a time.

  BONUS (if you're hungry):
    - Parcel implements ITrackable from Module 06; Depot scans on dispatch
    - Vehicles get an IEngine (Module 07) instead of a fixed CostPerKm
    - Move the checks into an xUnit project ([Fact] / [Theory])
 =====================================================================
```

### Code

```csharp
namespace OopTraining.Module08;

// Your classes go here (or in their own files — your choice).

public static class Lesson
{
    public static void Run()
    {
        Console.WriteLine("  Build your classes, then uncomment the checks in M08_Capstone.cs.");

        // ---------- Block 1: Parcel ----------
        // Check.Throws<ArgumentException>("parcel needs an id", () => new Parcel("", 5));
        // Check.Throws<ArgumentOutOfRangeException>("parcel max 31.5 kg", () => new Parcel("P-1", 32));

        // ---------- Block 2: Vehicles ----------
        // Check.That("bike refuses 26 kg parcel", () => !new CargoBike("B-1").TryLoad(new Parcel("P-1", 26)));
        // Check.That("van takes 26 kg parcel", () =>
        // {
        //     var van = new Van("V-1");
        //     return van.TryLoad(new Parcel("P-1", 26)) && van.Cargo.Count == 1;
        // });
        // Check.That("polymorphism: a list of Vehicle", () =>
        // {
        //     var fleet = new List<Vehicle> { new Van("V-1"), new CargoBike("B-1") };
        //     return fleet.Sum(v => v.CostPerKm) == 0.50m;
        // });

        // ---------- Block 3: Depot ----------
        // Check.Throws<ArgumentException>("duplicate parcel id rejected", () =>
        // {
        //     var d = new Depot("Köln-Sülz");
        //     d.Register(new Parcel("P-1", 2));
        //     d.Register(new Parcel("P-1", 3));
        // });
        //
        // Check.That("small parcel -> bike, heavy parcel -> van", () =>
        // {
        //     var depot = new Depot("Köln-Sülz");
        //     var van = new Van("V-1");
        //     var bike = new CargoBike("B-1");
        //     depot.AddVehicle(van);
        //     depot.AddVehicle(bike);
        //     depot.Register(new Parcel("P-1", 10));
        //     depot.Register(new Parcel("P-2", 30));
        //     var report = depot.Dispatch();
        //     return report.AssignedCount == 2
        //         && bike.Cargo.Any(p => p.Id == "P-1")
        //         && van.Cargo.Any(p => p.Id == "P-2");
        // });
        //
        // Check.That("overflow stays in the queue", () =>
        // {
        //     var depot = new Depot("Köln-Sülz");
        //     depot.AddVehicle(new Van("V-1"));                     // 1200 kg
        //     for (int i = 1; i <= 41; i++)
        //         depot.Register(new Parcel($"P-{i}", 30));         // 41 x 30 = 1230 kg
        //     var report = depot.Dispatch();
        //     return report.AssignedCount == 40
        //         && report.Unassigned.Count == 1
        //         && depot.QueuedCount == 1;
        // });
        //
        // Check.That("no vehicles -> everything unassigned", () =>
        // {
        //     var depot = new Depot("Köln-Sülz");
        //     depot.Register(new Parcel("P-1", 5));
        //     var report = depot.Dispatch();
        //     return report.AssignedCount == 0 && report.Unassigned.Count == 1;
        // });
    }
}
```


---

<a id="appendix-setup-files"></a>
## Appendix: setup files


### `OopTraining.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <RootNamespace>OopTraining</RootNamespace>
  </PropertyGroup>

</Project>
```


### `Check.cs`

```csharp
namespace OopTraining;

// ------------------------------------------------------------
//  Check runner — you don't need to touch this file.
//
//  PASS = your code does what the check expects
//  FAIL = it runs, but the result is wrong (message tells you why)
//  TODO = you hit a `throw new NotImplementedException()` — not written yet
// ------------------------------------------------------------
public static class Check
{
    private static int _pass, _fail, _todo;

    public static void Reset() => _pass = _fail = _todo = 0;

    public static void That(string name, Func<bool> test)
    {
        try
        {
            if (test()) Pass(name);
            else Fail(name, "returned false");
        }
        catch (NotImplementedException) { Todo(name); }
        catch (Exception ex) { Fail(name, $"{ex.GetType().Name}: {ex.Message}"); }
    }

    public static void Throws<TException>(string name, Action action) where TException : Exception
    {
        try
        {
            action();
            Fail(name, $"expected {typeof(TException).Name}, but nothing was thrown");
        }
        catch (NotImplementedException) { Todo(name); }
        catch (TException) { Pass(name); }
        catch (Exception ex) { Fail(name, $"expected {typeof(TException).Name}, got {ex.GetType().Name}: {ex.Message}"); }
    }

    public static void Summary()
    {
        Console.WriteLine();
        Console.WriteLine($"  {_pass} PASS   {_fail} FAIL   {_todo} TODO");
    }

    private static void Pass(string name) { _pass++; Print("PASS", ConsoleColor.Green, name); }
    private static void Todo(string name) { _todo++; Print("TODO", ConsoleColor.Yellow, name); }
    private static void Fail(string name, string why) { _fail++; Print("FAIL", ConsoleColor.Red, $"{name}  ->  {why}"); }

    private static void Print(string tag, ConsoleColor color, string text)
    {
        Console.ForegroundColor = color;
        Console.Write($"  [{tag}] ");
        Console.ResetColor();
        Console.WriteLine(text);
    }
}

public record LessonEntry(string Name, Action Run);
```


### `Program.cs`

```csharp
using OopTraining;

var lessons = new List<LessonEntry>
{
    new("01  Classes & objects",       OopTraining.Module01.Lesson.Run),
    new("02  Encapsulation",           OopTraining.Module02.Lesson.Run),
    new("03  Static vs instance",      OopTraining.Module03.Lesson.Run),
    new("04  Inheritance",             OopTraining.Module04.Lesson.Run),
    new("05  Polymorphism",            OopTraining.Module05.Lesson.Run),
    new("06  Abstraction & interfaces",OopTraining.Module06.Lesson.Run),
    new("07  Composition",             OopTraining.Module07.Lesson.Run),
    new("08  Capstone: Depot",         OopTraining.Module08.Lesson.Run),
};

// Shortcut: `dotnet run -- 3` runs module 3 directly.
if (args.Length > 0 && int.TryParse(args[0], out int direct) && direct >= 1 && direct <= lessons.Count)
{
    RunOne(lessons[direct - 1]);
    return;
}

string? input;
do
{
    Console.WriteLine();
    Console.WriteLine("===== OOP Training — Parcel Logistics =====");
    for (int i = 0; i < lessons.Count; i++)
        Console.WriteLine($"  {i + 1}. {lessons[i].Name}");
    Console.WriteLine("  a. run all    q. quit");
    Console.Write("> ");

    input = Console.ReadLine()?.Trim().ToLower();

    if (input == "a")
        foreach (var lesson in lessons) RunOne(lesson);
    else if (int.TryParse(input, out int n) && n >= 1 && n <= lessons.Count)
        RunOne(lessons[n - 1]);

} while (input != null && input != "q");

static void RunOne(LessonEntry lesson)
{
    Console.WriteLine();
    Console.WriteLine($"--- {lesson.Name} ---");
    Check.Reset();
    lesson.Run();
    Check.Summary();
}
```
