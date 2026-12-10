## ЛР 2
- Додано карту назв до `README.md` для теми «Комунальні платежі».
- Реалізовано клас `Meter` у `Meters/Meter.cs` з конструкторами, методом `CalculateBill(string given)` та `ToString()`.
- Реалізовано збір списку `List<Meter>`, виведення через `StringBuilder` одним `Console.Write` і опитування в циклі у `Program.cs`.
- Досліди порівняння рядків: `Trim()` прибирає пробіли на початку та в кінці рядка; `StringComparison.CurrentCultureIgnoreCase` враховує мовні правила та ігнорує регістр, а `StringComparison.Ordinal` виконує суворе посимвольне порівняння. Для теми «Комунальні платежі» (перевірка числових показань, кодів або назв послуг із можливими зайвими пробілами чи різним регістром) доречніше поєднувати `.Trim()` з `StringComparison.CurrentCultureIgnoreCase` (або для точних кодів/ідентифікаторів — `StringComparison.Ordinal`).
