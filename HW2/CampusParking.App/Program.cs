using CampusParking;

Console.WriteLine("=== Campus Parking - HW2 ===");

Garage northGate = new Garage("North Gate", 3);
Garage library = new Garage("Library", 2, new FlatPricing());

Console.WriteLine(northGate);
Console.WriteLine(library);

Vehicle[] vehicles =
{
    new Car("06 abc 123", "Ada"),
    new Motorcycle("34 XY 99", "Bora"),
    new ElectricCar("06 EV 2024", "Cem", 60),
    new Vehicle("35 DE 35", "Deniz")
};

foreach (Vehicle vehicle in vehicles)
{
    Console.WriteLine($"{vehicle.Describe()} | factor {vehicle.FeeFactor}");
}

Ticket? adaTicket = ShowEntry(northGate, vehicles[0], 0);
Ticket? boraTicket = ShowEntry(northGate, vehicles[1], 5);
Ticket? cemTicket = ShowEntry(northGate, vehicles[2], 12);
Ticket? denizTicket = ShowEntry(library, vehicles[3], 20);

ShowSpots(northGate);

if (boraTicket != null)
{
    ShowExit(northGate, boraTicket, 95);
}

if (denizTicket != null)
{
    ShowExit(library, denizTicket, 100);
}

if (adaTicket != null)
{
    ShowExit(northGate, adaTicket, 140);
}

if (cemTicket != null)
{
    ShowExit(northGate, cemTicket, 150);
}

Console.WriteLine(northGate);
Console.WriteLine(library);

static Ticket? ShowEntry(Garage garage, Vehicle vehicle, int minute)
{
    string time = $"[{minute,3}]";
    Ticket? ticket = garage.Enter(vehicle, minute);
    if (ticket == null)
    {
        Console.WriteLine($"{time} {vehicle.Describe()} cannot enter");
        return null;
    }

    Console.WriteLine($"{time} {vehicle.Describe()} -> ticket {ticket.Number}, spot {ticket.Spot.Number}");
    return ticket;
}

static void ShowExit(Garage garage, Ticket ticket, int minute)
{
    int stayMinutes = minute - ticket.EntryMinute;
    decimal fee = garage.Exit(ticket, minute);
    Console.WriteLine($"[{minute,3}] {ticket.Vehicle.Describe()} leaves after {stayMinutes} min, fee {fee} TL");
}

static void ShowSpots(Garage garage)
{
    for (int number = 1; number <= garage.Capacity; number++)
    {
        Console.WriteLine("      " + garage.GetSpot(number).Describe());
    }
}
