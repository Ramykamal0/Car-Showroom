namespace CarShowroom
{
    internal class Car : Vehicle
    {
        public int Id { get; set; }
        public int Doors { get; set; }

        public Car(int id, string brand, string model, decimal price, int doors)
        {
            Id = id;
            Brand = brand;
            Model = model;
            Price = price;
            Doors = doors;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"ID    : {Id}");
            Console.WriteLine($"Brand : {Brand}");
            Console.WriteLine($"Model : {Model}");
            Console.WriteLine($"Price : {Price}");
            Console.WriteLine($"Doors : {Doors}");
        }
    }
}