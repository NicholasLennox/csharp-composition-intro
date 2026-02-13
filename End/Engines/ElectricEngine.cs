using System;

namespace CompositionDemo.End.Engines
{
    public class ElectricEngine : IEngine
    {
        public int ChargePercent { get; }

        public ElectricEngine(int chargePercent = 100) // Could just start at 100 be default
        {
            ChargePercent = chargePercent;
        }

        public void Start()
        {
            Console.WriteLine($"The electric engine hums into existance");
            Console.WriteLine($"There is {ChargePercent}% battery remaining");
        }
    }
}
