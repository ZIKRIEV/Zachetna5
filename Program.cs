using System;
namespace TextAnalyzer;
internal class Program
{
    private static void Main()
    {
        while (true)
        {
            Console.WriteLine("=== TextAnalyzer ===");
            Console.WriteLine("1. Подсчитать символы");
            Console.WriteLine("2. Подсчитать слова");
            Console.WriteLine("3. Перевести в верхний регистр");
            Console.WriteLine("4. Перевести в нижний регистр");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
            if (Console.ReadLine() == "0") return;
            Console.WriteLine("Функция пока не реализована.\n");
        }
    }
}
