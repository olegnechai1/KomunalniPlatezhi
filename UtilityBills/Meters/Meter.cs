namespace UtilityBills.Meters;

/// <summary>Лічильник комунальних послуг та базова логіка перевірки показань.</summary>
public class Meter
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string ExpectedValue { get; set; } = "";
    public string Category { get; set; } = "Комунальні послуги";

    public Meter() { }

    public Meter(int id, string name, string expectedValue)
    {
        Id = id;
        Name = name;
        ExpectedValue = expectedValue;
    }

    public bool CalculateBill(string given) =>
        string.Equals(given.Trim(), ExpectedValue.Trim(), StringComparison.CurrentCultureIgnoreCase);

    public override string ToString() => $"#{Id} [{Category}] {Name}";
}