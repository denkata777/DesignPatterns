using FactoryMethodCars.Products;

namespace FactoryMethodCars.Factories
{
    public class DieselCarFactory : ICarFactory
    {
        public Car CreateCar(string model, int horsePower)
        {
            return new DieselCar(model, horsePower);
        }
    }
}