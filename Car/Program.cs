using System;
using System.Collections.Generic;

namespace CarShowroom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Car> cars = new List<Car>();
            List<Customer> customers = new List<Customer>();
            List<Sale> sales = new List<Sale>();

            int nextCarId = 1;
            int nextCustomerId = 1;

            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n===== Car Showroom =====");
                Console.WriteLine("1- Add Car");
                Console.WriteLine("2- Show Cars");
                Console.WriteLine("3- Search Car");
                Console.WriteLine("4- Delete Car");
                Console.WriteLine("5- Add Customer");
                Console.WriteLine("6- Sell Car");
                Console.WriteLine("7- Show Sales");
                Console.WriteLine("8- Exit");
                Console.Write("Choose: ");

                int choice;

                while (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.Write("Invalid input, try again: ");
                }

                switch (choice)
                {
                    case 1:
                        AddCar(cars, ref nextCarId);
                        break;

                    case 2:
                        ShowCars(cars);
                        break;

                    case 3:
                        SearchCar(cars);
                        break;

                    case 4:
                        DeleteCar(cars);
                        break;

                    case 5:
                        AddCustomer(customers, ref nextCustomerId);
                        break;

                    case 6:
                        SellCar(cars, customers, sales);
                        break;

                    case 7:
                        ShowSales(sales);
                        break;

                    case 8:
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
            }
        }

        // Add Car
        static void AddCar(List<Car> cars, ref int id)
        {
            Console.Write("Enter Brand: ");
            string brand = Console.ReadLine();

            Console.Write("Enter Model: ");
            string model = Console.ReadLine();

            decimal price;
            Console.Write("Enter Price: ");
            while (!decimal.TryParse(Console.ReadLine(), out price))
            {
                Console.Write("Invalid price, try again: ");
            }

            int doors;
            Console.Write("Enter Doors: ");
            while (!int.TryParse(Console.ReadLine(), out doors))
            {
                Console.Write("Invalid number, try again: ");
            }

            cars.Add(new Car(id, brand, model, price, doors));
            Console.WriteLine("Car Added Successfully");

            id++;
        }

        // Show Cars
        static void ShowCars(List<Car> cars)
        {
            if (cars.Count == 0)
            {
                Console.WriteLine("No Cars Found");
                return;
            }

            foreach (var car in cars)
            {
                car.DisplayInfo();
                Console.WriteLine("----------------");
            }
        }

        // Search Car
        static void SearchCar(List<Car> cars)
        {
            Console.Write("Enter Car ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Car car = cars.Find(c => c.Id == id);

            if (car == null)
            {
                Console.WriteLine("Car Not Found");
                return;
            }

            car.DisplayInfo();
        }

        // Delete Car
        static void DeleteCar(List<Car> cars)
        {
            Console.Write("Enter Car ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Car car = cars.Find(c => c.Id == id);

            if (car == null)
            {
                Console.WriteLine("Car Not Found");
                return;
            }

            cars.Remove(car);
            Console.WriteLine("Car Deleted Successfully");
        }

        // Add Customer
        static void AddCustomer(List<Customer> customers, ref int id)
        {
            Console.Write("Enter Customer Name: ");
            string name = Console.ReadLine();

            customers.Add(new Customer(id, name));
            Console.WriteLine("Customer Added Successfully");

            id++;
        }

        // Sell Car
        static void SellCar(List<Car> cars, List<Customer> customers, List<Sale> sales)
        {
            Console.Write("Enter Car ID: ");
            int carId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Customer ID: ");
            int customerId = Convert.ToInt32(Console.ReadLine());

            Car car = cars.Find(c => c.Id == carId);
            Customer customer = customers.Find(c => c.Id == customerId);

            if (car == null)
            {
                Console.WriteLine("Car Not Found");
                return;
            }

            if (customer == null)
            {
                Console.WriteLine("Customer Not Found");
                return;
            }

            sales.Add(new Sale(carId, customerId));
            cars.Remove(car);

            Console.WriteLine("Car Sold Successfully");
        }

        // Show Sales
        static void ShowSales(List<Sale> sales)
        {
            if (sales.Count == 0)
            {
                Console.WriteLine("No Sales Yet");
                return;
            }

            foreach (var sale in sales)
            {
                sale.Display();
            }
        }
    }
}