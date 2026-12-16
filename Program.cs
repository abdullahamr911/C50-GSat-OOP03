using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using static C50_GSat_OOP03.Program;
using static C50_GSat_OOP03.Program.Shipment;

namespace C50_GSat_OOP03
{
    internal class Program
    {
        
        #region part 2
        public struct DeliveryAddress
        {
            public string city;
            public string street;
            public int BuildingNumber;

            public DeliveryAddress(string City, string Street, int buildingNumber)
            {
                city = City;
                street = Street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {
                return $"{street} {BuildingNumber}, {city}";
            }
        }
        public class Driver
        {
            public int DriverID { get; set; }
            public string FullName { get; set; }
            public int PhoneNumber { get; set; }

            public Driver(int driverID, string fullName, int phoneNumber)
            {
                DriverID = driverID;
                FullName = fullName;
                PhoneNumber = phoneNumber;

            }
        }
        public class Shipment
        {
            private string trackingCode;
            private string description;
            private int weight;
            private decimal deliveryFee;

            public DeliveryAddress Destination { get; set; }

            public string TrackingCode
            {
                get { return trackingCode; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        Console.WriteLine("Tracking code cannot be null or empty");
                    else
                        trackingCode = value;
                }
            }

            public string Description
            {
                get { return description; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        Console.WriteLine("Description cannot be null or empty");
                    else
                        description = value;
                }
            }

            public int Weight
            {
                get { return weight; }
                set
                {
                    if (value > 0)
                        weight = value;
                    else
                        Console.WriteLine("Weight must be greater than zero");
                }
            }

            public decimal DeliveryFee
            {
                get { return deliveryFee; }
                set
                {
                    if (value >= 0)
                        deliveryFee = value;
                    else
                        Console.WriteLine("Delivery fee cannot be negative");
                }
            }

            public virtual decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public Shipment()
            {
                trackingCode = string.Empty;
                description = string.Empty;
                weight = 1;
                deliveryFee = 0;
                Destination = new DeliveryAddress();
            }

            public Shipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                DeliveryFee = newFee;
            }

            public virtual void PrintShipment()
            {
                Console.WriteLine($"Type: {GetType().Name} | Code: {TrackingCode} | Description: {Description} | " +
                                  $"Weight: {Weight} | DeliveryFee: {DeliveryFee} | Destination: {Destination.GetFullAddress()} | " +
                                  $"EstimatedCost: {EstimatedCost}");

            }
            public void UpdateWeight(int newWeight)
            {
                weight = newWeight;
            }
            public void UpdateWeight(int newWeight, int packingWeight)
            {
                weight = newWeight + packingWeight;
            }
            public class StandardShipment : Shipment
            {
                public StandardShipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination)
                    : base(trackingCode, description, weight, deliveryFee, destination)
                {
                }
                public override void PrintShipment()
                {
                    base.PrintShipment();
                }
            }
            public class ExpressShipment : Shipment
            {
                private decimal extraFee;

                public decimal ExtraFee
                {
                    get { return extraFee; }
                    set
                    {
                        if (value >= 0)
                            extraFee = value;
                        else
                            Console.WriteLine("Extra fee must be greater than or equal to 0");
                    }
                }


                public override decimal EstimatedCost
                {
                    get { return DeliveryFee + (Weight * 5) + ExtraFee; }
                }

                public ExpressShipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
                    : base(trackingCode, description, weight, deliveryFee, destination)
                {
                    ExtraFee = extraFee;
                }

                public override void PrintShipment()
                {
                    Console.WriteLine($"Type: {GetType().Name} | Code: {TrackingCode} | Description: {Description} | " +
                                      $"Weight: {Weight} | DeliveryFee: {DeliveryFee} | ExtraFee: {ExtraFee} | " +
                                      $"Destination: {Destination.GetFullAddress()} | EstimatedCost: {EstimatedCost}");
                }

            }
            public class InternationalShipment : Shipment
            {
                private string destinationCountry;
                private decimal customsFee;

                public string DestinationCountry
                {
                    get { return destinationCountry; }
                    set
                    {
                        if (string.IsNullOrWhiteSpace(value))
                            Console.WriteLine("Destination country cannot be null, empty, or whitespace");
                        else
                            destinationCountry = value;
                    }
                }

                public decimal CustomsFee
                {
                    get { return customsFee; }
                    set
                    {
                        if (value >= 0)
                            customsFee = value;
                        else
                            Console.WriteLine("Customs fee must be greater than or equal to 0");
                    }
                }

                public override decimal EstimatedCost
                {
                    get { return DeliveryFee + (Weight * 5) + CustomsFee; }
                }

                public InternationalShipment(
                    string trackingCode,
                    string description,
                    int weight,
                    decimal deliveryFee,
                    DeliveryAddress destination,
                    string destinationCountry,
                    decimal customsFee)
                    : base(trackingCode, description, weight, deliveryFee, destination)
                {
                    DestinationCountry = destinationCountry;
                    CustomsFee = customsFee;
                }

                public override void PrintShipment()
                {
                    Console.WriteLine($"Type: {GetType().Name} | Code: {TrackingCode} | Description: {Description} | " +
                                      $"Weight: {Weight} | DeliveryFee: {DeliveryFee} | Country: {DestinationCountry} | " +
                                      $"CustomsFee: {CustomsFee} | Destination: {Destination.GetFullAddress()} | " +
                                      $"EstimatedCost: {EstimatedCost}");
                }
                public virtual void GenerateCustomsReport()
                {
                    Console.WriteLine($"Customs Report for {DestinationCountry}");
                    Console.WriteLine($"Tracking Code: {TrackingCode}");
                    Console.WriteLine($"Customs Fee: {CustomsFee}");
                }
            }

            public class PriorityInternationalShipment : InternationalShipment
            {
                public PriorityInternationalShipment(
                    string trackingCode,
                    string description,
                    int weight,
                    decimal deliveryFee,
                    DeliveryAddress destination,
                    string destinationCountry,
                    decimal customsFee)
                    : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
                {
                }

                public sealed override void GenerateCustomsReport()
                {
                    Console.WriteLine("Priority International Customs Report");
                    Console.WriteLine($"Country: {DestinationCountry}");
                    Console.WriteLine($"Tracking Code: {TrackingCode}");
                    Console.WriteLine($"Customs Fee: {CustomsFee}");
                }
            }

            public sealed class CompletedShipment : Shipment
            {
                public CompletedShipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination)
                    : base(trackingCode, description, weight, deliveryFee, destination)
                {
                }
            }

            public class DeliveryCenter
            {
                private Shipment[] shipments;
                private int count;

                public string CenterName { get; set; }

                public Driver CenterDriver { get; set; }

                public DeliveryCenter(string centerName, Driver driver)
                {
                    CenterName = centerName;
                    CenterDriver = driver;
                    shipments = new Shipment[20];
                    count = 0;
                }

                public Shipment this[int index]
                {
                    get
                    {
                        if (index >= 0 && index < count)
                            return shipments[index];

                        return null;
                    }
                    set
                    {
                        if (index >= 0 && index < count)
                            shipments[index] = value;
                    }
                }

                public Shipment this[string trackingCode]
                {
                    get
                    {
                        for (int i = 0; i < count; i++)
                        {
                            if (shipments[i].TrackingCode == trackingCode)
                                return shipments[i];
                        }

                        return null;
                    }
                }

                public bool AddShipment(Shipment shipment)
                {
                    if (shipment == null || count >= 20)
                        return false;

                    shipments[count] = shipment;
                    count++;
                    return true;
                }

                public bool RemoveShipment(string trackingCode)
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                        {
                            for (int j = i; j < count - 1; j++)
                                shipments[j] = shipments[j + 1];

                            shipments[count - 1] = null;
                            count--;
                            return true;
                        }
                    }

                    return false;
                }

                public void PrintAllShipments()
                {
                    Console.WriteLine($"\n--- All Shipments in {CenterName} ---");

                    if (count == 0)
                    {
                        Console.WriteLine("No shipments found.");
                        return;
                    }

                    for (int i = 0; i < count; i++)
                        shipments[i].PrintShipment();
                }
            }

        }
        public static class DeliveryHelper
        {
            public static void PrintShipmentDetails(Shipment shipment)
            {
                shipment.PrintShipment();
            }
        }

        #endregion
            
    static void Main(string[] args)
        {
            #region question 1
            //a) What is the difference between Method Overloading and Method Overriding?
            //overrloading is same name but different parameters, overriding is same name and same parameters but in different class

            //b) What is the difference between Static Binding and Dynamic Binding?
            //static binding is resolved at compile time, dynamic binding is resolved at runtime
            #endregion

            #region question 2

            //a) What is the purpose of the sealed keyword when applied to a class?
            //The sealed keyword prevents a class from being inherited.

            //b) What is the difference between a sealed class and a sealed method?
            //A sealed class cannot be inherited, while a sealed method cannot be overridden in a derived class.

            //c) Can a sealed method be overridden? Why?
            //No, because sealed methods prevents overriding in different classes.

            #endregion


            static void Main(string[] args)
            {
                Driver driver = new Driver(1, "Ahmed Ali", 01012345678);

                DeliveryCenter center = new DeliveryCenter("Cairo Center", driver);

                center.CenterDriver = driver;

                DeliveryAddress address = new DeliveryAddress("Cairo", "Nasr City", 15);

                StandardShipment standard = new StandardShipment(
                    "S001", "Books", 5, 20, address);


                ExpressShipment express = new ExpressShipment(
                    "E001", "Laptop", 3, 30, address, 15);

                InternationalShipment international = new InternationalShipment(
                    "I001", "Clothes", 4, 40, address, "USA", 25);

                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);


                Console.WriteLine("===== All Shipments =====");
                center.PrintAllShipments();


                Console.WriteLine("\n===== Delivery Helper =====");

                DeliveryHelper.PrintShipmentDetails(standard);
                DeliveryHelper.PrintShipmentDetails(express);
                DeliveryHelper.PrintShipmentDetails(international);


                Console.WriteLine("\n===== Method Overloading =====");

                express.UpdateWeight(10);
                Console.WriteLine("Weight after first method: " + express.Weight);

                express.UpdateWeight(10, 2);
                Console.WriteLine("Weight after second method: " + express.Weight);


                Console.WriteLine("\n===== Mixed Shipments Array =====");

                Shipment[] shipments =
                {
                 standard,
                express,
                 international
                    };

                foreach (Shipment shipment in shipments)
                {
                    shipment.PrintShipment();
                }

                CompletedShipment completed = new CompletedShipment(
                    "C001", "Documents", 2, 10, address);

                PriorityInternationalShipment priority =
                    new PriorityInternationalShipment(
                        "P001", "Electronics", 6, 50, address, "Germany", 30);

                priority.GenerateCustomsReport();

            }


        }
    }
}
    
