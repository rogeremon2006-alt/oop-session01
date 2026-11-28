#region Question 1 - Address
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
#endregion

#region Question 2 - Shipment
public struct Shipment
{
    private string _trackingCode;
    private string _description;
    private double _weight;
    private decimal _deliveryFee;

    public string TrackingCode => _trackingCode;

    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }
    public double Weight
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

    public decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5);

    public Shipment(string trackingCode)
        : this(
            trackingCode,
            "Unknown",
            1,
            50m,
            new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    public Shipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("Invalid tracking code");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Invalid description");

        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than zero");

        if (deliveryFee <= 0)
            throw new ArgumentException("Fee must be greater than zero");

        _trackingCode = trackingCode;
        _description = description;
        _weight = weight;
        _deliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        DeliveryFee = newFee;
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}
#endregion

#region Question 3 - DeliveryCenter
public struct DeliveryCenter
{
    private Shipment[] _shipments;

    public DeliveryCenter()
    {
        _shipments = new Shipment[10];
    }
    public Shipment this[int index]
    {
        get
        {
            if (index < 0 || index >= 10)
                return default;

            return _shipments[index];
        }
        set
        {
            if (index >= 0 && index < 10)
                _shipments[index] = value;
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < 10; i++)
            {
                if (_shipments[i].TrackingCode == trackingCode)
                    return _shipments[i];
            }

            return default;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < 10; i++)
        {
            if (string.IsNullOrWhiteSpace(_shipments[i].TrackingCode))
            {
                _shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }
}
#endregion

#region Question 4 - Main
class Program
{
    static void Main()
    {
        DeliveryCenter center = new DeliveryCenter();

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Enter shipment {i + 1}");
            Console.Write("Tracking code: ");
            string code = Console.ReadLine();
            Console.Write("Description: ");
            string description = Console.ReadLine();
            Console.Write("Weight: ");
            double weight = double.Parse(Console.ReadLine());
            Console.Write("Delivery fee: ");
            decimal fee = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string city = Console.ReadLine();
            Console.Write("Street: ");
            string street = Console.ReadLine();
            Console.Write("Building number: ");
            int building = int.Parse(Console.ReadLine());
            DeliveryAddress address =
                new DeliveryAddress(city, street, building);
            Shipment shipment =
                new Shipment(code, description, weight, fee, address);
            center.AddShipment(shipment);
        }
        Console.WriteLine("\nAll shipments:");
        for (int i = 0; i < 3; i++)
        {
            center[i].PrintShipment();
            Console.WriteLine();
        }
        Console.Write("Search by tracking code: ");
        string searchCode = Console.ReadLine();
        Shipment result = center[searchCode];
        if (string.IsNullOrWhiteSpace(result.TrackingCode))
            Console.WriteLine("Shipment not found.");
        else
            result.PrintShipment();
        DeliveryAddress original =
            new DeliveryAddress("Cairo", "Tahrir Street", 15);
        DeliveryAddress copy = original;
        copy.City = "Giza";
        Console.WriteLine($"\nOriginal: {original.GetFullAddress()}");
        Console.WriteLine($"Copy: {copy.GetFullAddress()}");
    }
}
#endregion