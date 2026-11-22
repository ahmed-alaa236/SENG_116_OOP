namespace CampusParking;

public class Garage
{
    private readonly ParkingSpot[] spots;
    private long nextTicketNumber = 301;

    public string Name { get; }
    public int Capacity => spots.Length;

    public Garage(string name, int capacity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("The garage name must not be empty.", nameof(name));
        }

        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity));
        }

        Name = name;
        spots = new ParkingSpot[capacity];
        for (int i = 0; i < spots.Length; i++)
        {
            spots[i] = new ParkingSpot(i + 1);
        }
    }

    public int FreeSpotCount()
    {
        int free = 0;
        foreach (ParkingSpot spot in spots)
        {
            if (spot.IsFree())
            {
                free++;
            }
        }

        return free;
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
        string normalized = Vehicle.NormalizePlate(plate);
        foreach (ParkingSpot spot in spots)
        {
            if (spot.Occupant?.Plate == normalized)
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
                Ticket ticket = new Ticket(checked((int)nextTicketNumber), vehicle, spot, minute);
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

        decimal fee = Tariff.FeeFor(minute - ticket.EntryMinute);
        ticket.Spot.Leave();
        ticket.Close(fee);
        return fee;
    }

    public string Describe() => $"{Name}: {FreeSpotCount()} of {Capacity} spots free";

    private bool Owns(ParkingSpot spot)
    {
        int number = spot.Number;
        return number >= 1 && number <= Capacity && spots[number - 1] == spot;
    }
}
