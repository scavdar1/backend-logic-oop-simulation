# Doğa Kahramanı – Simulation Logic (C# / OOP)

This repository contains a simplified excerpt of the backend logic behind **Doğa Kahramanı** ("Nature Hero"), an educational game about protecting the natural environment. It shows how the game's living things (entities) are modelled with object-oriented programming in C#.

## What the code does

- **`BaseEntity.cs`** – an abstract base class for every entity in the simulation. Each entity has an `Id`, a `Name` and `HealthPoints`. Subclasses must implement `UpdateState()`, and all entities share a `Heal()` method.
- **`SimulationManager.cs`** – keeps the list of entities and runs the simulation:
  - `Tick()` calls `UpdateState()` on every entity once per simulation step.
  - `ProcessEcologicalBalance()` finds entities whose health has dropped below 20 and heals them, modelling how the ecosystem recovers.

## Concepts used

- Abstraction and inheritance (abstract base class, abstract method)
- Polymorphism (`UpdateState()` behaves differently for each entity type)
- Encapsulation (`HealthPoints` can only be changed inside the class hierarchy)
- LINQ for filtering entities

## Note

This is a small, standalone excerpt for illustrating the design; it does not include the full game, its user interface or its content.

---
Şeyma Çavdar · Boğaziçi University, Computer Education & Instructional Technology
