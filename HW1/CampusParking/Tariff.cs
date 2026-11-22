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

        // Count started units for the whole stay. Use long so the sum cannot overflow.
        long units = ((long)minutes + UnitMinutes - 1) / UnitMinutes;
        return Math.Min(units * UnitRate, MaxFee);
    }
}
