using System;

namespace TextAnalyzer;

internal class Program
{
    private static void Main()
    {
        while (true)
        {
            ShowMenu();
            Console.Write("Выберите действие: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введите текст: ");
                    Console.WriteLine($"Количество символов: {CountCharacters(Console.ReadLine() ?? string.Empty)}");
                    break;
                case "2":
                    Console.Write("Введите текст: ");
                    Console.WriteLine($"Количество слов: {CountWords(Console.ReadLine() ?? string.Empty)}");
                    break;
                case "3":
                    Console.Write("Введите текст: ");
                    Console.WriteLine($"Результат: {ToUpperCase(Console.ReadLine() ?? string.Empty)}");
                    break;
                case "4":
                    Console.Write("Введите текст: ");
                    Console.WriteLine($"Результат: {ToLowerCase(Console.ReadLine() ?? string.Empty)}");
                    break;
                case "0":
                    Console.WriteLine("Программа завершена.");
                    return;
                default:
                    Console.WriteLine("Ошибка: неизвестный пункт меню.");
                    break;
            }
            Console.WriteLine();
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("=== TextAnalyzer ===");
        Console.WriteLine("1. Подсчитать символы");
        Console.WriteLine("2. Подсчитать слова");
        Console.WriteLine("3. Перевести в верхний регистр");
        Console.WriteLine("4. Перевести в нижний регистр");
        Console.WriteLine("0. Выход");
    }

    // Считает все символы, включая пробелы и знаки препинания.
    private static int CountCharacters(string text) => text.Length;

    // Считает непустые части строки, разделённые пробельными символами.
    private static int CountWords(string text) =>
        text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

    // Переводит буквы в верхний регистр.
    private static string ToUpperCase(string text) => text.ToUpperInvariant();

    // Переводит буквы в нижний регистр.
    private static string ToLowerCase(string text) => text.ToLowerInvariant();
}
