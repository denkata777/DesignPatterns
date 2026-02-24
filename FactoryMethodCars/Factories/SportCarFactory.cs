using FactoryMethodCars.Products;

namespace FactoryMethodCars.Factories
{
    public class SportCarFactory : ICarFactory
    {
        public Car CreateCar(string model, int horsePower)
        {
            return new SportCar(model, horsePower);
        }
    }
}