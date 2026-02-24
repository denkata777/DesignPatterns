using System;
using FactoryMethodCars.Factories;
using FactoryMethodCars.Products;

namespace FactoryMethodCars
{
    class Program
    {
        static void Main(string[] args)
        {
            ICarFactory factory;

            factory = new ElectricCarFactory();
            Car car1 = factory.CreateCar("Tesla Model 3", 283);
            Console.WriteLine(car1);

            factory = new DieselCarFactory();
            Car car2 = factory.CreateCar("VW Golf", 150);
            Console.WriteLine(car2);

            factory = new SportCarFactory();
            Car car3 = factory.CreateCar("Ferrari F8", 710);
            Console.WriteLine(car3);
        }
    }
}