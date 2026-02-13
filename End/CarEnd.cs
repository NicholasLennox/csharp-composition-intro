using System;
using System.Xml.Serialization;
using CompositionDemo.End.Engines;

namespace CompositionDemo.End
{
    public class CarEnd
    {
        public string Model { get; }

        // We compose the abstraction not concrete implementations
        // This provides flexibilty, we can supply ay kind of engine, provided it implements the IEngine interface.
        // You will hear this articulated as 'configuring behaviour at runtime' 
        // The word runtime is used because we only know what engine is actually being used when the program runs.
        // Until then its just a placeholder for 'a engine'.

        // This is the basis for the two core principles of software design:
        // 1) Program to abstractions not implementations (IEngine is an abstraction, PetrolEngine is the implementation).
        // 2) Favour composition over inheritance (we rather have the IEngine composed than create a new kind of car).

        // The key with #2 is favour. It doesnt mean dont use inheritance, rather, see if you can use composition instead and if that simlifies things.

        // The pattern we are doing in this demo (have IEngine, create a concrete engine, pass that to car through its constructor)
        // is actually the most common and simple design patterns that exist: The Strategy Pattern. We will come back to this.
        public IEngine Engine { get; }

        public CarEnd(string model, IEngine engine)
        {
            Model = model;
            Engine = engine;
        }

        // Still defer/delegate to engine (where the responsibility lies)
        public void StartCar()
        {
            Engine.Start();
        }
    }
}
