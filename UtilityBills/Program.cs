using System.Globalization;
using System.Text;
using UtilityBills.Contracts;
using UtilityBills.Meters;
using UtilityBills.Summaries;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Комунальні платежі");

List<IBillableMeter> billableMeters =
[
    new SingleZoneMeter(1, "Електроенергія (однозонний лічильник, кВт·год)", "150", 4.32m),
    new DualZoneMeter(2, "Електроенергія день/ніч (кВт·год)", "200", 4.32m, 2.16m, 0.3m),
    new StandingChargeMeter(3, "Газ (спожитий об'єм, м³)", "45", 7.96m, 35.00m)
];

Console.WriteLine($"Лічильників у списку: {billableMeters.Count}.");

var list = new StringBuilder();
foreach (var item in billableMeters)
{
    list.AppendLine($"  {item}");
}
Console.Write(list.ToString());

var summary = new MonthlySummary { TotalMeters = billableMeters.Count };

foreach (var item in billableMeters)
{
    if (item is not Meter meter)
    {
        continue;
    }

    Console.WriteLine();
    Console.WriteLine(meter.Name);
    Console.Write("Введіть значення: ");
    var given = Console.ReadLine() ?? "";

    var isMatch = meter.CalculateBill(given);
    if (isMatch)
    {
        summary.MatchedCount++;
    }

    Console.WriteLine(isMatch
        ? "Значення збігається."
        : $"Не збігається. Очікуване значення: {meter.ExpectedValue}");

    var normalized = given.Trim().Replace(',', '.');
    if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var consumption))
    {
        var charge = item.CalculateMonthlyCharge(consumption);
        summary.TotalAmount += charge;
        Console.WriteLine($"Нараховано до сплати: {charge:F2} грн");
    }
}

Console.WriteLine();
Console.WriteLine(summary.FormatReport());