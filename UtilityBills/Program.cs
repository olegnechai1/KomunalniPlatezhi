using System.Text;
using UtilityBills.Meters;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Комунальні платежі");

var meters = new List<Meter>
{
    new Meter(1, "Електроенергія (однозонний лічильник, кВт·год)", "150") { Category = "Електроенергія" },
    new Meter(2, "Газ (оплата за спожитий об'єм, м³)", "45") { Category = "Газ" },
    new Meter(3, "Водопостачання (контрольне значення, м³)", "12") { Category = "Вода" }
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