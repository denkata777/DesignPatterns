namespace FactoryMethodCars.Products
{
    public class SportCar : Car
    {
        public SportCar(string model, int horsePower)
            : base(model, horsePower)
        {
        }
    }
}