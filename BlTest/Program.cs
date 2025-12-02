using System;
using BlApi;
using Helpers;
using BO;

namespace BlTest
{
    internal class Program
    {
        private static readonly IBl s_bl = Factory.Get;

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "BL Test Console";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== BL Layer Testing Console ===\n");
            Console.ResetColor();

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\nMain Menu:");
                Console.WriteLine("1. Admin Tests");
                Console.WriteLine("2. Courier Tests");
                Console.WriteLine("3. Order Tests");
                Console.WriteLine("0. Exit");
                Console.Write("Choose option: ");
                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AdminMenu();
                            break;
                        case "2":
                            CourierMenu();
                            break;
                        case "3":
                            OrderMenu();
                            break;
                        case "0":
                            exit = true;
                            break;
                        default:
                            Console.WriteLine("Invalid choice, please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n❌ Error: {ex.Message}");
                    if (ex.InnerException != null)
                        Console.WriteLine($"↳ Inner: {ex.InnerException.Message}");
                    Console.ResetColor();
                }
            }

            Console.WriteLine("\nProgram finished. Press any key to exit...");
            Console.ReadKey();
        }

        // ---------------------------- ADMIN TESTS ----------------------------
        static void AdminMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\nAdmin Menu:");
                Console.WriteLine("1. Initialize DB");
                Console.WriteLine("2. Reset DB");
                Console.WriteLine("3. Show Config");
                Console.WriteLine("4. Forward Clock");
                Console.WriteLine("5. Show Clock");
                Console.WriteLine("0. Back");
                Console.Write("Choose: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        s_bl.Admin.InitializeDB();
                        Console.WriteLine("✅ DB Initialized successfully.");
                        break;
                    case "2":
                        s_bl.Admin.ResetDB();
                        Console.WriteLine("✅ DB Reset successfully.");
                        break;
                    case "3":
                        var conf = s_bl.Admin.GetConfig();
                        Console.WriteLine(conf.ToStringProperty());
                        break;
                    case "4":
                        Console.WriteLine("Forward by (Minute / Hour / Day): ");
                        string? input = Console.ReadLine()?.Trim().ToLower();
                        TimeUnit unit = input switch
                        {
                            "minute" => TimeUnit.MINUTE,
                            "hour" => TimeUnit.HOUR,
                            "day" => TimeUnit.DAY,
                            _ => TimeUnit.MINUTE
                        };
                        s_bl.Admin.ForwardClock(unit);
                        Console.WriteLine($"✅ Clock moved forward by one {unit}");
                        break;
                    case "5":
                        Console.WriteLine($"Current time: {s_bl.Admin.GetClock()}");
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        // ---------------------------- COURIER TESTS ----------------------------
        static void CourierMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\nCourier Menu:");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. List all couriers");
                Console.WriteLine("3. Get courier by ID");
                Console.WriteLine("4. Add new courier");
                Console.WriteLine("5. Update courier");
                Console.WriteLine("6. Delete courier");
                Console.WriteLine("0. Back");
                Console.Write("Choose: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Enter ID: ");
                        int id = int.Parse(Console.ReadLine()!);
                        Console.Write("Enter password (or press Enter): ");
                        string? pass = Console.ReadLine();
                        string role = s_bl.Courier.Login(id, pass);
                        Console.WriteLine($"✅ Login successful, role: {role}");
                        break;
                    case "2":
                        var list = s_bl.Courier.GetCouriers(s_bl.Admin.GetConfig().BossId);
                        foreach (var c in list) Console.WriteLine(c.ToStringProperty());
                        break;
                    case "3":
                        Console.Write("Enter courier ID: ");
                        int cid = int.Parse(Console.ReadLine()!);
                        var courier = s_bl.Courier.GetCourier(s_bl.Admin.GetConfig().BossId, cid);
                        Console.WriteLine(courier.ToStringProperty());
                        break;
                    case "4":
                        Console.Write("Enter new courier ID: ");
                        int newId = int.Parse(Console.ReadLine()!);
                        var newCourier = new Courier
                        {
                            Id = newId,
                            Name = "Test Courier",
                            PhoneNumber = "0500000000",
                            Email = "test@mail.com",
                            Password = "1234",
                            IsActive = true,
                            MaxDistance = 20,
                            TransportType = TransportType.Car,
                            StartTime = DateTime.Now
                        };
                        s_bl.Courier.AddCourier(s_bl.Admin.GetConfig().BossId, newCourier);
                        Console.WriteLine("✅ Courier added successfully.");
                        break;
                    case "5":
                        Console.Write("Enter courier ID to update: ");
                        int upd = int.Parse(Console.ReadLine()!);
                        var c2 = s_bl.Courier.GetCourier(s_bl.Admin.GetConfig().BossId, upd);
                        c2.IsActive = !c2.IsActive;
                        s_bl.Courier.UpdateCourier(s_bl.Admin.GetConfig().BossId, c2);
                        Console.WriteLine("✅ Courier updated.");
                        break;
                    case "6":
                        Console.Write("Enter courier ID to delete: ");
                        int del = int.Parse(Console.ReadLine()!);
                        s_bl.Courier.DeleteCourier(s_bl.Admin.GetConfig().BossId, del);
                        Console.WriteLine("✅ Courier deleted.");
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        // ---------------------------- ORDER TESTS ----------------------------
        static void OrderMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\nOrder Menu:");
                Console.WriteLine("1. Add order");
                Console.WriteLine("2. List all orders");
                Console.WriteLine("3. Assign order to courier");
                Console.WriteLine("4. Complete order");
                Console.WriteLine("5. Cancel order");
                Console.WriteLine("6. Show open orders for courier");
                Console.WriteLine("7. Show closed deliveries for courier");
                Console.WriteLine("0. Back");
                Console.Write("Choose: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        var order = new Order
                        {
                            BurgerOrderType = BurgerOrderType.doublePatty,
                            Description = "Test burger",
                            DeliveryAddress = "Tel Aviv",
                            Latitude = 32.07,
                            Longitude = 34.78,
                            CustomerName = "Test Customer",
                            CustomerPhone = "0501234567",
                            WeightOfDelivery = 0.5
                        };
                        s_bl.Order.AddOrder(s_bl.Admin.GetConfig().BossId, order);
                        Console.WriteLine("✅ Order added.");
                        break;
                    case "2":
                        foreach (var o in s_bl.Order.GetOrders(s_bl.Admin.GetConfig().BossId))
                            Console.WriteLine(o.ToStringProperty());
                        break;
                    case "3":
                        Console.Write("Enter courier ID: ");
                        int cid = int.Parse(Console.ReadLine()!);
                        Console.Write("Enter order ID: ");
                        int oid = int.Parse(Console.ReadLine()!);
                        s_bl.Order.AssignOrderToCourier(s_bl.Admin.GetConfig().BossId, cid, oid);
                        Console.WriteLine("✅ Order assigned to courier.");
                        break;
                    case "4":
                        Console.Write("Enter courier ID: ");
                        int crid = int.Parse(Console.ReadLine()!);
                        Console.Write("Enter delivery ID: ");
                        int did = int.Parse(Console.ReadLine()!);
                        s_bl.Order.CompleteOrder(s_bl.Admin.GetConfig().BossId, crid, did);
                        Console.WriteLine("✅ Order completed.");
                        break;
                    case "5":
                        Console.Write("Enter order ID to cancel: ");
                        int cancel = int.Parse(Console.ReadLine()!);
                        s_bl.Order.CancelOrder(s_bl.Admin.GetConfig().BossId, cancel);
                        Console.WriteLine("✅ Order canceled.");
                        break;
                    case "6":
                        Console.Write("Enter courier ID: ");
                        int courierId = int.Parse(Console.ReadLine()!);
                        foreach (var o in s_bl.Order.GetOpenOrders(s_bl.Admin.GetConfig().BossId, courierId))
                            Console.WriteLine(o.ToStringProperty());
                        break;
                    case "7":
                        Console.Write("Enter courier ID: ");
                        int courierId2 = int.Parse(Console.ReadLine()!);
                        foreach (var o in s_bl.Order.GetClosedDeliveries(s_bl.Admin.GetConfig().BossId, courierId2))
                            Console.WriteLine(o.ToStringProperty());
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
