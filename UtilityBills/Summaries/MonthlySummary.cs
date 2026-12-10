namespace UtilityBills.Summaries;

/// <summary>Підсумок нарахувань за місяць за всіма лічильниками.</summary>
public class MonthlySummary
{
    public int TotalMeters { get; set; }
    public int MatchedCount { get; set; }
    public decimal TotalAmount { get; set; }

    public string FormatReport() =>
        $"Підсумок за місяць: лічильників — {TotalMeters}, збігів із контролем — {MatchedCount}, загальна сума до сплати — {TotalAmount:F2} грн.";
}