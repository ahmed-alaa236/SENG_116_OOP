namespace CampusParking;

public class ParkingSpot
{
    public int Number { get; }
    public Vehicle? Occupant { get; private set; }

    public ParkingSpot(int number)
    {
        if (number < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(number));
        }

        Number = number;
    }

    public bool IsFree()
    {
        return Occupant == null;
    }

    public bool TryPark(Vehicle vehicle)
    {
        if (!IsFree())
        {
            return false;
        }

        Occupant = vehicle;
        return true;
    }

    public Vehicle? Leave()
    {
        Vehicle? departingVehicle = Occupant;
        Occupant = null;
        return departingVehicle;
    }

    public string Describe()
    {
        Vehicle? occupant = Occupant;
        if (occupant == null)
        {
            return $"P{Number} [free]";
        }

        return $"P{Number} [{occupant.Plate}]";
    }

    public override string ToString() => Describe();
}
