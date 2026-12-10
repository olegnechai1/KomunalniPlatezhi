## ЛР 3
- Винесено інтерфейс `IBillableMeter` у `Contracts/IBillableMeter.cs` із методами перевірки показань та розрахунку щомісячного нарахування.
- Підключено інтерфейс до `Meter` та реалізовано поліморфний розрахунок (`override CalculateMonthlyCharge`) у `SingleZoneMeter`, `DualZoneMeter` і `StandingChargeMeter`.
- Оновлено `Program.cs` для роботи зі списком `List<IBillableMeter>` та виведення нарахованої суми до сплати.