namespace CarShowroom
{
    internal abstract class Vehicle
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public decimal Price { get; set; }

        public abstract void DisplayInfo();
    }
}