using CampusParking;

Console.WriteLine("=== Campus Parking - HW1 ===");

Garage garage = new Garage("North Gate", 3);
Console.WriteLine(garage.Describe());

Vehicle ada = new Vehicle("06 abc 123", "Ada");
Vehicle bora = new Vehicle("34 XY 99", "Bora");
Vehicle cem = new Vehicle("06 KL 456", "Cem");
Vehicle deniz = new Vehicle("35 DE 35", "Deniz");

Ticket? adaTicket = ShowEntry(garage, ada, 0);
Ticket? boraTicket = ShowEntry(garage, bora, 5);
ShowEntry(garage, cem, 12);
ShowEntry(garage, deniz, 20);
ShowSpots(garage);

if (boraTicket != null)
{
    ShowExit(garage, boraTicket, 95);
}

ShowEntry(garage, deniz, 100);
if (adaTicket != null)
{
    ShowExit(garage, adaTicket, 140);
}

ShowSpots(garage);
Console.WriteLine(garage.Describe());

static Ticket? ShowEntry(Garage garage, Vehicle vehicle, int minute)
{
    string time = $"[{minute,3}]";
    string vehicleDescription = vehicle.Describe();
    Ticket? ticket = garage.Enter(vehicle, minute);
    if (ticket == null)
    {
        Console.WriteLine($"{time} {vehicleDescription} cannot enter: no free spot");
    }
    else
    {
        string ticketDetails = $"ticket {ticket.Number}, spot {ticket.Spot.Number}";
        Console.WriteLine($"{time} {vehicleDescription} -> {ticketDetails}");
    }
    return ticket;
}

static void ShowExit(Garage garage, Ticket ticket, int minute)
{
    string time = $"[{minute,3}]";
    string vehicleDescription = ticket.Vehicle.Describe();
    decimal fee = garage.Exit(ticket, minute);
    int stayMinutes = minute - ticket.EntryMinute;
    Console.WriteLine($"{time} {vehicleDescription} leaves after {stayMinutes} min, fee {fee} TL");
}

static void ShowSpots(Garage garage)
{
    for (int number = 1; number <= garage.Capacity; number++)
    {
        Console.WriteLine("      " + garage.GetSpot(number).Describe());
    }
}
