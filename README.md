# Python++

Цель проекта: интерпретатор языка Python++ со своей стековой виртуальной машиной. Парсер строит AST, отдельный модуль кодогенерации переводит его в байт-код VM.

- Язык реализации: C#
- Среда выполнения: .NET 10
- Редактор кода: Visual Studio Code

Описание языка: [docs/specification.md](docs/specification.md).

## Структура

| Проект | Назначение |
| --- | --- |
| `src/Lexems` | лексический анализатор |
| `src/Ast` | узлы AST и интерфейс `IAstVisitor` |
| `src/Parser` | рекурсивный парсер, строящий AST |
| `src/VmCodegen` | кодогенерация AST в инструкции VM |
| `src/VirtualMachine` | стековая виртуальная машина |
| `src/Interpreter` | консольное приложение `interpreter` и `InterpreterFacade` |
| `tests/*` | модульные и приёмочные тесты |

Конвейер: `Lexems → Parser → Ast → VmCodegen → VirtualMachine`.

## Сборка и запуск

```bash
dotnet build
dotnet run --project src/Interpreter -- <файл>
```

Либо запуск собранного файла: `src/Interpreter/bin/Debug/net10.0/interpreter <файл>`.

Интерпретатор читает программу из файла, ввод — из stdin (функция `readInt()`), а результат пишет в stdout. При любой ошибке разбора или выполнения он печатает сообщение в stderr и завершается с кодом `1`; при успехе код равен `0`.

Пример с вводом (PowerShell):

```powershell
"2 3" | dotnet run --project src/Interpreter -- program.ppp
```

Пример с вводом (bash):

```bash
echo "2 3" | dotnet run --project src/Interpreter -- program.ppp
```

## Тесты

```bash
dotnet test
```

Приёмочные тесты используют стабильный API `InterpreterFacade`; часть из них запускает интерпретатор отдельным процессом, подаёт данные в stdin и проверяет stdout, stderr и код возврата.

Тесты с отчётом о покрытии: `scripts/run-tests-with-coverage` (Linux/macOS) или `scripts/run-tests-with-coverage.ps1` (Windows).