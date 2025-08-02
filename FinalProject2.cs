using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

public class FoodItem
{
    public string Name { get; }
    public Dictionary<string, int> Ingredients { get; }
    public double Price { get; }
    public int Calories { get; }

    public FoodItem(string name, Dictionary<string, int> ingredients, double price, int calories)
    {
        Name = name;
        Ingredients = ingredients;
        Price = price;
        Calories = calories;
    }
}

public class Inventory
{
    private Dictionary<string, int> _stock;
    private Dictionary<string, int> _thresholds;

    public Inventory(Dictionary<string, int> initialStock, Dictionary<string, int> thresholds)
    {
        _stock = initialStock;
        _thresholds = thresholds;
    }

    public bool CheckInventory(Dictionary<string, int> ingredients)
    {
        foreach (var ingredient in ingredients)
        {
            if (!_stock.ContainsKey(ingredient.Key) || _stock[ingredient.Key] < ingredient.Value)
            {
                return false;
            }
        }
        return true;
    }

    public void UpdateInventory(Dictionary<string, int> ingredients)
    {
        foreach (var ingredient in ingredients)
        {
            if (_stock.ContainsKey(ingredient.Key))
            {
                _stock[ingredient.Key] -= ingredient.Value;
                if (_stock[ingredient.Key] < 50)
                {
                    Console.WriteLine($"{ingredient.Key} is running low. Automatically ordering more...");
                    _stock[ingredient.Key] += 100;
                    Console.WriteLine($"{ingredient.Key} restocked to {_stock[ingredient.Key]}.");
                }
            }
        }
    }

    public void DisplayInventory()
    {
        Console.WriteLine("Current Inventory:");
        foreach (var item in _stock)
        {
            Console.WriteLine($"{item.Key}: {item.Value}");
        }
    }
}

public class Order
{
    public string CustomerName { get; set; }
    public List<FoodItem> Items { get; set; }

    public Order(string customerName)
    {
        CustomerName = customerName;
        Items = new List<FoodItem>();
    }

    public void AddMenuItem(FoodItem item)
    {
        Items.Add(item);
    }

    public double CalculateTotal()
    {
        return Items.Sum(item => item.Price);
    }
}

class Program
{
    static List<Order> orders = new List<Order>();
    static Inventory inventory;

    static List<FoodItem> menu = new List<FoodItem>()
    {
        new FoodItem("Big Mac", new Dictionary<string, int>() { { "Bread", 1 }, { "Beef Patty", 2 }, { "Lettuce", 1 }, { "Cheese", 1 }, { "Tomato", 1 } }, 5.99, 540),
        new FoodItem("McChicken", new Dictionary<string, int>() { { "Bread", 1 }, { "Chicken Patty", 1 }, { "Lettuce", 1 } }, 3.99, 400),
        new FoodItem("Quarter Pounder", new Dictionary<string, int>() { { "Bread", 1 }, { "Beef Patty", 1 }, { "Cheese", 1 }, { "Lettuce", 1 }, { "Tomato", 1 } }, 6.49, 590),
        new FoodItem("Filet-O-Fish", new Dictionary<string, int>() { { "Bread", 1 }, { "Fish Fillet", 1 }, { "Cheese", 1 } }, 4.79, 390),
        new FoodItem("Chicken Nuggets", new Dictionary<string, int>() { { "Chicken", 5 } }, 4.49, 250),
        new FoodItem("French Fries", new Dictionary<string, int>() { { "Potato", 3 }, { "Salt", 1 } }, 2.49, 320),
        new FoodItem("Apple Pie", new Dictionary<string, int>() { { "Apple", 2 }, { "Sugar", 1 } }, 1.99, 240),
        new FoodItem("McFlurry", new Dictionary<string, int>() { { "Ice Cream", 2 }, { "Topping", 1 } }, 3.49, 520),
        new FoodItem("McCafe Coffee", new Dictionary<string, int>() { { "Coffee Beans", 1 } }, 1.99, 120),
        new FoodItem("Egg McMuffin", new Dictionary<string, int>() { { "Bread", 1 }, { "Egg", 1 }, { "Cheese", 1 } }, 3.49, 300),
        new FoodItem("Hash Browns", new Dictionary<string, int>() { { "Potato", 2 }, { "Salt", 1 } }, 1.89, 150),
        new FoodItem("Happy Meal", new Dictionary<string, int>() { { "Bread", 1 }, { "Chicken Patty", 1 }, { "Potato", 2 } }, 4.99, 470),
        new FoodItem("Cheeseburger", new Dictionary<string, int>() { { "Bread", 1 }, { "Beef Patty", 1 }, { "Cheese", 1 }, { "Tomato", 1 } }, 3.29, 300),
        new FoodItem("Hotcakes", new Dictionary<string, int>() { { "Flour", 2 }, { "Sugar", 1 }, { "Syrup", 1 } }, 3.99, 350),
        new FoodItem("Ice Cream Cone", new Dictionary<string, int>() { { "Ice Cream", 1 } }, 1.49, 200)
    };

    static void Main(string[] args)
    {
        var initialStock = new Dictionary<string, int>()
        {
            { "Bread", 300 },
            { "Beef Patty", 100 },
            { "Lettuce", 100 },
            { "Tomato", 52 },
            { "Cheese", 100 },
            { "Chicken Patty", 100 },
            { "Potato", 200 },
            { "Salt", 50 },
            { "Fish Fillet", 50 },
            { "Apple", 50 },
            { "Sugar", 50 },
            { "Ice Cream", 50 },
            { "Topping", 50 },
            { "Coffee Beans", 50 },
            { "Egg", 50 },
            { "Flour", 50 },
            { "Syrup", 50 }
        };

        var thresholds = new Dictionary<string, int>()
        {
            { "Bread", 50 },
            { "Beef Patty", 50 },
            { "Lettuce", 50 },
            { "Tomato", 50 },
            { "Cheese", 50 },
            { "Chicken Patty", 50 },
            { "Potato", 50 },
            { "Salt", 50 },
            { "Fish Fillet", 50 },
            { "Apple", 50 },
            { "Sugar", 50 },
            { "Ice Cream", 50 },
            { "Topping", 50 },
            { "Coffee Beans", 50 },
            { "Egg", 50 },
            { "Flour", 50 },
            { "Syrup", 50 }
        };

        inventory = new Inventory(initialStock, thresholds);

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("Menu:");
            Console.WriteLine("1. Accept Order");
            Console.WriteLine("2. Edit Order");
            Console.WriteLine("3. Delete Order");
            Console.WriteLine("4. View Orders");
            Console.WriteLine("5. View Inventory");
            Console.WriteLine("6. Exit");
            Console.WriteLine("Enter your choice:");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AcceptOrder();
                    break;
                case 2:
                    EditOrder();
                    break;
                case 3:
                    DeleteOrder();
                    break;
                case 4:
                    ViewOrders();
                    break;
                case 5:
                    inventory.DisplayInventory();
                    break;
                case 6:
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void AcceptOrder()
    {
        Console.WriteLine("Enter customer name:");
        string customerName = Console.ReadLine();
        var order = new Order(customerName);

        Console.WriteLine("Available Menu:");
        for (int i = 0; i < menu.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {menu[i].Name} - ${menu[i].Price} ({menu[i].Calories} calories)");
        }

        Console.WriteLine("Enter the item numbers (comma separated):");
        var itemNumbers = Console.ReadLine().Split(',').Select(int.Parse).ToList();

        foreach (var num in itemNumbers)
        {
            if (num >= 1 && num <= menu.Count)
            {
                var item = menu[num - 1];
                if (inventory.CheckInventory(item.Ingredients))
                {
                    order.AddMenuItem(item);
                    inventory.UpdateInventory(item.Ingredients);
                }
                else
                {
                    Console.WriteLine($"{item.Name} is unavailable due to insufficient ingredients.");
                }
            }
            else
            {
                Console.WriteLine("Invalid item number.");
            }
        }

        orders.Add(order);
        PrintReceipt(order);
        Console.WriteLine("Your order will be ready in 5 minutes. Thank you for your patience!");
    }

    static void EditOrder()
    {
        if (orders.Count == 0)
        {
            Console.WriteLine("No orders available to edit.");
            return;
        }

        ViewOrders();
        Console.WriteLine("Enter the order number to edit:");
        int orderNumber = Convert.ToInt32(Console.ReadLine()) - 1;

        if (orderNumber >= 0 && orderNumber < orders.Count)
        {
            var selectedOrder = orders[orderNumber];

            Console.WriteLine($"Editing order for {selectedOrder.CustomerName}");
            Console.WriteLine("1. Add Items");
            Console.WriteLine("2. Remove Items");
            Console.WriteLine("Enter your choice:");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Available Menu:");
                    for (int i = 0; i < menu.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {menu[i].Name} - ${menu[i].Price} ({menu[i].Calories} calories)");
                    }
                    Console.WriteLine("Enter the item numbers to add (comma separated):");
                    var itemNumbers = Console.ReadLine().Split(',').Select(int.Parse).ToList();

                    foreach (var num in itemNumbers)
                    {
                        if (num >= 1 && num <= menu.Count)
                        {
                            var item = menu[num - 1];
                            if (inventory.CheckInventory(item.Ingredients))
                            {
                                selectedOrder.AddMenuItem(item);
                                inventory.UpdateInventory(item.Ingredients);
                            }
                            else
                            {
                                Console.WriteLine($"{item.Name} is unavailable.");
                            }
                        }
                    }
                    break;
                case 2:
                    Console.WriteLine("Items in the order:");
                    for (int i = 0; i < selectedOrder.Items.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {selectedOrder.Items[i].Name}");
                    }
                    Console.WriteLine("Enter the item numbers to remove (comma separated):");
                    var removeNumbers = Console.ReadLine().Split(',').Select(int.Parse).ToList();

                    foreach (var num in removeNumbers.OrderByDescending(n => n))
                    {
                        if (num >= 1 && num <= selectedOrder.Items.Count)
                        {
                            selectedOrder.Items.RemoveAt(num - 1);
                        }
                    }
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            Console.WriteLine("Order updated successfully.");
        }
        else
        {
            Console.WriteLine("Invalid order number.");
        }
    }

    static void DeleteOrder()
    {
        if (orders.Count == 0)
        {
            Console.WriteLine("No orders available to delete.");
            return;
        }

        ViewOrders();
        Console.WriteLine("Enter the order number to delete:");
        int orderNumber = Convert.ToInt32(Console.ReadLine()) - 1;

        if (orderNumber >= 0 && orderNumber < orders.Count)
        {
            var selectedOrder = orders[orderNumber];
            orders.RemoveAt(orderNumber);
            Console.WriteLine($"Order for {selectedOrder.CustomerName} deleted successfully.");
        }
        else
        {
            Console.WriteLine("Invalid order number.");
        }
    }

    static void ViewOrders()
    {
        if (orders.Count == 0)
        {
            Console.WriteLine("No current orders.");
            return;
        }

        Console.WriteLine("Current Orders:");
        for (int i = 0; i < orders.Count; i++)
        {
            var order = orders[i];
            Console.WriteLine($"{i + 1}. Customer: {order.CustomerName}");
            foreach (var item in order.Items)
            {
                Console.WriteLine($"  - {item.Name} (${item.Price})");
            }
        }
    }

    static void PrintReceipt(Order order)
    {
        Console.WriteLine($"Receipt for {order.CustomerName}:");
        foreach (var item in order.Items)
        {
            Console.WriteLine($"- {item.Name}: ${item.Price} ({item.Calories} calories)");
        }
        Console.WriteLine($"Total: ${order.CalculateTotal()}");
    }
}
