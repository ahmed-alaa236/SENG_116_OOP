namespace CampusParking;

public class Car : Vehicle
{
    protected override string? KindTag => "car";

    public Car(string plate, string owner) : base(plate, owner)
    {
    }
}
