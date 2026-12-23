# Part 01: Theoretical Questions

## Question 1

**a) Difference between a class and a struct**

| Class | Struct |
|---|---|
| Reference type | Value type |
| Assignment copies the reference | Assignment copies the data |
| Can inherit from another class | Cannot inherit from another struct or class (can implement interfaces) |
| Can be `null` | Cannot be `null` unless declared nullable (`T?`) |
| Suits entities with identity and behavior | Suits small values, such as an address or a point |

**b) Why classes suit large applications better**

- Inheritance and polymorphism let related types share and extend behavior.
- Passing an object copies only a reference, which is cheap for large objects.
- Several parts of the program can work with the same object.
- They model relationships between objects and support common design patterns.

Structs are still the better choice for small, independent values.

## Question 2

**a)** `Shipment` is the parent (base) class.

**b)** `ExpressShipment` is the child (derived) class.

**c)** `ExpressShipment` inherits the `TrackingCode` property with its `get` and `set`. Like every class, it also has the members of `object`, such as `ToString()` and `Equals()`. `ExtraFee` is its own member, not an inherited one. Constructors are not inherited.

**d)** Shared code is written once, so a fix or change is made in one place. This reduces duplication and inconsistency, makes new types easier to add, and lets all child objects be handled as the parent type.
