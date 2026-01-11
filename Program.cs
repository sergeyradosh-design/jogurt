// See https://aka.ms/new-console-template for more information


using System;

class Car
{
    public string Brand;
    public string Model;
    public int Year;
    public decimal Price;
    public bool IsSold;
    public Car(string brand, string model, int year, decimal price)
    {
        Brand = brand;
        Model = model;
        Year = year;
        Price = price;
        IsSold = false;
    }
    public void ShowInfo()
    {
        Console.WriteLine($"Авто: {Brand} {Model}, {Year} рік, Ціна: {Price}$");
    }
}
class Client
{
    public string Name;
    public string Phone;
    public Client(string name, string phone)
    {
        Name = name;
        Phone = phone;
    }
    public void BuyCar(Car car, Manager manager)
    {
        manager.SellCar(this, car);
    }
}
class Manager
{
    public string Name;
    public Manager(string name)
    {
        Name = name;
    }
    public void SellCar(Client client, Car car)
    {
        if (car.IsSold)
        {
            Console.WriteLine("Авто вже продане.");
            return;
        }

        Order order = new Order(client, car);
        car.IsSold = true;

        Console.WriteLine("Продаж успішно оформлено.");
        order.ShowOrder();
    }
}
class Order
{
    public Client Client;
    public Car Car;
    public DateTime Date;
    public Order(Client client, Car car)
    {
        Client = client;
        Car = car;
        Date = DateTime.Now;
    }
    public void ShowOrder()
    {
        Console.WriteLine("----- Замовлення -----");
        Console.WriteLine($"Клієнт: {Client.Name}");
        Console.WriteLine($"Телефон: {Client.Phone}");
        Console.WriteLine($"Авто: {Car.Brand} {Car.Model}");
        Console.WriteLine($"Дата: {Date}");
        Console.WriteLine("----------------------");
    }
}
class Program
{
    static void Main()
    {
        Car car = new Car("Audi", "Q8", 2020, 25000);
        Client client = new Client("Сергій Радош", "099-123-45-67");
        Manager manager = new Manager("Василь");
        car.ShowInfo();
        Console.WriteLine();
        client.BuyCar(car, manager);
        Console.ReadKey();
    }
}

