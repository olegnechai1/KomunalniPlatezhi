namespace UtilityBills.Contracts;

/// <summary>Контракт для об'єктів обліку, які підтримують перевірку показань та розрахунок нарахувань.</summary>
public interface IBillableMeter
{
    bool CalculateBill(string given);
    decimal CalculateMonthlyCharge(decimal consumption);
}