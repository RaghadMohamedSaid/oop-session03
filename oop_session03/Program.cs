/*
    Q1)
    a)- Overloading: Defining multiple methods with the same name but different parameters in the same class.
      - Overriding: Redefining a parent class method in a child class with the same signature.
    
    b)- Static Binding: The method to be executed is determined at compile time.
      - Dynamic Binding: The method to be executed is determined at runtime based on the actual object type
 

    Q2)
    a)It prevents other classes from inheriting from that class.
    b)- Sealed Class: Prevents inheritance completely.
      - Sealed Method: Prevents further overriding of a method in derived classes.
    c)No. A sealed method cannot be overridden because it prevents further changes to its implementation in derived classes.
*/
namespace oop_session03
{

    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    public class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get { return _trackingCode; }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value.Trim();
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }


        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        public Shipment(string trackingCode)
        {
            _trackingCode = "INVALID-CODE";
            _description = "Unknown";
            _weight = 1.0m;
            _deliveryFee = 50m;

            Destination = new DeliveryAddress("Cairo", "Unknown", 0);

            if (!string.IsNullOrWhiteSpace(trackingCode))
                _trackingCode = trackingCode.Trim();
        }

        
        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }

        
        public virtual void PrintShipment()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
    }


    public class StandardShipment : Shipment
    {
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n=== Standard Shipment ===");
            base.PrintShipment();
        }
    }

    public class ExpressShipment : Shipment
    {
        public decimal ExtraFee { get; private set; }

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee >= 0)
                ExtraFee = extraFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n=== Express Shipment ===");

            base.PrintShipment();

            Console.WriteLine($"Extra Fee: {ExtraFee}");
            Console.WriteLine($"Final Express Cost: {EstimatedCost}");
        }
    }


    public class InternationalShipment : Shipment
    {
        public string DestinationCountry { get; private set; }

        public decimal CustomsFee { get; private set; }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (!string.IsNullOrWhiteSpace(destinationCountry))
                DestinationCountry = destinationCountry.Trim();
            else
                DestinationCountry = "Unknown";

            if (customsFee >= 0)
                CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n=== International Shipment ===");

            base.PrintShipment();

            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Final International Cost: {EstimatedCost}");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("\n--- Customs Report ---");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Shipment Cost: {EstimatedCost}");
        }
    }


    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination,
                destinationCountry,
                customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("\n--- Priority Customs Report ---");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Priority Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Total Cost: {EstimatedCost}");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n=== Priority International Shipment ===");
            base.PrintShipment();
        }
    }


    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n=== Completed Shipment ===");

            base.PrintShipment();

            Console.WriteLine("Status: Completed");
        }
    }

    public class Driver
    {
        public int DriverId { get; set; }

        public string FullName { get; set; }

        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

        public void PrintDriver()
        {
            Console.WriteLine($"Driver ID: {DriverId}");
            Console.WriteLine($"Driver Name: {FullName}");
            Console.WriteLine($"Phone Number: {PhoneNumber}");
        }
    }


    public class DeliveryCenter
    {
        private Shipment[] _shipments;
        private int _count;

        public string CenterName { get; set; }

        
        public Driver Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            _shipments = new Shipment[20];
            _count = 0;
        }


        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < _count)
                    return _shipments[index];

                return null;
            }

            set
            {
                if (index >= 0 && index < _count)
                    _shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i].TrackingCode.Equals(
                        trackingCode.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return _shipments[i];
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || _count >= _shipments.Length)
                return false;

            _shipments[_count] = shipment;
            _count++;

            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i].TrackingCode.Equals(
                    trackingCode.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < _count - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }

                    _count--;
                    _shipments[_count] = null;

                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"\nDelivery Center: {CenterName}");
            Console.WriteLine($"Total Shipments: {_count}");

            if (Driver != null)
            {
                Console.WriteLine("\n--- Assigned Driver ---");
                Driver.PrintDriver();
            }

            if (_count == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            for (int i = 0; i < _count; i++)
            {
                Console.WriteLine($"\nShipment #{i + 1}");

                _shipments[i].PrintShipment();
            }
        }
    }
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null)
                return;

            shipment.PrintShipment();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Smart Delivery Management System =====");

            Console.WriteLine("\n--- Driver Information ---");

            Console.Write("Enter Driver ID: ");
            int driverId = ReadPositiveInt();

            Console.Write("Enter Driver Name: ");
            string driverName = ReadString();

            Console.Write("Enter Driver Phone: ");
            string phone = ReadString();

            Driver driver = new Driver(driverId, driverName, phone);

            Console.Write("\nEnter Delivery Center Name: ");
            string centerName = ReadString();

            DeliveryCenter center = new DeliveryCenter(centerName);

            center.Driver = driver;

            Console.WriteLine("\n--- Standard Shipment ---");

            StandardShipment standard = new StandardShipment(
                ReadTrackingCode(),
                ReadDescription(),
                ReadWeight(),
                ReadDeliveryFee(),
                ReadAddress()
            );

            Console.WriteLine("\n--- Express Shipment ---");

            string expressTrackingCode = ReadTrackingCode();
            string expressDescription = ReadDescription();
            decimal expressWeight = ReadWeight();
            decimal expressDeliveryFee = ReadDeliveryFee();
            DeliveryAddress expressAddress = ReadAddress();

            Console.Write("Enter Extra Fee: ");
            decimal extraFee = ReadNonNegativeDecimal();

            ExpressShipment express = new ExpressShipment(
                expressTrackingCode,
                expressDescription,
                expressWeight,
                expressDeliveryFee,
                expressAddress,
                extraFee
            );

            Console.WriteLine("\n--- International Shipment ---");

            string internationalTrackingCode = ReadTrackingCode();
            string internationalDescription = ReadDescription();
            decimal internationalWeight = ReadWeight();
            decimal internationalDeliveryFee = ReadDeliveryFee();
            DeliveryAddress internationalAddress = ReadAddress();

            Console.Write("Enter Destination Country: ");
            string country = ReadString();

            Console.Write("Enter Customs Fee: ");
            decimal customsFee = ReadNonNegativeDecimal();

            InternationalShipment international =
                new InternationalShipment(
                    internationalTrackingCode,
                    internationalDescription,
                    internationalWeight,
                    internationalDeliveryFee,
                    internationalAddress,
                    country,
                    customsFee
                );

            Console.WriteLine("\n--- Adding Shipments ---");

            Console.WriteLine(
                center.AddShipment(standard)
                    ? "Standard shipment added successfully."
                    : "Failed to add standard shipment."
            );

            Console.WriteLine(
                center.AddShipment(express)
                    ? "Express shipment added successfully."
                    : "Failed to add express shipment."
            );

            Console.WriteLine(
                center.AddShipment(international)
                    ? "International shipment added successfully."
                    : "Failed to add international shipment."
            );

            Console.WriteLine("\n--- All Shipments ---");

            center.PrintAllShipments();

            Console.WriteLine("\n--- Delivery Helper Demonstration ---");

            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);

            Console.WriteLine("\n--- Update Weight Demonstration ---");

            Console.WriteLine($"Original Weight: {standard.Weight}");

            standard.UpdateWeight(10m);

            Console.WriteLine(
                $"After UpdateWeight(10): {standard.Weight}"
            );

            standard.UpdateWeight(10m, 2m);

            Console.WriteLine(
                $"After UpdateWeight(10, 2): {standard.Weight}"
            );

            Console.WriteLine("\n--- Mixed Shipment Array ---");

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

            Console.WriteLine("\n--- Sealed Class Demonstration ---");

            CompletedShipment completed = new CompletedShipment(
                "COMP-001",
                "Completed Package",
                5m,
                50m,
                new DeliveryAddress("Cairo", "Main Street", 10)
            );

            completed.PrintShipment();

            Console.WriteLine("\n--- Sealed Method Demonstration ---");

            PriorityInternationalShipment priority =
                new PriorityInternationalShipment(
                    "PRI-001",
                    "Priority International Package",
                    8m,
                    100m,
                    new DeliveryAddress("Assiut", "Nile Street", 5),
                    "Germany",
                    40m
                );

            priority.GenerateCustomsReport();

            Shipment priorityReference = priority;
            priorityReference.PrintShipment();

            Console.WriteLine("\n--- Search Shipment ---");

            Console.Write("Enter Tracking Code to Search: ");

            string searchCode = ReadString();

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            Console.WriteLine("\n--- Remove Shipment ---");

            Console.Write("Enter Tracking Code to Remove: ");

            string removeCode = ReadString();

            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment removed successfully.");
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine("\n--- Remaining Shipments ---");

            center.PrintAllShipments();

            Console.WriteLine("\nProgram Finished.");
        }

        static string ReadString()
        {
            string input;

            do
            {
                input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    Console.Write("Input cannot be empty. Try again: ");

            } while (string.IsNullOrWhiteSpace(input));

            return input.Trim();
        }

        static string ReadTrackingCode()
        {
            Console.Write("Enter Tracking Code: ");
            return ReadString();
        }

        static string ReadDescription()
        {
            Console.Write("Enter Description: ");
            return ReadString();
        }

        static decimal ReadWeight()
        {
            decimal value;

            Console.Write("Enter Weight: ");

            while (!decimal.TryParse(Console.ReadLine(), out value)
                   || value <= 0)
            {
                Console.Write("Invalid weight. Enter a positive number: ");
            }

            return value;
        }

        static decimal ReadDeliveryFee()
        {
            decimal value;

            Console.Write("Enter Delivery Fee: ");

            while (!decimal.TryParse(Console.ReadLine(), out value)
                   || value <= 0)
            {
                Console.Write("Invalid fee. Enter a positive number: ");
            }

            return value;
        }

        static decimal ReadNonNegativeDecimal()
        {
            decimal value;

            while (!decimal.TryParse(Console.ReadLine(), out value)
                   || value < 0)
            {
                Console.Write(
                    "Invalid value. Enter zero or a positive number: "
                );
            }

            return value;
        }

        static int ReadPositiveInt()
        {
            int value;

            while (!int.TryParse(Console.ReadLine(), out value)
                   || value <= 0)
            {
                Console.Write("Enter a positive integer: ");
            }

            return value;
        }

        static DeliveryAddress ReadAddress()
        {
            Console.WriteLine("Enter Destination Address:");

            Console.Write("City: ");
            string city = ReadString();

            Console.Write("Street: ");
            string street = ReadString();

            int buildingNumber;

            Console.Write("Building Number: ");

            while (!int.TryParse(Console.ReadLine(), out buildingNumber)
                   || buildingNumber <= 0)
            {
                Console.Write(
                    "Invalid building number. Enter a positive integer: "
                );
            }

            return new DeliveryAddress(
                city,
                street,
                buildingNumber
            );
        }
    }
}
