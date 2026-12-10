namespace UtilityBills.Meters;

/// <summary>Однозонний лічильник з єдиним тарифом.</summary>
public class SingleZoneMeter : Meter
{
    public decimal Tariff { get; set; }

    public SingleZoneMeter()
    {
        Category = "Однозонний";
    }

    public SingleZoneMeter(int id, string name, string expectedValue, decimal tariff)
        : base(id, name, expectedValue)
    {
        Category = "Однозонний";
        Tariff = tariff;
    }

    public override decimal CalculateMonthlyCharge(decimal consumption) => consumption * Tariff;

    public decimal CalculateAmount(decimal reading) => CalculateMonthlyCharge(reading);
}