using System;
using System.Collections.Specialized;
using BlApi;
using BO;

namespace BlTest
{
    internal class Program
    {
        // שדה סטטי של השכבה הלוגית לפי ההנחיות (Factory + Singleton)
        private static readonly IBl s_bl = Factory.Get;

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "BL Test Console";

            bool exit = false;
            while (!exit)
            {
                PrintMainMenu();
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
                        case "4":
                            DemoScenario();
                            break;
                        case "0":
                            exit = true;
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine();
                    Console.WriteLine($"Error: {ex.Message}");
                    if (ex.InnerException != null)
                        Console.WriteLine($"Inner: {ex.InnerException.Message}");
                    Console.ResetColor();
                }
            }

            Console.WriteLine("\nProgram finished. Press any key to exit...");
            Console.ReadKey();
        }

        // ---------------------------- MAIN MENU ----------------------------

        private static void PrintMainMenu()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== BL Test Main Menu ===");
            Console.ResetColor();
            Console.WriteLine("1. Admin tests");
            Console.WriteLine("2. Courier tests");
            Console.WriteLine("3. Order tests");
            Console.WriteLine("4. Demo scenario (auto)");
            Console.WriteLine("0. Exit");
            Console.Write("Choose option: ");
        }

        // ---------------------------- ADMIN MENU ----------------------------

        private static void AdminMenu()
        {
            bool back = false;

            while (!back)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("=== Admin Menu ===");
                Console.ResetColor();
                Console.WriteLine("1. Initialize DB with demo data");
                Console.WriteLine("2. Reset DB");
                Console.WriteLine("3. Show config");
                Console.WriteLine("4. Forward clock");
                Console.WriteLine("5. Show clock");
                Console.WriteLine("6. Change Config");
                Console.WriteLine("0. Back");
                Console.Write("Choose option: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            s_bl.Admin.InitializeDB();
                            Console.WriteLine("DB initialized with demo data.");
                            break;

                        case "2":
                            s_bl.Admin.ResetDB();
                            Console.WriteLine("DB reset completed.");
                            break;

                        case "3":
                            Config conf = s_bl.Admin.GetConfig();
                            Console.WriteLine(conf);
                            break;

                        case "4":
                            ForwardClockMenu();
                            break;

                        case "5":
                            DateTime now = s_bl.Admin.GetClock();
                            Console.WriteLine($"Current system clock: {now}");
                            break;

                        case "6":
                            Config config = EditConfigInteractive();
                            s_bl.Admin.SetConfig(config);
                            Console.WriteLine("Configuration updated.");
                            break;

                        case "0":
                            back = true;
                            break;

                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error in Admin menu: {ex.Message}");
                    if (ex.InnerException != null)
                        Console.WriteLine($"Inner: {ex.InnerException.Message}");
                    Console.ResetColor();
                }
            }
        }
        ///////////// CHAMGE CONFIG METHOD///////
        private static BO.Config EditConfigInteractive()
        {
            // Load current config so pressing Enter keeps current values
            BO.Config conf = s_bl.Admin.GetConfig();

            Console.WriteLine("Edit configuration (press Enter to keep current value):");

            string? input;

            Console.Write($"BossId ({conf.BossId}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && int.TryParse(input, out int bossId))
                conf.BossId = bossId;

            Console.Write($"BossPassword ({(string.IsNullOrEmpty(conf.BossPassword) ? "<empty>" : "<hidden>")}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrEmpty(input))
                conf.BossPassword = input;

            Console.Write($"CompanyAddress ({conf.CompanyAddress ?? "null"}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrEmpty(input))
                conf.CompanyAddress = input;
            else if (input != null && input.Trim().ToLower() == "null")
                conf.CompanyAddress = null;

            Console.Write($"Latitude ({(conf.Latitude.HasValue ? conf.Latitude.ToString() : "null")}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                if (input.Trim().ToLower() == "null")
                    conf.Latitude = null;
                else if (double.TryParse(input, out double lat))
                    conf.Latitude = lat;
            }

            Console.Write($"Longitude ({(conf.Longitude.HasValue ? conf.Longitude.ToString() : "null")}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                if (input.Trim().ToLower() == "null")
                    conf.Longitude = null;
                else if (double.TryParse(input, out double lon))
                    conf.Longitude = lon;
            }

            Console.Write($"MaxAirDistance ({(conf.MaxAirDistance.HasValue ? conf.MaxAirDistance.ToString() : "null")}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                if (input.Trim().ToLower() == "null")
                    conf.MaxAirDistance = null;
                else if (double.TryParse(input, out double mad))
                    conf.MaxAirDistance = mad;
            }

            Console.Write($"AverageCarSpeed ({conf.AverageCarSpeed}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && double.TryParse(input, out double acs))
                conf.AverageCarSpeed = acs;

            Console.Write($"AverageMCSpeed ({conf.AverageMCSpeed}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && double.TryParse(input, out double amcs))
                conf.AverageMCSpeed = amcs;

            Console.Write($"AverageBCSpeed ({conf.AverageBCSpeed}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && double.TryParse(input, out double abcs))
                conf.AverageBCSpeed = abcs;

            Console.Write($"AverageWalkSpeed ({conf.AverageWalkSpeed}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && double.TryParse(input, out double aws))
                conf.AverageWalkSpeed = aws;

            // TimeSpan fields: ask for minutes (Enter keeps current)
            Console.Write($"MaxTimeSupplyRange in minutes ({conf.MaxTimeSupplyRange.TotalMinutes}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && double.TryParse(input, out double mtmin))
                conf.MaxTimeSupplyRange = TimeSpan.FromMinutes(mtmin);

            Console.Write($"RiskRange in minutes ({conf.RiskRange.TotalMinutes}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && double.TryParse(input, out double rmin))
                conf.RiskRange = TimeSpan.FromMinutes(rmin);

            Console.Write($"UnActiveTimeRange in minutes ({conf.UnActiveTimeRange.TotalMinutes}): ");
            input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input) && double.TryParse(input, out double umin))
                conf.UnActiveTimeRange = TimeSpan.FromMinutes(umin);

            // Persist changes into DAL (only updated values are assigned inside SetConfig)
            return conf;
        }  
    

        /// <summary>
        /// //////CONIFGURE FORWARD CLOCK MENU
        /// </summary>
        private static void ForwardClockMenu()
        {
            Console.WriteLine("Forward clock by:");
            Console.WriteLine("1. One minute");
            Console.WriteLine("2. One hour");
            Console.WriteLine("3. One day");
            Console.Write("Choose: ");
            string? input = Console.ReadLine();

            TimeUnit unit = input switch
            {
                "1" => TimeUnit.MINUTE,
                "2" => TimeUnit.HOUR,
                "3" => TimeUnit.DAY,
                _ => TimeUnit.MINUTE
            };

            s_bl.Admin.ForwardClock(unit);
            Console.WriteLine($"Clock moved forward by one {unit}.");
        }

        // ---------------------------- COURIER MENU ----------------------------

        private static void CourierMenu()
        {
            bool back = false;
            int managerId = s_bl.Admin.GetConfig().BossId;
            bool LoggedInAsManager = false;

            while (!back)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("=== Courier Menu ===");
                Console.ResetColor();
                Console.WriteLine("1. Login (as courier / manager)");
                Console.WriteLine("2. List all couriers (manager, demo)");
                Console.WriteLine("3. Get courier by ID");
                Console.WriteLine("4. Add demo courier");
                Console.WriteLine("5. Toggle courier active status");
                Console.WriteLine("6. Delete courier");
                Console.WriteLine("0. Back");
                Console.Write("Choose option: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();
                try
                {
                    switch (choice)
                    {
                        case "1":
                            CourierLogin(ref LoggedInAsManager);
                            break;

                        case "2":
                            if (LoggedInAsManager == true)
                            {
                                var couriers = s_bl.Courier.GetCouriers(managerId);
                                foreach (var c in couriers)
                                    Console.WriteLine(c);
                            }
                            else
                            {
                                Console.WriteLine("Login as manager to list all couriers.");
                            }
                            break;


                        case "3":
                            if (LoggedInAsManager == true)
                            {
                                Console.Write("Enter courier ID: ");
                                if (!int.TryParse(Console.ReadLine(), out int cid))
                                {
                                    Console.WriteLine("Invalid ID.");
                                    break;
                                }
                                var courier = s_bl.Courier.GetCourier(managerId, cid);
                                Console.WriteLine(courier);
                            }
                            else Console.WriteLine("Login as manager to get courier by ID.");
                            break;

                        case "4":
                            if (LoggedInAsManager == true)
                                AddDemoCourier(managerId);
                            else Console.WriteLine("Login as manager to add demo courier.");
                            break;

                        case "5":
                           if (LoggedInAsManager == true)
                            {
                                Console.Write("Enter courier ID to toggle active: ");
                                if (!int.TryParse(Console.ReadLine(), out int upId))
                                {
                                    Console.WriteLine("Invalid ID.");
                                    break;
                                }
                                var c2 = s_bl.Courier.GetCourier(managerId, upId);
                                c2.IsActive = !c2.IsActive;
                                s_bl.Courier.UpdateCourier(managerId, c2);
                                Console.WriteLine("Courier updated (active flag toggled).");
                            }
                           else Console.WriteLine("Login as manager to toggle courier active status.");

                            break;

                        case "6":
                            if (LoggedInAsManager == true)
                            {
                                Console.Write("Enter courier ID to delete: ");
                                if (!int.TryParse(Console.ReadLine(), out int delId))
                                {
                                    Console.WriteLine("Invalid ID.");
                                    break;
                                }
                                s_bl.Courier.DeleteCourier(managerId, delId);
                                Console.WriteLine("Courier deleted.");
                            }
                            else Console.WriteLine("Login as manager to delete courier.");
                            break;

                        case "0":
                            back = true;
                            break;

                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error in Courier menu: {ex.Message}");
                    if (ex.InnerException != null)
                        Console.WriteLine($"Inner: {ex.InnerException.Message}");
                    Console.ResetColor();
                }
            }
        }

        private static void CourierLogin(ref bool LoggedInAsManager)
        {
            Console.Write("Enter ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            Console.Write("Enter password (or press Enter to skip): ");
            string? password = Console.ReadLine();

            string role = s_bl.Courier.Login(id, string.IsNullOrWhiteSpace(password) ? null : password);
            Console.WriteLine($"Login successful. Role: {role}");
            if(role == "Manager")
            {
                LoggedInAsManager = true;
            }
        }

        private static void AddDemoCourier(int managerId)
        {
            Console.Write("Enter new courier ID: ");
            if (!int.TryParse(Console.ReadLine(), out int newId))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            var demoCourier = new Courier
            {
                Id = newId,
                Name = "Demo Courier",
                PhoneNumber = "0500000000",
                Email = "demo@courier.com",
                Password = "1234",
                IsActive = true,
                MaxDistance = 15,
                TransportType = TransportType.Motorcycle,
                StartTime = DateTime.Now
            };

            s_bl.Courier.AddCourier(managerId, demoCourier);
            Console.WriteLine("Demo courier added.");
        }

        // ---------------------------- ORDER MENU ----------------------------

        private static void OrderMenu()
        {
            bool back = false;
            int managerId = s_bl.Admin.GetConfig().BossId;
            bool LoggedInAsManager = false;

            while (!back)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("=== Order Menu ===");
                Console.ResetColor();
                Console.WriteLine("1. Add demo order");
                Console.WriteLine("2. Add order (manual input)");
                Console.WriteLine("3. List all orders (manager)");
                Console.WriteLine("4. Assign order to courier");
                Console.WriteLine("5. Complete delivery for order");
                Console.WriteLine("6. Cancel order");
                Console.WriteLine("7. Show open orders for courier");
                Console.WriteLine("8. Show closed deliveries for courier");
                Console.WriteLine("0. Back");
                Console.Write("Choose option: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddDemoOrder(managerId);
                            break;

                        case "2":
                            AddOrderManual(managerId);
                            break;

                        case "3":
                            var orders = s_bl.Order.GetOrders(managerId);
                            foreach (var o in orders)
                                Console.WriteLine(o);
                            break;

                        case "4":
                            AssignOrderToCourier(managerId);
                            break;

                        case "5":
                            CompleteOrder(managerId);
                            break;

                        case "6":
                            CancelOrder(managerId);
                            break;

                        case "7":
                            ShowOpenOrdersForCourier(managerId);
                            break;

                        case "8":
                            ShowClosedDeliveriesForCourier(managerId);
                            break;

                        case "0":
                            back = true;
                            break;

                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                        
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error in Order menu: {ex.Message}");
                    if (ex.InnerException != null)
                        Console.WriteLine($"Inner: {ex.InnerException.Message}");
                    Console.ResetColor();
                }
            }
        }

        private static void AddDemoOrder(int managerId)
        {
            var order = new Order
            {
                BurgerOrderType = BurgerOrderType.doublePatty,
                Description = "Demo burger",
                DeliveryAddress = "Demo Address 1",
                Latitude = 32.08,
                Longitude = 34.78,
                CustomerName = "Demo Customer",
                CustomerPhone = "0501234567",
                WeightOfDelivery = 0.5
            };

            s_bl.Order.AddOrder(managerId, order);
            Console.WriteLine("Demo order added.");
        }

        private static void AddOrderManual(int managerId)
        {
            var order = new Order();

            Console.Write("Customer name: ");
            order.CustomerName = Console.ReadLine() ?? "";

            Console.Write("Customer phone: ");
            order.CustomerPhone = Console.ReadLine() ?? "";

            Console.Write("Delivery address: ");
            order.DeliveryAddress = Console.ReadLine() ?? "";

            Console.Write("Latitude (double): ");
            if (!double.TryParse(Console.ReadLine(), out double lat))
            {
                Console.WriteLine("Invalid latitude.");
                return;
            }
            order.Latitude = lat;

            Console.Write("Longitude (double): ");
            if (!double.TryParse(Console.ReadLine(), out double lon))
            {
                Console.WriteLine("Invalid longitude.");
                return;
            }
            order.Longitude = lon;

            Console.Write("Weight (double kg): ");
            if (!double.TryParse(Console.ReadLine(), out double w))
            {
                Console.WriteLine("Invalid weight.");
                return;
            }
            order.WeightOfDelivery = w;

            Console.WriteLine("Burger type: 1=single, 2=double, 3=Fries");
            string? bt = Console.ReadLine();
            order.BurgerOrderType = bt switch
            {
                "1" => BurgerOrderType.singlePatty,
                "2" => BurgerOrderType.doublePatty,
                "3" => BurgerOrderType.Fries,
                _ => BurgerOrderType.singlePatty
            };

            Console.Write("Description: ");
            order.Description = Console.ReadLine() ?? "";

            try
            {
                s_bl.Order.AddOrder(managerId, order);
                Console.WriteLine($"Order added successfully. ID: {order.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to add order: {ex.Message}");
            }
            Console.WriteLine("Order added.");
        }

        private static void AssignOrderToCourier(int managerId)
        {
            Console.Write("Courier ID: ");
            if (!int.TryParse(Console.ReadLine(), out int cid))
            {
                Console.WriteLine("Invalid courier ID.");
                return;
            }

            Console.Write("Order ID: ");
            if (!int.TryParse(Console.ReadLine(), out int oid))
            {
                Console.WriteLine("Invalid order ID.");
                return;
            }

            s_bl.Order.AssignOrderToCourier(managerId, cid, oid);
            Console.WriteLine("Order assigned to courier.");
        }

        private static void CompleteOrder(int managerId)
        {
            Console.Write("Courier ID: ");
            if (!int.TryParse(Console.ReadLine(), out int cid))
            {
                Console.WriteLine("Invalid courier ID.");
                return;
            }

            Console.Write("Delivery ID: ");
            if (!int.TryParse(Console.ReadLine(), out int did))
            {
                Console.WriteLine("Invalid delivery ID.");
                return;
            }

            s_bl.Order.CompleteOrder(managerId, cid, did,OrderStatus.Delivered);
            Console.WriteLine("Order completed (delivery finished).");
        }

        private static void CancelOrder(int managerId)
        {
            Console.Write("Order ID to cancel: ");
            if (!int.TryParse(Console.ReadLine(), out int oid))
            {
                Console.WriteLine("Invalid order ID.");
                return;
            }

            s_bl.Order.CancelOrder(managerId, oid);
            Console.WriteLine("Order canceled.");
        }

        private static void ShowOpenOrdersForCourier(int managerId)
        {
            Console.Write("Courier ID: ");
            if (!int.TryParse(Console.ReadLine(), out int cid))
            {
                Console.WriteLine("Invalid courier ID.");
                return;
            }

            var listTask1 = s_bl.Order.GetOpenOrders(managerId, cid);

            var list1 = listTask1 is Task<IEnumerable<OpenOrderInList>> task
                ? task.GetAwaiter().GetResult()
                : (IEnumerable<OpenOrderInList>)listTask1;
            foreach (var o in list1)
                Console.WriteLine(o);
        }

        private static void ShowClosedDeliveriesForCourier(int managerId)
        {
            Console.Write("Courier ID: ");
            if (!int.TryParse(Console.ReadLine(), out int cid))
            {
                Console.WriteLine("Invalid courier ID.");
                return;
            }

            var listTask = s_bl.Order.GetClosedDeliveries(managerId, cid);
    var list = listTask is Task<IEnumerable<ClosedDeliveryInList>> task
        ? task.GetAwaiter().GetResult()
        : (IEnumerable<ClosedDeliveryInList>)listTask;

    foreach (var d in list)
        Console.WriteLine(d);
        }

        // ---------------------------- DEMO SCENARIO ----------------------------

        /// <summary>
        /// מצב הדגמה אוטומטי – מריץ כמה פעולות לדוגמה על כל הישויות.
        /// </summary>
        private static void DemoScenario()
        {
            Console.WriteLine("=== Demo Scenario ===");
            Console.WriteLine("1. Initialize DB with demo data");
            Console.WriteLine("2. Show couriers and orders");
            Console.WriteLine("3. Assign first order to first courier (if exist)");
            Console.WriteLine("0. Back");
            Console.Write("Choose: ");
            string? choice = Console.ReadLine();
            Console.WriteLine();

            int managerId = s_bl.Admin.GetConfig().BossId;

            try
            {
                switch (choice)
                {
                    case "1":
                        s_bl.Admin.InitializeDB();
                        Console.WriteLine("DB initialized.");
                        break;

                    case "2":
                        Console.WriteLine("Couriers:");
                        var couriers = s_bl.Courier.GetCouriers(managerId);
                        foreach (var c in couriers)
                            Console.WriteLine(c);

                        Console.WriteLine("\nOrders:");
                        var orders = s_bl.Order.GetOrders(managerId);
                        foreach (var o in orders)
                            Console.WriteLine(o);
                        break;

                    case "3":
                        var allCouriers = s_bl.Courier.GetCouriers(managerId);
                        var allOrders = s_bl.Order.GetOrders(managerId);

                        var firstCourier = default(CourierInList);
                        var firstOrder = default(OrderInList);

                        foreach (var c in allCouriers)
                        {
                            firstCourier = c;
                            break;
                        }

                        foreach (var o in allOrders)
                        {
                            firstOrder = o;
                            break;
                        }

                        if (firstCourier == null || firstOrder == null)
                        {
                            Console.WriteLine("Not enough data (need at least one courier and one order).");
                            break;
                        }

                        s_bl.Order.AssignOrderToCourier(managerId, firstCourier.Id, firstOrder.OrderId);
                        Console.WriteLine($"Assigned order {firstOrder.OrderId} to courier {firstCourier.Id}.");
                        break;

                    case "0":
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error in Demo scenario: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"Inner: {ex.InnerException.Message}");
                Console.ResetColor();
            }
        }
    }
}
