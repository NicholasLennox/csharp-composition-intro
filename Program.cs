using CompositionDemo.End;
using CompositionDemo.End.Engines;
using CompositionDemo.Start;

internal class Program
{
    private static void Main(string[] args)
    {
        // Start (basic composition)
        Engine petrolEngine = new Engine("Petrol");
        Car myCar = new Car("Honda Civic", petrolEngine);
        myCar.StartCar();

        // End (composition with IEngine)
        IEngine elecEngine = new ElectricEngine(); // Defaults to 100% charge
        CarEnd car = new CarEnd("Tesla Model X", elecEngine);
        car.StartCar();

        IEngine dieselEngine = new DieselEngine(50);
        CarEnd truck = new CarEnd("Toyota Hilux", dieselEngine);
        truck.StartCar();
    }
}