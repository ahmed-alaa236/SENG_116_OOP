namespace CampusParking;

public class Vehicle
{
    public string Plate { get; }
    public string Owner { get; }

    public Vehicle(string plate, string owner)
    {
        if (string.IsNullOrWhiteSpace(plate))
        {
            throw new ArgumentException("The plate must not be empty.", nameof(plate));
        }

        if (string.IsNullOrWhiteSpace(owner))
        {
            throw new ArgumentException("The owner must not be empty.", nameof(owner));
        }

        Plate = NormalizePlate(plate);
        Owner = owner.Trim();
    }

    public static string NormalizePlate(string plate) =>
        plate.Trim().ToUpperInvariant().Replace(" ", "");

    protected virtual string? KindTag => null;
    public virtual decimal FeeFactor => 1m;

    public string Describe()
    {
        string description = $"{Owner} / {Plate}";
        if (KindTag == null)
        {
            return description;
        }

        return $"{description} / {KindTag}";
    }

    public override string ToString() => Describe();
}
