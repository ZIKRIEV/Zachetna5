using System;

// Подсчёт слов по пробельным разделителям.
internal static class WordCounter { public static int Count(string text) => text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length; }
