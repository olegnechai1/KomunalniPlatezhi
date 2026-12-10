namespace UtilityBills.Meters;

/// <summary>Двозонний лічильник з денним та нічним тарифами.</summary>
public class DualZoneMeter : Meter
{
    public decimal DayTariff { get; set; }
    public decimal NightTariff { get; set; }

    public DualZoneMeter()
    {
        Category = "Двозонний";
    }

    public DualZoneMeter(int id, string name, string expectedValue, decimal dayTariff, decimal nightTariff)
        : base(id, name, expectedValue)
    {
        Category = "Двозонний";
        DayTariff = dayTariff;
        NightTariff = nightTariff;
    }

    public decimal CalculateAmount(decimal dayReading, decimal nightReading) =>
        dayReading * DayTariff + nightReading * NightTariff;
}