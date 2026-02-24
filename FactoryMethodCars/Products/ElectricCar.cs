namespace FactoryMethodCars.Products
{
    public class ElectricCar : Car
    {
        public ElectricCar(string model, int horsePower)
            : base(model, horsePower)
        {
        }
    }
}