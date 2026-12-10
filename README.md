# UtilityBills

Тема проєкту — «Комунальні платежі» (додаток А). Консольний застосунок на .NET 10 для обліку лічильників, нарахувань та розрахунку сум до сплати.

## Карта назв

| Роль у кістяку | У прикладі | Зразок «Комунальні платежі» | Ваш варіант |
| :--- | :--- | :--- | :--- |
| Основний тип | Card | Meter | Meter |
| Різновид 1 | OpenAnswerCard | SingleZoneMeter | SingleZoneMeter |
| Різновид 2 | ChoiceCard | DualZoneMeter | DualZoneMeter |
| Різновид 3 | NumericCard | StandingChargeMeter | StandingChargeMeter |
| Спільна дія | Check(given) | CalculateBill(reading) | CalculateBill(reading) |
| Набір записів | List<Card> deck | List<Meter> meters | List<Meter> meters |
| Сховище | ICardStorage | IMeterStorage | IMeterStorage |
| Порядок перебору | IReviewStrategy | IBillingOrder | IBillingOrder |
| Підсумок | SessionSummary | MonthlySummary | MonthlySummary |
| Різновид 4 (ЛР 8) | TrueFalseCard | ThreeZoneMeter | ThreeZoneMeter |