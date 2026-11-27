# Журнал архітектурних та рефакторингових рішень (ADR)

## ADR-01: Збереження bug-for-bug еквівалентності у `ResultTable.Rank` та `ImportTeams`
- **Контекст:** під час аудиту виявлено падіння `NullReferenceException` при `teams == null`, поглинання винятків у `ImportTeams` та нумерацію місць `place++` після нічиїх.
- **Рішення:** у межах СР 2 поведінку не змінювати, щоб зберегти 100% сумісність із еталоном `out-before.txt`. Логічні дефекти зафіксувати маркерами `// TODO TD-01 .. TD-06` у коді та винести в `docs/debt.md`.

## ADR-02: Виділення об'єкта параметрів `RankOptions` із швом `TodayProvider`
- **Контекст:** метод `ResultTable.Rank` мав 4 параметри та залежав від `DateTime.Today` (перевірка дати `01.08.2024` для статусу `DNF`).
- **Рішення:** застосовано прийом `R11 (Introduce Parameter Object)` — створено `RankOptions` зі властивістю `Func<DateTime> TodayProvider`, зберігши перевантаження `Rank(teams, winPoints, round, showDisqualified)` для зворотної сумісності.

## ADR-03: Декомпозиція модуля-донора `ResultTable.Rank`
- **Контекст:** метод `Rank` мав `CC = 16`, `71 LOC` і продубльований 3-рівневий булевий вираз сортування.
- **Рішення:** застосовано `R03 (Extract Variable)` (`hasMorePoints`, `hasBetterGoalDiff`, `hasMoreWins`), `R15 (Replace Temp with Query)` (`Participant.GoalDifference`) та `R01 (Extract Method)` (`IsStrictlyBetter`, `CalculatePoints`, `SortParticipants`, `BuildActiveRows`, `AppendDisqualifiedRows`). `CC` знизилася з `16` до `3`.

## ADR-04: Залишення `MatchService.ChangeStatus` (`CC = 9`) у технічному боргу
- **Контекст:** `ChangeStatus` реалізує машину станів матчу на конструкції `switch`.
- **Рішення:** залишити поточну структуру до впровадження таблиці переходів (`R08`) у межах ЛР 8, оскільки середня складність проєкту вже знижена до `3,21`, а максимальна знизилася на `43,8%` (з `16` до `9`).
