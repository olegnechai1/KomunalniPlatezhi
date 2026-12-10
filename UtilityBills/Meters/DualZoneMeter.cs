namespace UtilityBills.Meters;

/// <summary>Двозонний лічильник з денним та нічним тарифами.</summary>
public class DualZoneMeter : Meter
{
    public decimal DayTariff { get; set; }
    public decimal NightTariff { get; set; }
    public decimal NightShare { get; set; } = 0.3m;

    public DualZoneMeter()
    {
        Category = "Двозонний";
    }

    public DualZoneMeter(int id, string name, string expectedValue, decimal dayTariff, decimal nightTariff, decimal nightShare = 0.3m)
        : base(id, name, expectedValue)
    {
        Category = "Двозонний";
        DayTariff = dayTariff;
        NightTariff = nightTariff;
        NightShare = nightShare;
    }

    public override decimal CalculateMonthlyCharge(decimal consumption)
    {
        var nightConsumption = consumption * NightShare;
        var dayConsumption = consumption - nightConsumption;
        return dayConsumption * DayTariff + nightConsumption * NightTariff;
    }

    public decimal CalculateAmount(decimal dayReading, decimal nightReading) =>
        dayReading * DayTariff + nightReading * NightTariff;
}