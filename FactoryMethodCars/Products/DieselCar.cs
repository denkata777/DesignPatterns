namespace FactoryMethodCars.Products
{
    public class DieselCar : Car
    {
        public DieselCar(string model, int horsePower)
            : base(model, horsePower)
        {
        }
    }
}