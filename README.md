# Composition Demo - Car & Engine 🚗⚙️

If you want to jump to a specific part of this readme, use the following:

* [Mindset shift from inheritance to composition](#from-is-a-to-has-a)
* [Walkthrough of the demo](#start-version---basic-composition)
* [Core design principles we have seen so far](#the-core-design-principles)
* [Mental model (how it all connects)](#mental-model-how-it-all-connects-)

# From “is-a” to “has-a”

In our previous lesson, we used inheritance:

```
Dog is a Mammal
Mammal is an Animal
```

Inheritance works well when the relationship is about **identity**.

But consider this:

> Is a Car an Engine?

> No.

> Does a Car have an Engine?

> Yes.

This shift from **identity thinking** to **composition thinking** is the key idea in this lesson.

# Start Version - Basic Composition

```csharp
public class Car
{
    public string Model { get; }
    public Engine Engine { get; }

    public Car(string model, Engine engine)
    {
        Model = model;
        Engine = engine;
    }

    public void StartCar()
    {
        Engine.Start();
    }
}
```

Here:

* A `Car` **has an** `Engine`.
* The `Car` delegates responsibility to the `Engine`.
* The `Engine` controls how it starts.

This already demonstrates **composition**.

However, the car depends directly on the concrete `Engine` class.

That limits flexibility.

# The Problem

What if we want:

* Electric engines
* Diesel engines
* Hybrid engines

A common instinct is:

```
ElectricCar : Car
DieselCar : Car
```

But that ties engine type to car type.

Instead, we want the engine to vary independently from the car.

# End Version - Composition with Abstraction

```csharp
public class Car
{
    public string Model { get; }
    public IEngine Engine { get; }

    public Car(string model, IEngine engine)
    {
        Model = model;
        Engine = engine;
    }

    public void StartCar()
    {
        Engine.Start();
    }
}
```

Now the car depends on an **abstraction**:

```csharp
public interface IEngine
{
    void Start();
}
```

Concrete implementations:

```csharp
public class ElectricEngine : IEngine { ... }
public class DieselEngine : IEngine { ... }
```

The car does not know or care which engine it receives.

It only knows:

> “I need something that can Start.”

# The Core Design Principles

## 1. Favor Composition Over Inheritance

Instead of creating new kinds of cars:

```
ElectricCar
DieselCar
HybridCar
```

We compose a car with an engine.

Composition allows behaviour to vary without changing the class hierarchy.

**Inheritance** models *identity*.
**Composition** models *capability*.

## 2. Program to Abstractions, Not Implementations

The car depends on `IEngine`, not `DieselEngine` or `ElectricEngine`.

This means:

* We can swap engines without modifying `Car`.
* The car is not tightly coupled to a specific engine type.

### A Small New Idea: Coupling

**Coupling** describes how dependent one class is on another.

If changing `DieselEngine` forces changes in `Car`, the two classes are tightly coupled.

High coupling makes systems fragile:

* Small changes ripple outward.
* Modifications become risky.

By depending on `IEngine` instead of a concrete engine, we reduce coupling.

`Car` depends only on the abstraction.

### A Sister Concept: Cohesion

If coupling is about how classes relate to each other,
**cohesion** is about how focused a class is internally.

A highly cohesive class:

* Has one clear responsibility.
* Contains closely related behaviour.
* Changes for one main reason.

In this demo:

* `Car` is responsible for being a car.
* `Engine` is responsible for engine behaviour.

That separation improves cohesion.

### Why This Matters

Good design aims for:

* **Low coupling** (reduce dependency between classes)
* **High cohesion** (clear, focused responsibility)

Composition and abstractions help us move in that direction.

We will build on these ideas step by step throughout the course.

## 3. Encapsulate What Varies

What varies in this system?

* Fuel type
* Charge percentage
* Engine startup behaviour

That variation belongs inside the engine classes.

The `Car` should not need to know *how* an engine works.

It only needs to know that it can be started.

## 4. Single Responsibility Principle

`Car` is responsible for:

* Being a car
* Delegating engine-related behaviour

`Engine` is responsible for:

* Managing engine-specific behaviour

Each class has one clear reason to change.

## 5. Open for Extension, Closed for Modification

If we want to add:

```csharp
public class HybridEngine : IEngine { ... }
```

We do **not** modify `Car`.

We extend the system by adding new engine types.

The `Car` class remains unchanged.

# What This Pattern Is

This approach is a simple example of the **Strategy Pattern**:

* Define an interface (`IEngine`)
* Create multiple implementations
* Inject the desired behaviour

The goal is not to memorize the pattern.

The goal is to understand:

* Composition increases flexibility
* Abstractions reduce coupling
* Responsibilities should be clear
* Variation should be isolated

# Key Insight

Inheritance answers:

> What is it?

Composition answers:

> What does it have?

When behaviour needs to vary independently, composition is usually the better choice.

# Mental Model: How It All Connects 🧠

Think of software design like layers of thinking.

We move from small code decisions to larger system structure.

## Layer 1 — OOP Tools

* Classes
* Interfaces
* Inheritance
* Composition
* Encapsulation
* Polymorphism

These are tools.
They do not guarantee good design by themselves.

## Layer 2 — Design Principles

Principles guide how we use the tools.

Examples:

* Favor composition over inheritance
* Program to abstractions, not implementations
* Single Responsibility Principle
* Open/Closed Principle

Principles guide decisions.

## Layer 3 — Design Patterns

When principles are applied repeatedly, patterns emerge.

Example from this demo:

* Strategy Pattern
  (Car uses an `IEngine` and can swap implementations)

Patterns are structured applications of principles.

## Layer 4 — Architecture

When patterns and principles are applied consistently at scale:

Architecture emerges.

Architecture is about:

* Managing dependencies
* Controlling coupling
* Maintaining cohesion
* Enabling change safely

## Another Way to See It

OOP → gives you tools

Principles → guide how you use them

Patterns → show common solutions

Architecture → emerges at scale

## Where Coupling and Cohesion Fit

They act as quality indicators:

* Low coupling → parts are independent
* High cohesion → parts are focused

Good architecture tends toward both.

## Why This Matters

Every small decision (like choosing `IEngine` instead of `DieselEngine`) moves toward:

* More flexible systems
* Easier change
* Clearer responsibilities

Design is not about memorizing patterns.

It is about learning to recognize:

* What varies
* What should remain stable
* Where responsibilities belong

That awareness grows into architectural thinking.

