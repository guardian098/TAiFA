# Список тестов


## Генерация инструкций
- [x] `print(42);` — `Push 42`, `Print`
- [x] Сложение: `2 + 3` — `Push 2`, `Push 3`, `Add`, `Pop`
- [x] Вычитание: `5 - 3` — `Push 5`, `Push 3`, `Sub`, `Pop`
- [x] Умножение: `3 * 4` — `Push 3`, `Push 4`, `Mul`, `Pop`
- [x] Деление: `20 / 5` — `Push 20`, `Push 5`, `Div`, `Pop`
- [x] Остаток: `17 % 5` — `Push 17`, `Push 5`, `Mod`, `Pop`
- [x] Унарный плюс: `+5` — `Push 5`, `Pop`
- [x] Унарный минус: `-5` — `Push 5`, `Neg`, `Pop`
- [x] `sqrt(16)` — `Push 16`, `Sqrt`, `Pop`
- [x] `abs(-5)` — `Push 5`, `Neg`, `Abs`, `Pop`
- [x] `min(3, 5)` — `Push 3`, `Push 5`, `Min`, `Pop`
- [x] `max(3, 5)` — `Push 3`, `Push 5`, `Max`, `Pop`
- [x] `print(min(9, 3, 7, -2))` — `Push 9`, `Push 3`, `Push 7`, `Push -2`, `Min 4`, `Print`
- [x] `readInt()` — `Read`, `Pop`
- [x] Вложенные вызовы в `print` — аргументы вычисляются слева направо
- [x] Несколько `print` подряд — инструкции идут в порядке инструкций AST
- [x] Вложенное бинарное выражение `1 - (2 * 3)` — порядок операндов
- [x] Двойной унарный оператор `-(-5)` — `Neg`, `Neg`


## Краевые случаи
- [x] `Generate(null)` — `ArgumentNullException`
- [x] Неизвестное имя функции — `ArgumentException`
- [x] Недопустимое значение `BinaryOperator` — `ArgumentOutOfRangeException`
- [x] Пустой `main` — пустой список инструкций
- [x] Повторный `Generate` на одном экземпляре — список инструкций сбрасывается