using System;
using System.Collections.Generic;
using System.Linq;

namespace ShopSystem
{
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public double Rating { get; set; }

        public Product(string name, decimal price, string description, string category, double rating)
        {
            Name = name;
            Price = price;
            Description = description;
            Category = category;
            Rating = rating;
        }

        public override string ToString()
        {
            return $"Назва: {Name}, Ціна: {Price} грн, Категорія: {Category}, Рейтинг: {Rating}";
        }
    }

    public class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public List<Order> PurchaseHistory { get; set; } = new List<Order>();

        public User(string login, string password)
        {
            Login = login;
            Password = password;
        }

        public void AddOrder(Order order) => PurchaseHistory.Add(order);
    }

    public class Order
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public List<int> Quantities { get; set; } = new List<int>();
        public decimal TotalPrice { get; private set; }
        public string Status { get; set; }

        public Order()
        {
            Status = "Нове";
        }

        public void AddProduct(Product product, int quantity)
        {
            Products.Add(product);
            Quantities.Add(quantity);
            TotalPrice += product.Price * quantity;
        }

        public override string ToString()
        {
            string result = "Замовлення:\n";
            for (int i = 0; i < Products.Count; i++)
                result += $"{Products[i].Name} x{Quantities[i]} = {Products[i].Price * Quantities[i]} грн\n";
            result += $"Загальна вартість: {TotalPrice} грн, Статус: {Status}";
            return result;
        }
    }

    public interface ISearchable
    {
        List<Product> SearchByPrice(decimal minPrice, decimal maxPrice);
        List<Product> SearchByCategory(string category);
        List<Product> SearchByRating(double minRating);
    }

    public class Shop : ISearchable
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public List<User> Users { get; set; } = new List<User>();

        public void AddUser(User user) => Users.Add(user);

        public List<Product> SearchByPrice(decimal minPrice, decimal maxPrice) =>
            Products.Where(p => p.Price >= minPrice && p.Price <= maxPrice).ToList();

        public List<Product> SearchByCategory(string category) =>
            Products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

        public List<Product> SearchByRating(double minRating) =>
            Products.Where(p => p.Rating >= minRating).ToList();

        public void DisplayProducts() => Products.ForEach(p => Console.WriteLine(p));
    }

    class Program
    {
        static void Main()
        {
            Shop shop = new Shop();
            shop.Products.Add(new Product("Ноутбук", 25000, "Потужний ноутбук", "Електроніка", 4.5));
            shop.Products.Add(new Product("Смартфон", 15000, "Смартфон з камерою", "Електроніка", 4.7));
            shop.Products.Add(new Product("Книга", 300, "Книга про програмування", "Книги", 4.9));
            shop.Products.Add(new Product("Мікрохвильовка", 3500, "Мікрохвильова піч", "Побутова техніка", 4.2));

            User user = new User("den", "12345");
            shop.AddUser(user);

            while (true)
            {
                Console.WriteLine("\n=== Магазин ===");
                Console.WriteLine("1. Переглянути всі товари");
                Console.WriteLine("2. Пошук за ціною");
                Console.WriteLine("3. Пошук за категорією");
                Console.WriteLine("4. Пошук за рейтингом");
                Console.WriteLine("5. Створити замовлення");
                Console.WriteLine("6. Переглянути історію покупок");
                Console.WriteLine("0. Вийти");
                Console.Write("Оберіть дію: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        shop.DisplayProducts();
                        break;

                    case "2":
                        Console.Write("Мінімальна ціна: ");
                        decimal minPrice = decimal.Parse(Console.ReadLine());
                        Console.Write("Максимальна ціна: ");
                        decimal maxPrice = decimal.Parse(Console.ReadLine());
                        var priceResults = shop.SearchByPrice(minPrice, maxPrice);
                        priceResults.ForEach(p => Console.WriteLine(p));
                        break;

                    case "3":
                        Console.Write("Категорія: ");
                        string category = Console.ReadLine();
                        var categoryResults = shop.SearchByCategory(category);
                        categoryResults.ForEach(p => Console.WriteLine(p));
                        break;

                    case "4":
                        Console.Write("Мінімальний рейтинг: ");
                        double rating = double.Parse(Console.ReadLine());
                        var ratingResults = shop.SearchByRating(rating);
                        ratingResults.ForEach(p => Console.WriteLine(p));
                        break;

                    case "5":
                        Order order = new Order();
                        while (true)
                        {
                            Console.WriteLine("Введіть назву товару для замовлення (або '0' для завершення): ");
                            string productName = Console.ReadLine();
                            if (productName == "0") break;
                            Product product = shop.Products.FirstOrDefault(p => p.Name.Equals(productName, StringComparison.OrdinalIgnoreCase));
                            if (product == null) { Console.WriteLine("Товар не знайдено."); continue; }
                            Console.Write("Кількість: ");
                            int qty = int.Parse(Console.ReadLine());
                            order.AddProduct(product, qty);
                        }
                        user.AddOrder(order);
                        Console.WriteLine("Замовлення створено!");
                        break;

                    case "6":
                        if (user.PurchaseHistory.Count == 0)
                        {
                            Console.WriteLine("Історія покупок порожня.");
                        }
                        else
                        {
                            user.PurchaseHistory.ForEach(o => Console.WriteLine(o + "\n"));
                        }
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірна команда.");
                        break;
                }
            }
        }
    }
}
