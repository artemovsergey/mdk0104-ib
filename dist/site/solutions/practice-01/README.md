# Эталон практики 1-p1

Эталонное решение практической работы «Работа с типами данных и
преобразованиями». Проверяет разбор строк, денежные вычисления в `decimal`,
nullable-скидку и защиту от переполнения.

## Состав

```text
practice-01/
├─ CatalogOrder.slnx
├─ src/
│  ├─ CatalogOrder/          библиотека расчётов
│  └─ OrderApp/              консольное приложение
├─ tests/
│  └─ CatalogOrder.Tests/    51 приёмочный тест
├─ starter/
│  └─ CatalogOrder/          стартовый код с TODO
└─ check-variants.sh         прогон пятнадцати наборов
```

## Контракт

Класс `CatalogOrder.OrderCalculator`:

| Метод | Назначение |
|---|---|
| `TryParseQuantity(string?, out int)` | целое от 1 до 1000 |
| `TryParsePrice(string?, out decimal)` | неотрицательная цена |
| `ParseDiscount(string?)` | `0..100` или `null` |
| `CalculateTotal(int, decimal, decimal)` | итог со скидкой, округление до копеек |
| `AddQuantities(int, int)` | сложение с `checked` |
| `FormatTotal(decimal)` | строка с двумя знаками после точки |

Приложение `OrderApp` принимает три аргумента: количество, цену и скидку.
Успех — `OK <итог>` и код 0. Ошибка ввода — `ERR quantity`, `ERR price` или
`ERR discount` и код 2. Неверное число аргументов — `ERR args` и код 3.

## Команды

```bash
dotnet test CatalogOrder.slnx --nologo
dotnet run --project src/OrderApp -- 3 199.90 10
bash check-variants.sh
```

Ожидаемый результат:

```text
Passed! - Failed: 0, Passed: 51, Skipped: 0, Total: 51
OK 539.73
```

`check-variants.sh` печатает пятнадцать строк `OK` и завершается кодом 0.

## Красный прогон на стартовом коде

Скопируйте стартовую реализацию поверх рабочей:

```bash
cp starter/CatalogOrder/OrderCalculator.cs \
  src/CatalogOrder/OrderCalculator.cs
dotnet test CatalogOrder.slnx --nologo
```

Ожидаемый результат: `Failed: 35, Passed: 16, Total: 51`. Часть тестов на
неверный ввод проходит на заглушках, поэтому красными становятся не все 51.
Верните эталонную реализацию из системы контроля версий после проверки.

## Проверка вариантов

`check-variants.sh` содержит те же пятнадцать наборов, что и таблица
вариантов в практике, и сравнивает вывод приложения с ожидаемым. Скрипт
запускается после `dotnet build`, потому что использует `--no-build`.
