namespace CampusParking;

public class Garage
{
    private readonly ParkingSpot[] spots;
    private long nextTicketNumber = 301;

    public string Name { get; }
    public PricingPolicy Pricing { get; }
    public int Capacity
    {
        get { return spots.Length; }
    }

    public Garage(string name, int capacity) : this(name, capacity, new StandardPricing())
    {
    }

    public Garage(string name, int capacity, PricingPolicy pricing)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("The garage name must not be empty.", nameof(name));
        }

        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity));
        }

        if (pricing == null)
        {
            throw new ArgumentNullException(nameof(pricing));
        }

        Name = name;
        Pricing = pricing;
        spots = new ParkingSpot[capacity];
        for (int i = 0; i < spots.Length; i++)
        {
            spots[i] = new ParkingSpot(i + 1);
        }
    }

    public int FreeSpotCount()
    {
        int freeSpotCount = 0;
        foreach (ParkingSpot spot in spots)
        {
            if (spot.IsFree())
            {
                freeSpotCount++;
            }
        }

        return freeSpotCount;
    }

    public ParkingSpot GetSpot(int number)
    {
        if (number < 1 || number > Capacity)
        {
            throw new ArgumentOutOfRangeException(nameof(number));
        }

        return spots[number - 1];
    }

    public ParkingSpot? FindSpotOf(string plate)
    {
        string normalizedPlate = Vehicle.NormalizePlate(plate);
        foreach (ParkingSpot spot in spots)
        {
            Vehicle? occupant = spot.Occupant;
            if (occupant != null && occupant.Plate == normalizedPlate)
            {
                return spot;
            }
        }

        return null;
    }

    public Ticket? Enter(Vehicle vehicle, int minute)
    {
        if (minute < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minute));
        }

        if (FindSpotOf(vehicle.Plate) != null)
        {
            return null;
        }

        foreach (ParkingSpot spot in spots)
        {
            if (spot.IsFree())
            {
                // Check the number before parking so overflow cannot leave a car without a ticket.
                int ticketNumber = checked((int)nextTicketNumber);
                Ticket ticket = new Ticket(ticketNumber, vehicle, spot, minute);
                spot.TryPark(vehicle);
                nextTicketNumber++;
                return ticket;
            }
        }

        return null;
    }

    public decimal Exit(Ticket ticket, int minute)
    {
        if (!Owns(ticket.Spot))
        {
            throw new ArgumentException("The ticket belongs to another garage.", nameof(ticket));
        }

        if (!ticket.IsOpen)
        {
            throw new InvalidOperationException("The ticket is already closed.");
        }

        if (minute < ticket.EntryMinute)
        {
            throw new ArgumentOutOfRangeException(nameof(minute));
        }

        int stayMinutes = minute - ticket.EntryMinute;
        decimal fee = Math.Round(
            Tariff.FeeFor(stayMinutes) * ticket.Vehicle.FeeFactor,
            2,
            MidpointRounding.AwayFromZero);
        ticket.Spot.Leave();
        ticket.Close(fee);
        return fee;
    }

    public string Describe()
    {
        return $"{Name}: {FreeSpotCount()} of {Capacity} spots free";
    }

    public override string ToString() => Describe();

    private bool Owns(ParkingSpot spot)
    {
        int number = spot.Number;
        if (number < 1 || number > Capacity)
        {
            return false;
        }

        return GetSpot(number) == spot;
    }
}
