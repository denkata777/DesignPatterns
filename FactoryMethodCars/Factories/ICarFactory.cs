using FactoryMethodCars.Products;

namespace FactoryMethodCars.Factories
{
    public interface ICarFactory
    {
        Car CreateCar(string model, int horsePower);
    }
}