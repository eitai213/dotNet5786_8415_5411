using System;
using Dal;
using DalApi;
using DO;

namespace DalTest;

internal static class Program
{
    // DAL handles (Stage 1)
    private static ICourier? s_couriers = new CourierImplementation();
    private static IOrder? s_orders = new OrderImplementation();
    private static IDelivery? s_deliveries = new DeliveryImplementation();
    private static IConfig? s_config = new ConfigImplementation();

    private enum CrudMenu { Back = 0, Create = 1, Read = 2, ReadAll = 3, Update = 4, Delete = 5, DeleteAll = 6 }

    public static void Main()
    {
        while (true)
        {
            try
            {
                var choice = AskMainMenu();
                switch (choice)
                {
                    case MainOptions.Exit:
                        return;

                    case MainOptions.Coureir:
                        CrudLoopCourier();
                        break;

                    case MainOptions.Order:
                        CrudLoopOrder();
                        break;

                    case MainOptions.Delivery:
                        CrudLoopDelivery();
                        break;

                    case MainOptions.DoInitialization:
                        Initialization.Do(s_orders!, s_couriers!, s_deliveries!, s_config!);
                        Console.WriteLine("Initialization done.");
                        break;

                    case MainOptions.ShowDataSource:
                        PrintAll();
                        break;

                    case MainOptions.Config:
                        ConfigLoop();
                        break;

                    case MainOptions.ResetAll:
                        ResetAll();
                        Console.WriteLine("Lists and configuration were reset.");
                        break;

                    default:
                        Console.WriteLine("Unknown option.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
        }
    }

    private static MainOptions AskMainMenu()
    {
        Console.WriteLine("\n=== MAIN MENU ===");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Couriers");
        Console.WriteLine("2. Orders");
        Console.WriteLine("3. Deliveries");
        Console.WriteLine("4. Initialize data");
        Console.WriteLine("5. Print all data");
        Console.WriteLine("6. Configuration");
        Console.WriteLine("7. Reset all");
        Console.Write("Pick: ");
        _ = int.TryParse(Console.ReadLine(), out int ans);
        return Enum.IsDefined(typeof(MainOptions), ans) ? (MainOptions)ans : MainOptions.Exit;
    }

    private static CrudMenu AskCrudMenu(string entityName)
    {
        Console.WriteLine($"\n=== {entityName} MENU ===");
        Console.WriteLine("0. Back");
        Console.WriteLine("1. Create");
        Console.WriteLine("2. Read");
        Console.WriteLine("3. ReadAll");
        Console.WriteLine("4. Update");
        Console.WriteLine("5. Delete");
        Console.WriteLine("6. DeleteAll");
        Console.Write("Pick: ");
        _ = int.TryParse(Console.ReadLine(), out int ans);
        return Enum.IsDefined(typeof(CrudMenu), ans) ? (CrudMenu)ans : CrudMenu.Back;
    }

    // ==================== Couriers ====================
    private static void CrudLoopCourier()
    {
        while (true)
        {
            var op = AskCrudMenu("Courier");
            if (op == CrudMenu.Back) return;
            switch (op)
            {
                case CrudMenu.Create:
                    {
                        var c = InputCourier();
                        s_couriers!.Create(c);
                        Console.WriteLine("Created.");
                        break;
                    }
                case CrudMenu.Read:
                    {
                        // Couriers - Read
                        int id = AskInt("Courier Id: ");
                        var c = s_couriers!.Read(id);
                        Console.WriteLine(c is null ? "Not found." : c);
                        break;
                    }
                case CrudMenu.ReadAll:
                    {
                        foreach (var c in s_couriers!.ReadAll()) Console.WriteLine(c);
                        break;
                    }
                case CrudMenu.Update:
                    {
                        int id = AskInt("Existing Courier Id to update: ");
                        var old = s_couriers!.Read(id) ?? throw new Exception($"Courier {id} not found");
                        Console.WriteLine("Current: " + old);

                        Console.Write("Name (empty=keep): ");
                        string? name = Console.ReadLine();

                        Console.Write("Phone (empty=keep): ");
                        string? phone = Console.ReadLine();

                        Console.Write("Email (empty=keep): ");
                        string? email = Console.ReadLine();

                        Console.Write("Password (empty=keep): ");
                        string? pwd = Console.ReadLine();

                        bool isActive = AskBoolOrKeep("IsActive (true/false, empty=keep): ", old.IsActive);

                        double? maxDist = AskNullableDouble("MaximumDistanceToDelivery (empty=keep/null=blank): ", keep: old.MaximumDistanceToDelivery);

                        Console.Write("TransportType (0=Foot,1=Bicycle,2=Motorcycle,3=Car, empty=keep): ");
                        string? t = Console.ReadLine();
                        TransportType? tt = string.IsNullOrWhiteSpace(t) ? null : (TransportType)int.Parse(t);

                        Console.Write("StartTimeOfWork (yyyy-MM-dd HH:mm, empty=keep): ");
                        string? st = Console.ReadLine();
                        DateTime? startTime = string.IsNullOrWhiteSpace(st) ? null : DateTime.Parse(st);

                        var updated = new Courier(
                            id: old.Id,
                            name: string.IsNullOrWhiteSpace(name) ? old.Name : name!,
                            phone: string.IsNullOrWhiteSpace(phone) ? old.PhoneNumber : phone!,
                            email: string.IsNullOrWhiteSpace(email) ? old.Email : email!,
                            password: string.IsNullOrWhiteSpace(pwd) ? old.Password : pwd!,
                            isActive: isActive,
                            maxDistance: maxDist,
                            startTime: startTime ?? old.StartTimeOfWork,
                            OrderTypeVehcile: tt ?? old.OrderType
                        );

                        s_couriers!.Update(updated);
                        Console.WriteLine("Updated.");
                        break;
                    }
                case CrudMenu.Delete:
                    {
                        s_couriers!.Delete(AskInt("Courier Id to delete: "));
                        Console.WriteLine("Deleted.");
                        break;
                    }
                case CrudMenu.DeleteAll:
                    {
                        s_couriers!.DeleteAll();
                        Console.WriteLine("All couriers deleted.");
                        break;
                    }
            }
        }
    }

    // ==================== Orders ====================
    private static void CrudLoopOrder()
    {
        while (true)
        {
            var op = AskCrudMenu("Order");
            if (op == CrudMenu.Back) return;
            switch (op)
            {
                case CrudMenu.Create:
                    {
                        var o = InputOrder();
                        s_orders!.Create(o);
                        Console.WriteLine("Created.");
                        break;
                    }
                case CrudMenu.Read:
                    {
                        // Orders - Read
                        int id = AskInt("Order Id: ");
                        var o = s_orders!.Read(id);
                        Console.WriteLine(o is null ? "Not found." : o);
                        break;
                    }
                case CrudMenu.ReadAll:
                    {
                        foreach (var o in s_orders!.ReadAll()) Console.WriteLine(o);
                        break;
                    }
                case CrudMenu.Update:
                    {
                        int id = AskInt("Existing Order Id to update: ");
                        var old = s_orders!.Read(id) ?? throw new Exception($"Order {id} not found");
                        Console.WriteLine("Current: " + old);

                        Console.Write("OrderVerbalDscription (empty=keep/null=blank): ");
                        string? descRaw = Console.ReadLine();
                        string? desc = descRaw == "" ? old.OrderVerbalDscription
                                     : string.IsNullOrWhiteSpace(descRaw) ? null : descRaw;

                        Console.Write("address (empty=keep): ");
                        string? addr = Console.ReadLine();

                        double? lat = AskNullableDouble("Latitude (empty=keep): ", old.Latitude);
                        double? lon = AskNullableDouble("Longitude (empty=keep): ", old.Longitude);

                        Console.Write("OrdererFullName (empty=keep): ");
                        string? fullName = Console.ReadLine();

                        Console.Write("OrdererPhoneNumber (empty=keep): ");
                        string? phone = Console.ReadLine();

                        double? weight = AskNullableDouble("OrderWeight (empty=keep/null=blank): ", old.OrderWeight);

                        Console.Write("OrderTimeStart (yyyy-MM-dd HH:mm, empty=keep): ");
                        string? ots = Console.ReadLine();
                        DateTime? start = string.IsNullOrWhiteSpace(ots) ? null : DateTime.Parse(ots);

                        Console.Write("OrderType (0=Fries,1=singlePatty,2=doublePatty, empty=keep): ");
                        string? typ = Console.ReadLine();
                        BurgerOrderType? ot = string.IsNullOrWhiteSpace(typ) ? null : (BurgerOrderType)int.Parse(typ);

                        var updated = new Order(
                            id: old.Id,
                            orderType: ot ?? old.OrderType,
                            orderVerbalDscription: desc,
                            address: string.IsNullOrWhiteSpace(addr) ? old.address : addr!,
                            latitude: lat ?? old.Latitude,
                            longitude: lon ?? old.Longitude,
                            ordererFullName: string.IsNullOrWhiteSpace(fullName) ? old.OrdererFullName : fullName!,
                            ordererPhoneNumber: string.IsNullOrWhiteSpace(phone) ? old.OrdererPhoneNumber : phone!,
                            orderWeight: weight,
                            orderTimeStart: start ?? old.OrderTimeStart
                        );

                        s_orders!.Update(updated);
                        Console.WriteLine("Updated.");
                        break;
                    }
                case CrudMenu.Delete:
                    {
                        s_orders!.Delete(AskInt("Order Id to delete: "));
                        Console.WriteLine("Deleted.");
                        break;
                    }
                case CrudMenu.DeleteAll:
                    {
                        s_orders!.DeleteAll();
                        Console.WriteLine("All orders deleted.");
                        break;
                    }
            }
        }
    }

    // ==================== Deliveries ====================
    private static void CrudLoopDelivery()
    {
        while (true)
        {
            var op = AskCrudMenu("Delivery");
            if (op == CrudMenu.Back) return;
            switch (op)
            {
                case CrudMenu.Create:
                    {
                        var d = InputDelivery();
                        s_deliveries!.Create(d);
                        Console.WriteLine("Created.");
                        break;
                    }
                case CrudMenu.Read:
                    {
                        // Deliveries - Read
                        int id = AskInt("Delivery Id: ");
                        var d = s_deliveries!.Read(id);
                        Console.WriteLine(d is null ? "Not found." : d);
                        break;
                    }
                case CrudMenu.ReadAll:
                    {
                        foreach (var d in s_deliveries!.ReadAll()) Console.WriteLine(d);
                        break;
                    }
                case CrudMenu.Update:
                    {
                        int id = AskInt("Existing Delivery Id to update: ");
                        var old = s_deliveries!.Read(id) ?? throw new Exception($"Delivery {id} not found");
                        Console.WriteLine("Current: " + old);

                        int? oid = AskNullableInt("OrderId (empty=keep): ");
                        int? cid = AskNullableInt("CourierId (empty=keep): ");

                        Console.Write("DeliveryType (0=City,1=Intercity,2=Express, empty=keep): ");
                        string? dt = Console.ReadLine();
                        Enum? delType = null;
                        if (!string.IsNullOrWhiteSpace(dt))
                        {
                            // cast specific enum to System.Enum, because DO.Delivery stores Enum
                            delType = (Enum)(object)(DeliveryType)int.Parse(dt);
                        }

                        Console.Write("DeliveryStartTime (yyyy-MM-dd HH:mm, empty=keep): ");
                        string? dst = Console.ReadLine();
                        DateTime? start = string.IsNullOrWhiteSpace(dst) ? null : DateTime.Parse(dst);

                        double? actualDist = AskNullableDouble("ActualDistance (empty=keep/null=blank): ", old.ActualDistance);

                        Console.Write("FinalState (0=Open,1=Close,2=BeingHandlend, empty=keep): ");
                        string? fs = Console.ReadLine();
                        Enum? finalState = null;
                        if (!string.IsNullOrWhiteSpace(fs))
                        {
                            finalState = (Enum)(object)(FinalDeliveryState)int.Parse(fs);
                        }

                        Console.Write("DeliveryEndTime (yyyy-MM-dd HH:mm, empty=keep): ");
                        string? det = Console.ReadLine();
                        DateTime? end = string.IsNullOrWhiteSpace(det) ? null : DateTime.Parse(det);

                        var updated = new Delivery(
                            id: old.Id,
                            orderId: oid ?? old.OrderId,
                            courierId: cid ?? old.CourierId,
                            deliveryType: delType ?? old.DeliveryType,
                            deliveryStartTime: start ?? old.DeliveryStartTime,
                            actualDistance: actualDist,
                            deliveryFinalState: finalState ?? old.DeliveryFinalState,
                            deliveryEndTime: end ?? old.DeliveryEndTime
                        );

                        s_deliveries!.Update(updated);
                        Console.WriteLine("Updated.");
                        break;
                    }
                case CrudMenu.Delete:
                    {
                        s_deliveries!.Delete(AskInt("Delivery Id to delete: "));
                        Console.WriteLine("Deleted.");
                        break;
                    }
                case CrudMenu.DeleteAll:
                    {
                        s_deliveries!.DeleteAll();
                        Console.WriteLine("All deliveries deleted.");
                        break;
                    }
            }
        }
    }

    // ==================== Config menu ====================
    private static void ConfigLoop()
    {
        while (true)
        {
            Console.WriteLine("\n=== CONFIG MENU ===");
            Console.WriteLine("0. Back");
            Console.WriteLine("1. Show Clock");
            Console.WriteLine("2. Advance clock +1 minute");
            Console.WriteLine("3. Advance clock +1 hour");
            Console.WriteLine("4. Reset configuration");
            Console.Write("Pick: ");
            _ = int.TryParse(Console.ReadLine(), out int ans);
            if (ans == 0) return;

            switch (ans)
            {
                case 1:
                    Console.WriteLine(s_config!.Clock);
                    break;
                case 2:
                    s_config!.Clock = s_config.Clock.AddMinutes(1);
                    Console.WriteLine($"Clock: {s_config.Clock}");
                    break;
                case 3:
                    s_config!.Clock = s_config.Clock.AddHours(1);
                    Console.WriteLine($"Clock: {s_config.Clock}");
                    break;
                case 4:
                    s_config!.Reset();
                    Console.WriteLine("Config reset.");
                    break;
                default:
                    Console.WriteLine("Unknown option.");
                    break;
            }
        }
    }

    // ==================== Helpers ====================
    private static void PrintAll()
    {
        Console.WriteLine("\n--- Couriers ---");
        foreach (var c in s_couriers!.ReadAll()) Console.WriteLine(c);
        Console.WriteLine("\n--- Orders ---");
        foreach (var o in s_orders!.ReadAll()) Console.WriteLine(o);
        Console.WriteLine("\n--- Deliveries ---");
        foreach (var d in s_deliveries!.ReadAll()) Console.WriteLine(d);
    }

    private static void ResetAll()
    {
        s_couriers!.DeleteAll();
        s_orders!.DeleteAll();
        s_deliveries!.DeleteAll();
        s_config!.Reset();
    }

    private static int AskInt(string prompt)
    {
        Console.Write(prompt);
        if (!int.TryParse(Console.ReadLine(), out int v)) throw new FormatException("Invalid integer input.");
        return v;
    }

    private static int? AskNullableInt(string prompt)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(s)) return null;
        if (!int.TryParse(s, out int v)) throw new FormatException("Invalid integer input.");
        return v;
    }

    private static bool AskBoolOrKeep(string prompt, bool keep)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(s)) return keep;
        if (!bool.TryParse(s, out bool v)) throw new FormatException("Invalid bool input.");
        return v;
    }

    private static double? AskNullableDouble(string prompt, double? keep = null)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(s)) return keep;
        if (!double.TryParse(s, out double v)) throw new FormatException("Invalid double input.");
        return v;
    }

    private static DateTime AskDateTime(string prompt)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (!DateTime.TryParse(s, out var dt)) throw new FormatException("Invalid date/time input.");
        return dt;
    }

    // -------- Entity inputs --------
    private static Courier InputCourier()
    {
        int id = AskInt("Id (natural key): ");
        Console.Write("Name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("PhoneNumber: ");
        string phone = Console.ReadLine() ?? "";
        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";
        Console.Write("Password: ");
        string password = Console.ReadLine() ?? "";
        bool isActive = AskBoolOrKeep("IsActive (true/false): ", true);
        double? maxDist = AskNullableDouble("MaximumDistanceToDelivery (empty for null): ");
        Console.Write("TransportType (0=Foot,1=Bicycle,2=Motorcycle,3=Car): ");
        var t = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("StartTimeOfWork (yyyy-MM-dd HH:mm): ");
        DateTime st = AskDateTime("");
        return new Courier(id, name, phone, email, password, isActive, maxDist, st, (TransportType)t);
    }

    private static Order InputOrder()
    {
        Console.Write("OrderType (0=Fries,1=singlePatty,2=doublePatty): ");
        var t = (BurgerOrderType)int.Parse(Console.ReadLine() ?? "0");

        Console.Write("OrderVerbalDscription (empty for null): ");
        string? descRaw = Console.ReadLine();
        string? desc = string.IsNullOrWhiteSpace(descRaw) ? null : descRaw;

        Console.Write("address: ");
        string address = Console.ReadLine() ?? "";

        double lat = double.Parse(Console.ReadLine() ?? "0", System.Globalization.CultureInfo.InvariantCulture);
        Console.Write("Latitude: ");
        lat = double.TryParse(Console.ReadLine(), out var latParsed) ? latParsed : 0;

        Console.Write("Longitude: ");
        double lon = double.TryParse(Console.ReadLine(), out var lonParsed) ? lonParsed : 0;

        Console.Write("OrdererFullName: ");
        string full = Console.ReadLine() ?? "";

        Console.Write("OrdererPhoneNumber: ");
        string phone = Console.ReadLine() ?? "0000000000";

        double? weight = AskNullableDouble("OrderWeight (empty for null): ");

        Console.Write("OrderTimeStart (yyyy-MM-dd HH:mm): ");
        DateTime start = AskDateTime("");

        // Id is auto (via Config.NextOrderId) in your DAL implementation
        return new Order(0, t, desc, address, lat, lon, full, phone, weight, start);
    }

    private static Delivery InputDelivery()
    {
        Console.Write("Id (0 if auto): ");
        int id = AskInt("");
        Console.Write("OrderId: ");
        int oid = AskInt("");
        Console.Write("CourierId: ");
        int cid = AskInt("");

        Console.Write("DeliveryType (0=City,1=Intercity,2=Express): ");
        var dt = (DeliveryType)int.Parse(Console.ReadLine() ?? "0");
        Enum deliveryType = (Enum)(object)dt; // because DO.Delivery stores System.Enum

        Console.Write("DeliveryStartTime (yyyy-MM-dd HH:mm, empty=now): ");
        string? s = Console.ReadLine();
        DateTime? start = string.IsNullOrWhiteSpace(s) ? null : DateTime.Parse(s);

        double? actual = AskNullableDouble("ActualDistance (empty for null): ");

        Console.Write("FinalState (0=Open,1=Close,2=BeingHandlend, empty=null): ");
        string? fs = Console.ReadLine();
        Enum? final = string.IsNullOrWhiteSpace(fs) ? null : (Enum)(object)(FinalDeliveryState)int.Parse(fs);

        Console.Write("DeliveryEndTime (yyyy-MM-dd HH:mm, empty=now): ");
        string? e = Console.ReadLine();
        DateTime? end = string.IsNullOrWhiteSpace(e) ? null : DateTime.Parse(e);

        return new Delivery(id, oid, cid, deliveryType, start, actual, final, end);
    }
}
