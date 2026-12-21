# Part 01 — Theoretical Questions

## Q1. Abstraction

### a) What is Abstraction in Object-Oriented Programming?

Abstraction is one of the fundamental concepts of Object-Oriented Programming (OOP). It is the process of hiding implementation details and exposing only the essential features and functionalities of an object.

It allows developers to focus on **what an object does rather than how it does it**, reducing complexity and making software easier to understand and maintain.

### b) Why is abstraction considered one of the four pillars of OOP?

Abstraction is considered one of the four pillars of OOP because it helps manage complexity by exposing essential functionality while hiding unnecessary implementation details.

Its main benefits include:

- **Reducing Complexity:** Simplifies interactions with objects by hiding internal implementation details.
- **Improving Maintainability:** Allows internal implementations to change without affecting external code that depends on the abstraction.
- **Enhancing Security:** Restricts direct access to internal implementation details.
- **Promoting Flexibility and Reusability:** Enables different implementations to follow the same abstraction.
- **Supporting Loose Coupling:** Reduces dependencies between components and makes systems easier to extend.


---

## Q2. Abstract Classes vs. Interfaces

### a) What is the difference between an Abstract Class and an Interface?

An **Abstract Class** is a class that cannot be instantiated directly and is designed to serve as a base class for related classes. It can contain both abstract members (without implementation) and concrete members (with implementation), as well as fields, constructors, and properties.

An **Interface** defines a contract that specifies the members a class must implement. It is primarily used to establish common behavior across potentially unrelated classes without requiring them to share a common base class.

The main differences are:

| Feature | Abstract Class | Interface |
|---|---|---|
| Purpose | Provides a common base and shared functionality. | Defines a contract for implementing classes. |
| Methods | Supports abstract and concrete methods. | Defines member contracts and can also provide default implementations in modern C#. |
| Fields | Can contain instance fields. | Cannot contain instance fields. |
| Constructors | Can have constructors. | Cannot have instance constructors. |
| Access Modifiers | Supports different access modifiers. | Interface members are generally public by default, with additional accessibility rules for certain members. |
| Inheritance | A class can inherit from only one base class. | A class can implement multiple interfaces. |
| Instantiation | Cannot be instantiated directly. | Cannot be instantiated directly. |

### b) When would you choose an Interface instead of an Abstract Class?

An Interface is preferred when you want to define a common contract that can be implemented by multiple classes, especially when those classes are unrelated or already inherit from another base class.

Choose an Interface when:

- You need to support multiple contracts because C# does not allow multiple class inheritance.
- Different classes should share the same behavior contract without sharing a common implementation.
- You want to achieve loose coupling and make components easier to test and maintain.
- You want to provide flexibility by allowing different classes to implement the same functionality in different ways.

**Example:** Different classes such as `Car`, `Robot`, and `Person` can implement an `IMovable` interface, even though they do not share the same base class.

### c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?

No, C# does not support multiple class inheritance. Therefore, a class cannot inherit from more than one abstract class or concrete class. It can inherit from only one base class, whether that class is abstract or non-abstract.

However, a class can implement multiple interfaces simultaneously, allowing it to fulfill multiple contracts.

**Example:**

```csharp
public interface IDrivable
{
    void Drive();
}

public interface IFlyable
{
    void Fly();
}

public abstract class Vehicle
{
    public abstract void Start();
}

public class FlyingCar : Vehicle, IDrivable, IFlyable
{
    public override void Start()
    {
        Console.WriteLine("Vehicle started.");
    }

    public void Drive()
    {
        Console.WriteLine("Driving...");
    }

    public void Fly()
    {
        Console.WriteLine("Flying...");
    }
}
```

In this example, `FlyingCar` inherits from one abstract class (`Vehicle`) and implements two interfaces (`IDrivable` and `IFlyable`).

This demonstrates how C# supports single class inheritance while allowing multiple interface implementation.