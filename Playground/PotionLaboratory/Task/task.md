Classes, objects and state
Difficulty: 🟢 Beginner
Estimated time: 20–30 minutes
📖 Mini-lesson
Imagine an alchemist who produces magical potions.

Every potion has certain characteristics and actions it can perform.
OOP concept	Example
Class	Potion
Object	A particular health potion
State	Name, potency, remaining volume
Behaviour	Drink, refill, inspect
A class defines the structure and behaviour of its instances. Each instance can maintain its own independent state.
🧠 Think before coding
1. Can two objects belong to the same class but have different values?
2. What happens to the second potion when you drink from the first?
3. Should the potion itself be responsible for preventing negative volume?
4. What distinguishes an object's state from its behaviour?
   ⚔️ Challenge — The Alchemist's Inventory
   Create a C# console application containing a Potion class.

Requirements

Each potion must possess:
- A name
- A magical effect
- A maximum capacity
- A remaining volume
  Each potion must support:
- Drinking a specified amount
- Refilling a specified amount
- Displaying its current information
  Business rules
- Volume must never become negative.
- Volume must never exceed capacity.
- Invalid amounts must be rejected.
- Each potion must maintain independent state.
  🧪 Test scenarios
  Create two potions, each initially containing 100 ml with a maximum capacity of 100 ml.
  Action	Potion A	Potion B
  Initial state	100	100
  Drink 30 from A	70	100
  Drink 50 from B	70	50
  Refill A by 20	90	50
  Drink −10 from A	90	50
  Drink 200 from B	90	50
  Reject transactions that would violate the volume limits.
  💡 Small hint
  Consider whether a piece of information belongs to an individual potion or to the entire class. Investigate what static means in that context.
  🎯 Bonus challenge
  Prevent external code from directly assigning an impossible remaining volume.