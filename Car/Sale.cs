namespace CarShowroom
{
    internal class Sale
    {
        public int CarId { get; set; }
        public int CustomerId { get; set; }

        public Sale(int carId, int customerId)
        {
            CarId = carId;
            CustomerId = customerId;
        }

        public void Display()
        {
            Console.WriteLine($"Car ID: {CarId} sold to Customer ID: {CustomerId}");
        }
    }
}