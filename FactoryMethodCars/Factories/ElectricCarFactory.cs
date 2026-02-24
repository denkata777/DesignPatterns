using FactoryMethodCars.Products;

namespace FactoryMethodCars.Factories
{
    public class ElectricCarFactory : ICarFactory
    {
        public Car CreateCar(string model, int horsePower)
        {
            return new ElectricCar(model, horsePower);
        }
    }
}