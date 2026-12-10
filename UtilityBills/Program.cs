using System.Text;
using UtilityBills.Meters;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Комунальні платежі");

var meters = new List<Meter>
{
    new SingleZoneMeter(1, "Електроенергія (однозонний лічильник, кВт·год)", "150", 4.32m),
    new DualZoneMeter(2, "Електроенергія день/ніч (кВт·год)", "200", 4.32m, 2.16m),
    new StandingChargeMeter(3, "Газ (спожитий об'єм, м³)", "45", 7.96m, 35.00m)
};

Console.WriteLine($"Лічильників у списку: {meters.Count}.");

var list = new StringBuilder();
foreach (var meter in meters)
{
    list.AppendLine($"  {meter}");
}
Console.Write(list.ToString());

foreach (var meter in meters)
{
    Console.WriteLine();
    Console.WriteLine(meter.Name);
    Console.Write("Введіть значення: ");
    var given = Console.ReadLine() ?? "";
    Console.WriteLine(meter.CalculateBill(given)
        ? "Значення збігається."
        : $"Не збігається. Очікуване значення: {meter.ExpectedValue}");
}