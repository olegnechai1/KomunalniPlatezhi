namespace UtilityBills.Meters;

/// <summary>Лічильник з фіксованою щомісячною абонплатою.</summary>
public class StandingChargeMeter : Meter
{
    public decimal Tariff { get; set; }
    public decimal StandingCharge { get; set; }

    public StandingChargeMeter()
    {
        Category = "З абонплатою";
    }

    public StandingChargeMeter(int id, string name, string expectedValue, decimal tariff, decimal standingCharge)
        : base(id, name, expectedValue)
    {
        Category = "З абонплатою";
        Tariff = tariff;
        StandingCharge = standingCharge;
    }

    public override decimal CalculateMonthlyCharge(decimal consumption) =>
        consumption * Tariff + StandingCharge;

    public decimal CalculateAmount(decimal reading) => CalculateMonthlyCharge(reading);
}