namespace FactoryMethodCars.Products
{
    public abstract class Car
    {
        public string Model { get; set; }
        public int HorsePower { get; set; }

        protected Car(string model, int horsePower)
        {
            Model = model;
            HorsePower = horsePower;
        }

        public override string ToString()
        {
            return $"{GetType().Name} - Model: {Model}, HP: {HorsePower}";
        }
    }
}