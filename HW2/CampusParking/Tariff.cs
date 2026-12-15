namespace CampusParking;

public static class Tariff
{
    public const int FreeMinutes = 20;
    public const int UnitMinutes = 30;
    public const decimal UnitRate = 15m;
    public const decimal MaxFee = 160m;

    public static decimal FeeFor(int minutes)
    {
        if (minutes < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minutes));
        }

        if (minutes <= FreeMinutes)
        {
            return 0m;
        }

        int billableUnits = minutes / UnitMinutes;
        if (minutes % UnitMinutes != 0)
        {
            billableUnits++;
        }

        decimal fee = billableUnits * UnitRate;
        return Math.Min(fee, MaxFee);
    }
}
