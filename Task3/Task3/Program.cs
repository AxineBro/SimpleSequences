using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите программу:");
        Console.WriteLine("1 - Четные числа через одно");
        Console.WriteLine("2 - Подсчет перемен знаков");
        Console.Write("Ваш выбор (1 или 2): ");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                RunEvenNumbersProgram();
                break;
            case "2":
                RunSignChangesProgram();
                break;
            default:
                Console.WriteLine("Неверный выбор. Запускается программа 1 по умолчанию.");
                RunEvenNumbersProgram();
                break;
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    static List<int> SafeNumberInput(string prompt)
    {
        Console.WriteLine(prompt);

        List<int> numbers = new List<int>();
        bool sequenceEnded = false;
        int consecutiveErrors = 0;
        const int maxConsecutiveErrors = 5;

        try
        {
            while (!sequenceEnded && consecutiveErrors < maxConsecutiveErrors)
            {
                Console.Write("Введите число: ");
                string input = Console.ReadLine();

                if (input == null)
                {
                    Console.WriteLine("Обнаружен конец ввода. Завершение ввода.");
                    break;
                }

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ошибка: Введена пустая строка. Пожалуйста, введите число.");
                    consecutiveErrors++;
                    continue;
                }

                string trimmedInput = input.Trim();

                if (trimmedInput == "." || trimmedInput == ",")
                {
                    Console.WriteLine("Ошибка: Введен только разделитель. Пожалуйста, введите корректное число.");
                    consecutiveErrors++;
                    continue;
                }

                bool parseSuccess = double.TryParse(trimmedInput,
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out double number);

                if (!parseSuccess)
                {
                    Console.WriteLine($"Ошибка: '{trimmedInput}' не является числом. Пожалуйста, введите корректное число.");
                    consecutiveErrors++;
                    continue;
                }

                if (number < int.MinValue || number > int.MaxValue)
                {
                    Console.WriteLine($"Ошибка: Число {number} выходит за пределы диапазона int.");
                    consecutiveErrors++;
                    continue;
                }

                if (number % 1 != 0)
                {
                    Console.WriteLine($"Ошибка: Введено дробное число {number}. Пожалуйста, введите целое число.");
                    consecutiveErrors++;
                    continue;
                }

                int intNumber = (int)number;

                if (intNumber == 0 && trimmedInput == "0")
                {
                    sequenceEnded = true;
                    Console.WriteLine("Обнаружен признак конца последовательности (0).");
                }
                else if (intNumber == 0)
                {
                    Console.WriteLine($"Ошибка: Введено число {number}, которое преобразовалось в 0. Введите целое число или 0 для завершения.");
                    consecutiveErrors++;
                    continue;
                }
                else
                {
                    numbers.Add(intNumber);
                    consecutiveErrors = 0;
                }
            }

            if (consecutiveErrors >= maxConsecutiveErrors)
            {
                Console.WriteLine("Слишком много ошибок ввода. Ввод завершен.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Неожиданная ошибка при вводе: {ex.Message}");
        }

        return numbers;
    }

    static void RunEvenNumbersProgram()
    {
        Console.WriteLine("\n=== Программа 1: Четные числа через одно ===");

        List<int> numbers = SafeNumberInput("Введите последовательность чисел (0 - признак конца):");

        if (numbers.Count == 0)
        {
            Console.WriteLine("Последовательность пуста. Нет чисел для обработки.");
            return;
        }

        Console.WriteLine($"\nВведенная последовательность: {string.Join(" ", numbers)}");

        List<int> evenNumbers = new List<int>();
        foreach (int num in numbers)
        {
            if (num % 2 == 0)
            {
                evenNumbers.Add(num);
            }
        }

        if (evenNumbers.Count == 0)
        {
            Console.WriteLine("В последовательности нет четных чисел.");
            return;
        }

        Console.WriteLine($"Все четные числа: {string.Join(" ", evenNumbers)}");

        Console.Write("Результат: ");
        bool first = true;
        for (int i = 1; i < evenNumbers.Count; i += 2)
        {
            if (!first)
            {
                Console.Write(" ");
            }
            Console.Write(evenNumbers[i]);
            first = false;
        }

        if (first)
        {
            Console.Write("нет чисел для вывода (только одно четное число в последовательности)");
        }
        Console.WriteLine();
    }

    static void RunSignChangesProgram()
    {
        Console.WriteLine("\n=== Программа 2: Подсчет перемен знаков ===");

        List<int> numbers = SafeNumberInput("Введите последовательность целых чисел (0 - признак конца):");

        if (numbers.Count == 0)
        {
            Console.WriteLine("Последовательность пуста. Нет чисел для обработки.");
            return;
        }

        Console.WriteLine($"\nВведенная последовательность: {string.Join(" ", numbers)}");

        int signChanges = CountSignChanges(numbers);

        Console.WriteLine($"Количество перемен знаков: {signChanges}");
    }

    static int CountSignChanges(List<int> numbers)
    {
        if (numbers.Count < 2)
        {
            Console.WriteLine("Для подсчета перемен знаков нужно как минимум 2 числа.");
            return 0;
        }

        int signChanges = 0;
        int previousSign = Math.Sign(numbers[0]);

        for (int i = 1; i < numbers.Count; i++)
        {
            int currentSign = Math.Sign(numbers[i]);

            if (currentSign != 0 && previousSign != 0 && currentSign != previousSign)
            {
                signChanges++;
            }

            if (currentSign != 0)
            {
                previousSign = currentSign;
            }
        }

        return signChanges;
    }
}