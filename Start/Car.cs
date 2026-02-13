using System;

namespace CompositionDemo.Start
{
    public class Car
    {
        public string Model { get; } // A car HAS A model

        public Engine Engine { get; } // A car HAS A engine

        public Car(string model, Engine engine)
        {
            Model = model;
            Engine = engine;
        }

        public void StartCar()
        {
            Engine.Start(); // Defer responsibility/ delegates work to engine (details exist there)
        }

    }
}

/* 
    What if we wanted to model cars with different engine types (Electric, Petrol, Diesel, Hybrid, Solar, etc.)
    Your first through would be to use inheritance in a way similar to:

    PetrolCar : Car
    ElectricCar : Car
    etc.

    The key here is that we have an Engine that we delegate (defer to) functionailty to.
    This is based on the principle of encapsulation, where Engine controls how it works, and Car just asks it to perform the actions.

    This means the variation, different fuel sources with different capcities (litres vs charge%), should be encapsulated in the engine. 
    Since the engine is responsible for being an engine, thats not the job of the car, it has other respnsibilities. 

    Instead we will look to create an abstraction for engine and instead compose our car with that. 

    We can either make an abstract class or an interface. Most solutions do this with interfaces in modern C#, so we will implement it that way.
    You can see this in the 'End' namespace.
*/
