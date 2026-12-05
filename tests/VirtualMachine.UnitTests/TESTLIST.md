## Список тестов


# Базовые операции


- [x] Ноль операций — корректная работа
- [x] `Push 10`, `Print` — output: `10\n`
- [x] `Push 10`, `Push 10`, `Add`, `Print` — output: `20\n`
- [x] `Push 10`, `Push 3`, `Sub`, `Print` — output: `7\n`
- [x] `Push 10`, `Push 5`, `Mul`, `Print` — output: `50\n`
- [x] `Push 20`, `Push 5`, `Div`, `Print` — output: `4\n`
- [x] `Push 17`, `Push 5`, `Mod`, `Print` — output: `2\n`
- [x] `Push 5`, `Neg`, `Print` — output: `-5\n`
- [x] `Push 42`, `Pop` — корректная работа (output пустой)


# Знаковая арифметика


- [x] `Push -7`, `Push 2`, `Div`, `Print` — output: `-3\n` (деление с округлением к нулю)
- [x] `Push 7`, `Push -2`, `Div`, `Print` — output: `-3\n`
- [x] `Push -7`, `Push 2`, `Mod`, `Print` — output: `-1\n` (знак остатка совпадает со знаком делимого)
- [x] `Push 7`, `Push -2`, `Mod`, `Print` — output: `1\n`


### Встроенные функции
- [x] `Push -5`, `Abs`, `Print` — output: `5\n`
- [x] `Push 7`, `Abs`, `Print` — output: `7\n`
- [x] `Push 16`, `Sqrt`, `Print` — output: `4\n`
- [x] `Push 17`, `Sqrt`, `Print` — output: `4\n`
- [x] `Push 0`, `Sqrt`, `Print` — output: `0\n`
- [x] `Push int.MaxValue`, `Sqrt`, `Print` — output: `46340\n`
- [x] `Push 5`, `Push 3`, `Min`, `Print` — output: `3\n`
- [x] `Push 3`, `Push 5`, `Max`, `Print` — output: `5\n`
- [x] `Push -12`, `Push -4`, `Push 7`, `Push 3`, `Max 4`, `Print` — output: `7\n`
- [x] `Push 3`, `Push 3`, `Min`, `Print` — output: `3\n`
- [x] `Push 12`, `Push -4`, `Push 7`, `Push 3`, `Min 4`, `Print` — output: `-4\n`
- [x] `Push 42`, `Min 1`, `Print` — output: `42\n`
- [x] `Push 3`, `Push 3`, `Max`, `Print` — output: `3\n`


# Составные выражения


- [x] `Push 16`, `Sqrt`, `Push -5`, `Abs`, `Min`, `Print` — output: `4\n`
- [x] `Push 3`, `Push 5`, `Min`, `Push 4`, `Max`, `Print` — output: `4\n`
- [x] `Push 7`, `Push 2`, `Div`, `Push 7`, `Push 2`, `Mod`, `Add`, `Print` — output: `4\n`


# Ввод (Read)


- [x] Ввод `5`: `Read`, `Print` — output: `5\n`
- [x] Ввод `10 3`: `Read`, `Read`, `Sub`, `Print` — output: `7\n`
- [x] Ввод с разделителями из пробелов, табуляций и переводов строк
- [x] Ввод отрицательного числа: `-7`
- [x] Ввод со знаком `+`: `+7`
- [x] Пустой ввод (ошибка): `Read` — `VirtualMachineException`, `Unexpected end of input.`
- [x] Ввод закончился раньше, чем выполнены все `Read` (ошибка)
- [x] Нечисловой ввод (ошибка): `abc` — `Invalid integer input 'abc'.`
- [x] Число вне диапазона `int` (ошибка): `2147483648`


# Ошибки: переполнения, stack underflow, деление на ноль


- [x] `Push 10`, `Push 0`, `Div` — ошибка `VirtualMachineException`
- [x] `Push 10`, `Push 0`, `Mod` — ошибка `VirtualMachineException`
- [x] `Push int.MaxValue`, `Push 1`, `Add` — ошибка `VirtualMachineException`
- [x] `Push int.MinValue`, `Push 1`, `Sub` — ошибка `VirtualMachineException`
- [x] `Push int.MaxValue`, `Push 2`, `Mul` — ошибка `VirtualMachineException`
- [x] `Push int.MinValue`, `Push -1`, `Div` — ошибка `VirtualMachineException`
- [x] `Push int.MinValue`, `Push -1`, `Mod` — ошибка `VirtualMachineException`
- [x] `Push -100`, `Sqrt` — ошибка `VirtualMachineException`
- [x] `Print` (пустой стек) — ошибка `VirtualMachineException`
- [x] `Add` с одним значением в стеке — ошибка `VirtualMachineException`, `Stack underflow`
- [x] `Push int.MinValue`, `Neg` — ошибка `VirtualMachineException`
- [x] `Push int.MinValue`, `Abs` — ошибка `VirtualMachineException`
- [x] Неизвестный код операции — ошибка `VirtualMachineException`
- [x] Вывод, выполненный до ошибки, сохраняется: `Push 1`, `Print`, `Push 1`, `Push 0`, `Div` — output: `1\n`


# Исключения и контракты


- [x] `new VirtualMachine(null)` — `ArgumentNullException`
- [x] `new VirtualMachineException()` создаёт исключение с непустым сообщением
- [x] `new VirtualMachineException(message, inner)` сохраняет внутреннее исключение