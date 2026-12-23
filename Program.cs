using System;

namespace SmartDelivery
{
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            if (City == null && Street == null)
                return "Not specified";

            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    public class Shipment
    {
        private string trackingCode = "UNKNOWN";
        private string description = "Unknown";
        private decimal weight = 1;
        private decimal deliveryFee = 50;

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost => DeliveryFee + Weight * 5;

        protected virtual string ShipmentType => "Shipment";

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
        }

        public Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, DeliveryAddress destination)
            : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight} KG");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
            Console.WriteLine($"Destination    : {Destination.GetFullAddress()}");
            PrintExtraDetails();
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }

        // Child classes override this to print their own properties
        protected virtual void PrintExtraDetails()
        {
        }
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        protected override string ShipmentType => "Standard Shipment";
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
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

        protected override string ShipmentType => "Express Shipment";

        protected override void PrintExtraDetails()
        {
            Console.WriteLine($"Extra Fee      : {ExtraFee} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        private string destinationCountry = "Unknown";
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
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
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

        protected override string ShipmentType => "International Shipment";

        protected override void PrintExtraDetails()
        {
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee    : {CustomsFee} EGP");
        }
    }

    public class DeliveryCenter
    {
        private readonly Shipment?[] shipments = new Shipment?[20];
        private string centerName = "Unknown";

        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    centerName = value;
            }
        }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                    return default;

                return shipments[index];
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                int index = FindIndex(trackingCode);
                return index == -1 ? default : shipments[index];
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            int index = FindIndex(trackingCode);

            if (index == -1)
                return false;

            shipments[index] = null;
            return true;
        }

        public void PrintAllShipments()
        {
            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("------------------------------------------");
                }
            }
        }

        private int FindIndex(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (string.Equals(shipments[i]?.TrackingCode, trackingCode,
                                  StringComparison.OrdinalIgnoreCase)
                    && shipments[i] != null)
                    return i;
            }

            return -1;
        }
    }

    internal class Program
    {
        static void Main()
        {
            DeliveryCenter center = new DeliveryCenter(ReadText("Enter Delivery Center Name: "));

            Console.WriteLine("\nStandard Shipment Data");
            var data = ReadShipmentData();
            Shipment standard = new StandardShipment(data.Code, data.Description,
                data.Weight, data.Fee, data.Address);

            Console.WriteLine("\nExpress Shipment Data");
            data = ReadShipmentData();
            Shipment express = new ExpressShipment(data.Code, data.Description,
                data.Weight, data.Fee, data.Address,
                ReadDecimal("Extra Fee: ", true));

            Console.WriteLine("\nInternational Shipment Data");
            data = ReadShipmentData();
            string country = ReadText("Destination Country: ");
            decimal customsFee = ReadDecimal("Customs Fee: ", true);
            Shipment international = new InternationalShipment(data.Code, data.Description,
                data.Weight, data.Fee, data.Address, country, customsFee);

            Console.WriteLine();
            foreach (Shipment shipment in new[] { standard, express, international })
            {
                Console.WriteLine(center.AddShipment(shipment)
                    ? "Shipment Added Successfully."
                    : "Delivery center is full.");
            }

            PrintTitle($"Delivery Center : {center.CenterName}");
            center.PrintAllShipments();

            Shipment? found = center[ReadText("\nEnter Tracking Code to Search: ")];

            if (found != null)
            {
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}\n");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            string codeToRemove = ReadText("\nEnter Tracking Code to Remove: ");
            Console.WriteLine(center.RemoveShipment(codeToRemove)
                ? "Shipment Removed Successfully."
                : "Shipment not found.");

            PrintTitle("Remaining Shipments");
            center.PrintAllShipments();

            Console.WriteLine("\n--- Struct Copy Test ---");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
        }

        static void PrintTitle(string title)
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine(title);
            Console.WriteLine("==========================================");
        }

        static (string Code, string Description, decimal Weight, decimal Fee,
                DeliveryAddress Address) ReadShipmentData()
        {
            string code = ReadText("Tracking Code: ");
            string description = ReadText("Description: ");
            decimal weight = ReadDecimal("Weight: ", false);
            decimal fee = ReadDecimal("Delivery Fee: ", false);
            string city = ReadText("City: ");
            string street = ReadText("Street: ");
            int building = ReadBuildingNumber("Building Number: ");

            return (code, description, weight, fee, new DeliveryAddress(city, street, building));
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Value cannot be empty.");
            }
        }

        static decimal ReadDecimal(string prompt, bool allowZero)
        {
            while (true)
            {
                Console.Write(prompt);

                if (decimal.TryParse(Console.ReadLine(), out decimal value)
                    && (value > 0 || (allowZero && value == 0))
                    && value <= 1_000_000)
                    return value;

                Console.WriteLine(allowZero
                    ? "Enter a number from 0 to 1000000."
                    : "Enter a number greater than 0 and up to 1000000.");
            }
        }

        static int ReadBuildingNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                    return value;

                Console.WriteLine("Enter a whole number greater than 0.");
            }
        }
    }
}
