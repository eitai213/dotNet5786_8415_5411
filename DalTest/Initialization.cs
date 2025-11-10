using DalApi;
using DO;
using System;
using System.Collections.Generic;
public static class Initialization
{


    private static readonly Random s_rand = new();
    private static IOrder? s_dalOrder;
    private static ICourier? s_dalCourier;
    private static IDelivery? s_dalDelivery;
    private static IConfig? s_dalConfig;

    private static void createOrders()
    {
        string[] OrdererFullNames = new string[] { "Christopher Lee", "Amanda Harris", "Matthew Clark", "Ashley Lewis", "Jason Robinson", "Melissa Walker", "Kevin Young", "Stephanie Allen", "Brian King", "Nicole Wright", "Mark Scott", "Heather Green", "Paul Adams", "Tiffany Baker", "Steven Nelson", "Kimberly Carter", "Andrew Mitchell", "Amy Perez", "Ryan Roberts", "Angela Turner", "Daniel Hall", "Michelle White", "Anthony Thompson", "Laura Garcia", "Joshua Martinez", "Sarah Davis", "Jose Miller", "Karen Rodriguez", "Scott Hernandez", "Cynthia Lopez", "Eric Gonzalez", "Nancy Perez", "Stephen Sanchez", "Donna Ramirez", "Gregory Flores", "Brenda Gomez", "Justin Diaz", "Pamela Reyes", "Patrick Morales", "Sandra Jimenez", "Brandon Torres", "Debra Cruz", "Gary Ortiz", "Sharon Mendoza", "Samuel Castillo", "Ruth Vargas", "Edward Ruiz", "Maria Gutierrez", "Jeffrey Chavez", "Rebecca Alvarez" };
        string[] OrdererEmails = new string[] { "christopher.lee@example.com", "amanda.harris@example.com", "matthew.clark@example.com", "ashley.lewis@example.com", "jason.robinson@example.com", "melissa.walker@example.com", "kevin.young@example.com", "stephanie.allen@example.com", "brian.king@example.com", "nicole.wright@example.com", "mark.scott@example.com", "heather.green@example.com", "paul.adams@example.com", "tiffany.baker@example.com", "steven.nelson@example.com", "kimberly.carter@example.com", "andrew.mitchell@example.com", "amy.perez@example.com", "ryan.roberts@example.com", "angela.turner@example.com", "daniel.hall@example.com", "michelle.white@example.com", "anthony.thompson@example.com", "laura.garcia@example.com", "joshua.martinez@example.com", "sarah.davis@example.com", "jose.miller@example.com", "karen.rodriguez@example.com", "scott.hernandez@example.com", "cynthia.lopez@example.com", "eric.gonzalez@example.com", "nancy.perez@example.com", "stephen.sanchez@example.com", "donna.ramirez@example.com", "gregory.flores@example.com", "brenda.gomez@example.com", "justin.diaz@example.com", "pamela.reyes@example.com", "patrick.morales@example.com", "sandra.jimenez@example.com", "brandon.torres@example.com", "debra.cruz@example.com", "gary.ortiz@example.com", "sharon.mendoza@example.com", "samuel.castillo@example.com", "ruth.vargas@example.com", "edward.ruiz@example.com", "maria.gutierrez@example.com", "jeffrey.chavez@example.com", "rebecca.alvarez@example.com" };
        string[] OrdererPhoneNumbers = new string[] { "0508215673", "0524491038", "0546752291", "0583198450", "0537720914", "0506338175", "0529940521", "0548126703", "0585562398", "0534017642", "0502189367", "0527395018", "0546112984", "0587843026", "0539651120", "0OriginalPhoneNumbers0", "0504783359", "0526027814", "0544590376", "0586241953", "0538805647", "0506097918", "0543444921", "0553934447", "0544886183", "0588103390", "0538614620", "0551831445", "0507156292", "0587128468", "0557680201", "0526620422", "0506020169", "0589996938", "0534491085", "0Storage35", "0542695801", "0545851820", "0556153019", "0586639200", "0555023118", "0535940795", "0552107699", "0524555886", "0525588916", "0524387429", "0525163339", "0501446948", "0508209681", "0556248636", "0531166964", "0543050980" };
        string[] burgerDescriptions = new string[] { "Double cheese, extra bacon", "Just ketchup and pickles", "Everything on it, no onions", "Classic burger, plain and dry", "Lettuce, tomato, and mayo only", "Spicy with jalapeños and hot sauce", "BBQ sauce, bacon, and an onion ring", "Mushroom and Swiss, well done", "No cheese, add a fried egg", "Extra pickles, extra mayo", "Vegan patty, no cheese, all the veggies", "Just the patty and the bun", "Triple patty, extra cheese", "Blue cheese and caramelized onions", "No tomato, add extra lettuce", "Ketchup, mustard, and extra onions", "Guacamole and Swiss cheese", "Plain, just meat and cheese", "All sauces on the side", "No bun, lettuce wrap please", "Extra ketchup, no mustard", "Medium rare, American cheese", "Well done, cheddar, no pink", "Bacon, avocado, and ranch dressing", "Only mustard and relish", "No pickles, extra tomato", "Pesto and provolone cheese", "Onion rings inside, extra BBQ", "Spicy mayo and pepper jack cheese", "Just cheese, nothing else", "Double patty, no bun", "Lettuce, onion, pickle, no sauce", "Buffalo sauce and blue cheese dressing", "Pineapple and teriyaki sauce", "Just bacon, lots of it", "No meat, just the bun and veggies", "Tomatoes, onions, and lots of pepper", "Fries inside the burger", "Ranch and bacon, no vegetables", "Only lettuce and cheese", "Extra rare, just sear it", "Mayo and mustard mix", "Swiss cheese, hold the mushrooms", "Double onion, raw and grilled", "No sauces, just salt and pepper", "A1 sauce and crispy onions", "American cheese, ketchup only", "Gluten-free bun, no dairy", "All the veggies, extra hot peppers", "Garlic aioli and grilled onions" };
        double[] latitudes = new double[] { 31.776934, 31.771685, 31.791462, 31.750563, 31.752863, 31.771604, 31.759744, 31.760566, 31.753138, 31.776062, 31.770572, 31.771511, 31.766704, 31.772587, 31.773281, 31.798213, 31.793744, 31.753497, 31.767726, 31.754952 };
        double[] longitudes = new double[] { 35.222387, 35.207439, 35.229699, 35.200709, 35.215046, 35.247347, 35.194051, 35.220128, 35.194111, 35.233993, 35.235854, 35.222032, 35.201899, 35.200827, 35.195662, 35.183442, 35.188953, 35.245576, 35.21338, 35.226102 };
        string[] jerusalemAddresses = new string[] { "15 Jaffa Road, Jerusalem", "4 King George Street, Jerusalem", "22 Ben Yehuda Street, Jerusalem", "7 Agrippas Street, Jerusalem", "10 King David Street, Jerusalem", "45 Derech Hebron, Jerusalem", "30 Emek Refaim, German Colony, Jerusalem", "12 Nablus Road, Jerusalem", "8 Salah ad-Din Street, Jerusalem", "5 Mount Zion, Jerusalem", "28 Hanevi'im Street, Musrara, Jerusalem", "14 Bezalel Street, Jerusalem", "9 Ussishkin Street, Rehavia, Jerusalem", "41 Azza Street, Rehavia, Jerusalem", "18 Ramban Street, Rehavia, Jerusalem", "2 Keren Hayesod Street, Jerusalem", "33 Shivtei Israel Street, Jerusalem", "50 Shmuel HaNavi Street, Jerusalem", "11 Bar Ilan Street, Jerusalem", "25 Derech Beit Lechem, Baka, Jerusalem", "6 HaPalmach Street, Katamon, Jerusalem", "19 Keren Hayesod Street, Jerusalem", "34 Ben Yehuda Street, Jerusalem", "77 Jaffa Road, Jerusalem", "2 King George Street, Jerusalem", "16 Agrippas Street, Nachlaot, Jerusalem", "55 King David Street, Jerusalem", "88 Derech Hebron, Talpiot, Jerusalem", "12 Emek Refaim, German Colony, Jerusalem", "21 Salah ad-Din Street, Jerusalem", "40 Hanevi'im Street, Jerusalem", "3 Bezalel Street, Jerusalem", "27 Ussishkin Street, Jerusalem", "58 Azza Street, Rehavia, Jerusalem", "6 Ramban Street, Jerusalem", "70 Shmuel HaNavi Street, Geula, Jerusalem", "22 Bar Ilan Street, Jerusalem", "48 Derech Beit Lechem, Baka, Jerusalem", "11 HaPalmach Street, Katamon, Jerusalem", "31 King George Street, Jerusalem", "100 Jaffa Road, Jerusalem", "9 Agrippas Street, Jerusalem", "23 King David Street, Jerusalem", "61 Derech Hebron, Jerusalem", "44 Emek Refaim, German Colony, Jerusalem", "17 Nablus Road, Jerusalem", "33 Azza Street, Jerusalem", "1 Ein Kerem Road, Ein Kerem, Jerusalem", "7 HaNevi'im Street, Jerusalem", "14 Mea Shearim Street, Mea Shearim, Jerusalem" };

        for (int i = 0; i<50; i++)
        {

            string OrdererFullName = OrdererFullNames[s_rand.Next(OrdererFullNames.Length)];
            string OrdererPhone = OrdererPhoneNumbers[s_rand.Next(OrdererPhoneNumbers.Length)];
            string OrdererEmail = OrdererEmails[s_rand.Next(OrdererEmails.Length)];
            double Latitude = latitudes[s_rand.Next(latitudes.Length)];
            double Longitude = longitudes[s_rand.Next(longitudes.Length)];
            string jerusalemAddress = jerusalemAddresses[s_rand.Next(jerusalemAddresses.Length)];
            BurgerOrderType orderType = (BurgerOrderType)(i % 3);
            DateTime randomStartTime = GetRandomOrderStart();
            string? Dscription = null;
            double? orderWeight = null;
            switch (orderType)
            {
                case BurgerOrderType.Fries:
                    orderWeight = 0.3;
                    Dscription = null;

                    break;

                case BurgerOrderType.singlePatty: orderWeight = 0.35;
                    Dscription = burgerDescriptions[s_rand.Next(burgerDescriptions.Length)];

                    break;

                case BurgerOrderType.doublePatty: orderWeight = 0.6; // in kilos
                    Dscription = burgerDescriptions[s_rand.Next(burgerDescriptions.Length)];

                    break;
            }
            Order newOrder = new Order(id: 0,
                orderType: orderType,
                orderVerbalDscription: Dscription,
                address: jerusalemAddress,
                latitude: Latitude,
                longitude: Longitude,
                ordererFullName: OrdererFullName,
                ordererPhoneNumber: OrdererPhone,
                orderWeight: orderWeight,
                orderTimeStart: randomStartTime);
            s_dalOrder.Create(newOrder);


        }


    }



    private static void createCouriers()              // צריך להוסיף סוג הזמנה ואינעם
    {
        string[] firstNames = new string[] { "Michael", "Sarah", "David", "Emily", "James", "Jessica", "John", "Jennifer", "Robert", "Mary", "William", "Lisa", "Richard", "Patricia", "Joseph", "Linda", "Thomas", "Elizabeth", "Daniel", "Susan" };
        string[] lastNames = new string[] { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez", "Hernandez", "Lopez", "Gonzalez", "Wilson", "Anderson", "Thomas", "Taylor", "Moore", "Jackson", "Martin" };
        string[] phoneNumbers = new string[] { "0545256581", "0549571696", "0548489068", "0543986120", "0546534020", "0545172792", "0544466770", "0549038414", "0546374579", "0542193622", "0545859796", "0547803833", "0546790994", "0541232964", "0548337898", "0546934272", "0543065931", "0544209750", "0547630947", "0544135453" };
        string[] emails = new string[] { "michael.smith@example.com", "sarah.johnson@example.com", "david.williams@example.com", "emily.brown@example.com", "james.jones@example.com", "jessica.garcia@example.com", "john.miller@example.com", "jennifer.davis@example.com", "robert.rodriguez@example.com", "mary.martinez@example.com", "william.hernandez@example.com", "lisa.lopez@example.com", "richard.gonzalez@example.com", "patricia.wilson@example.com", "joseph.anderson@example.com", "linda.thomas@example.com", "thomas.taylor@example.com", "elizabeth.moore@example.com", "daniel.jackson@example.com", "susan.martin@example.com" };


        for (int i = 0; i < 20; i++)
        {
            int randomId;


            do
            {
                randomId = s_rand.Next(200000000, 400000000);
            }
            while (CourierExists(randomId));


            string fName = firstNames[s_rand.Next(firstNames.Length)];
            string lName = lastNames[s_rand.Next(lastNames.Length)];
            string phone = phoneNumbers[s_rand.Next(phoneNumbers.Length)];
            string email = emails[s_rand.Next(phoneNumbers.Length)];
            bool isActive = s_rand.Next(10) != 0;
            double? maxDistance = isActive ? s_rand.Next(1, 8) : null;
            TransportType transportTypeRandom = (TransportType)(i % 4);
            DateTime randomStartTime = GetRandomStartOfWork();



            Courier newCourier = new Courier(
            id: randomId,
            name: $"{fName} {lName}",
            phone: phone,
            email: email,
            password: "123",
            isActive: isActive,
            maxDistance: maxDistance,
            startTime: randomStartTime,
            OrderTypeVehcile: transportTypeRandom);

            s_dalCourier.Create(newCourier);

        }
    }
    private static bool CourierExists(int id)
    {
        try
        {
            // נסה לקרוא את השליח
            s_dalCourier.Read(id);
        }
        catch (Exception)
        {
            return true;
        }
        return false;
    }

    private static DateTime GetRandomStartOfWork()
    {

        DateTime start = new DateTime(s_dalConfig.Clock.Year - 2, 1, 1);
        int range = (s_dalConfig.Clock - start).Days;
        return start.AddDays(s_rand.Next(range));
    }

    private static DateTime GetRandomOrderStart()
    {

        DateTime start = new DateTime(s_dalConfig.Clock.Year, s_dalConfig.Clock.Month, s_dalConfig.Clock.Day, 0, 0, 0);  // מקבל זמן להזמנות רק מאותו יום כי בחרנו בהמבורגרים
        int range = (s_dalConfig.Clock - start).Minutes;
        return start.AddMinutes(s_rand.Next(range));
    }


    private static void createDelivery()
    {
        List<Order>   OrdersClone = s_dalOrder.ReadAll();
        List<Courier>   CouriersClone = s_dalCourier.ReadAll();

        for (int i = 0; i < 10; i++)
        {
            int orderNumber = s_rand.Next(OrdersClone.Count());
            Order randomOrder = OrdersClone[orderNumber];
            OrdersClone.RemoveAt(orderNumber);
            Courier randomCourier;
            bool AirDistanceBetweenOrderLocationAndShop;
            do
            {
                randomCourier = CouriersClone[s_rand.Next(CouriersClone.Count())];
                AirDistanceBetweenOrderLocationAndShop = randomCourier.MaximumDistanceToDelivery >= CalculateAirDistance(0, 0, randomOrder.Latitude, randomOrder.Longitude);
            } while (!randomCourier.IsActive || !AirDistanceBetweenOrderLocationAndShop);
            TransportType RandomTransportType = (TransportType)(i % 4);
            OrderState RandomOrderState = (OrderState)(i % 3);
            Delivery newDelivery = new Delivery(id: 0,
                orderId: randomOrder.Id,
                courierId: randomCourier.Id,
                deliveryType: RandomTransportType,
                deliveryStartTime: randomCourier.StartTimeOfWork,
                actualDistance: CalculateAirDistance(0, 0, randomOrder.Latitude, randomOrder.Longitude),
                deliveryFinalState: RandomOrderState,
                deliveryEndTime: null
                );
    
            s_dalDelivery.Create(newDelivery);

        }

    }

    private static double CalculateAirDistance(double latitude1 , double longitude1,
                                           double latitude2 , double longitude2)
    {
        return Math.Sqrt(Math.Pow(latitude1 - latitude2, 2) + Math.Pow(longitude1 - longitude2, 2));
    }

    public static void Do(ICourier? dalCourier ,IOrder? dalOrder, IDelivery? dalDelivery, IConfig? dalConfig)
    {
        s_dalCourier = dalCourier ?? throw new NullReferenceException("DAL object can not be null!");
        s_dalOrder = dalOrder ?? throw new NullReferenceException("DAL object can not be null!");
        s_dalDelivery = dalDelivery ?? throw new NullReferenceException("DAL object can not be null!");
        s_dalConfig = dalConfig ?? throw new NullReferenceException("DAL object can not be null!");

        Console.WriteLine("Reset Configuration values and List values...");
        dalCourier.DeleteAll();
        dalOrder.DeleteAll();
        dalDelivery.DeleteAll();
        dalConfig.Reset();

        Console.WriteLine("Initializing Courier list....");
        createCouriers();
        Console.WriteLine("Initializing Order list......");
        createOrders();
        Console.WriteLine("Initializing Delivery list...");
        createDelivery();

    }
}