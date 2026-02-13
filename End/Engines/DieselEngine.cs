using System;

namespace CompositionDemo.End.Engines
{
    public class DieselEngine : IEngine
    {
        public int FuelCapacityLtr { get; } // For simplicity in the demo, we dont actually use fuel. 

        public DieselEngine(int fuelCapacityLtr)
        {
            FuelCapacityLtr = fuelCapacityLtr;
        }

        public void Start()
        {
            Console.WriteLine($"The diesel engine warms up (little worm)");
            Console.WriteLine($"The car hums into life and sounds like a tractor");
            Console.WriteLine($"There is {FuelCapacityLtr} litres of fuel in the tank");
        }
    }
}
