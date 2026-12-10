using static System.Runtime.InteropServices.JavaScript.JSType;

//Q1 – Value Type vs Reference Type
//a) DeliveryAddress (struct):
//When a DeliveryAddress variable is copied into another variable, a separate copy of the data is created. Modifying the copy does not affect the original variable.
//b) Customer (class):
//When a Customer variable is copied into another variable, both variables reference the same object in memory. Modifying the object through one variable affects the other.
//Q2 – Encapsulation
//a) Identify at least three problems:
//All fields are public, so anyone can access and modify them.
//There is no validation for Weight, so negative values are allowed.
//There is no validation for DeliveryFee, so invalid values are allowed.
//Description can be null or empty.
//The internal data is not protected.
//b) How can private fields and public properties improve this design?
//Make fields private to protect data.
//Use public properties to control access.
//Add validation inside the set accessor.
//Use get to read values safely.



using System;

// Q01 - Create DeliveryAddress struct
public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    // Q01 - Constructor
    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    // Q01 - GetFullAddress method
    public string GetFullAddress()
    {
        return BuildingNumber + ", " + Street + ", " + City;
    }
}


// Q02 - Create Shipment struct
public struct Shipment
{
    // Q02 - Private fields
    private string trackingCode;
    private string description;
    private double weight;
    private decimal deliveryFee;
    private DeliveryAddress destination;


    // Q02 - TrackingCode read-only property
    public string TrackingCode
    {
        get { return trackingCode; }
    }


    // Q02 - Description property with validation
    public string Description
    {
        get { return description; }

        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                description = value;
            }
        }
    }


    // Q02 - Weight property with validation
    public double Weight
    {
        get { return weight; }

        set
        {
            if (value > 0)
            {
                weight = value;
            }
        }
    }


    // Q02 - DeliveryFee property
    public decimal DeliveryFee
    {
        get { return deliveryFee; }

        private set
        {
            if (value > 0)
            {
                deliveryFee = value;
            }
        }
    }


    // Q02 - Destination property
    public DeliveryAddress Destination
    {
        get { return destination; }
        set { destination = value; }
    }


    // Q02 - EstimatedCost calculated property
    public decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + ((decimal)Weight * 5);
        }
    }


    // Q03 - First constructor with default values
    public Shipment(string trackingCode)
    {
        this.trackingCode =
            !string.IsNullOrWhiteSpace(trackingCode)
            ? trackingCode : "UNKNOWN";

        description = "Unknown";
        weight = 1;
        deliveryFee = 50;

        destination = new DeliveryAddress(
            "Unknown", "Unknown", 0
        );
    }


    // Q03 - Second constructor with provided values
    public Shipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        this.trackingCode =
            !string.IsNullOrWhiteSpace(trackingCode)
            ? trackingCode : "UNKNOWN";

        this.description =
            !string.IsNullOrWhiteSpace(description)
            ? description : "Unknown";

        this.weight = weight > 0 ? weight : 1;

        this.deliveryFee =
            deliveryFee > 0 ? deliveryFee : 50;

        this.destination = destination;
    }


    // Q04 - UpdateDeliveryFee method
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }
    }


    // Q04 - PrintShipment method
    public void PrintShipment()
    {
        Console.WriteLine("Tracking Code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight);
        Console.WriteLine("Delivery Fee: " + DeliveryFee);
        Console.WriteLine("Destination: " +
            Destination.GetFullAddress());
        Console.WriteLine("Estimated Cost: " + EstimatedCost);
        Console.WriteLine("----------------------------");
    }
}


// Q05 - Create DeliveryCenter struct
public struct DeliveryCenter
{
    // Q05 - Private array for maximum 10 shipments
    private Shipment[] shipments;


    // Q05 - Initialize array when needed
    private void EnsureInitialized()
    {
        if (shipments == null || shipments.Length != 10)
        {
            shipments = new Shipment[10];
        }
    }


    // Q05 - Integer indexer
    public Shipment this[int index]
    {
        get
        {
            EnsureInitialized();

            if (index >= 0 && index < 10)
            {
                return shipments[index];
            }

            return default(Shipment);
        }

        set
        {
            EnsureInitialized();

            if (index >= 0 && index < 10)
            {
                shipments[index] = value;
            }
        }
    }


    // Q05 - String indexer
    public Shipment this[string trackingCode]
    {
        get
        {
            EnsureInitialized();

            for (int i = 0; i < 10; i++)
            {
                if (shipments[i].TrackingCode ==
                    trackingCode &&
                    !string.IsNullOrWhiteSpace(trackingCode))
                {
                    return shipments[i];
                }
            }

            return default(Shipment);
        }
    }


    // Q05 - AddShipment method
    public bool AddShipment(Shipment shipment)
    {
        EnsureInitialized();

        for (int i = 0; i < 10; i++)
        {
            if (string.IsNullOrWhiteSpace(
                shipments[i].TrackingCode))
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }
}


class Program
{
    static void Main()
    {
        // Q01 - Create and copy DeliveryAddress
        DeliveryAddress address1 =
            new DeliveryAddress("Cairo", "Nasr City", 10);

        DeliveryAddress address2 = address1;

        address2.City = "Alexandria";

        Console.WriteLine("Original Address:");
        Console.WriteLine(address1.GetFullAddress());

        Console.WriteLine("Copied Address:");
        Console.WriteLine(address2.GetFullAddress());


        // Q02 - Create Shipment using first constructor
        Shipment shipment1 = new Shipment("TRK001");

        shipment1.PrintShipment();


        // Q03 - Create Shipment using second constructor
        DeliveryAddress address =
            new DeliveryAddress("Cairo", "Maadi", 15);

        Shipment shipment2 = new Shipment(
            "TRK002",
            "Electronics",
            10,
            100,
            address
        );

        shipment2.PrintShipment();


        // Q04 - Update delivery fee
        shipment2.UpdateDeliveryFee(150);

        shipment2.PrintShipment();


        // Q05 - Create DeliveryCenter and add shipments
        DeliveryCenter center = new DeliveryCenter();

        bool added1 = center.AddShipment(shipment1);
        bool added2 = center.AddShipment(shipment2);

        Console.WriteLine("First shipment added: " + added1);
        Console.WriteLine("Second shipment added: " + added2);


        // Q05 - Use integer indexer
        Console.WriteLine("Shipment at index 0:");
        center[0].PrintShipment();


        // Q05 - Replace shipment using integer indexer
        center[0] = shipment2;

        Console.WriteLine("After replacing index 0:");
        center[0].PrintShipment();


        // Q05 - Use string indexer
        Console.WriteLine("Search by tracking code:");

        Shipment foundShipment = center["TRK002"];

        foundShipment.PrintShipment();
    }
}