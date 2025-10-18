using System;

public static class ColorConsole
{
    /// <summary>
    /// Belirtilen renkte tek satırlık bir metin yazar.
    /// </summary>
    public static void WriteLine(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    /// <summary>
    /// Satır sonu yapmadan, belirtilen renkte bir metin yazar.
    /// </summary>
    public static void Write(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }
}