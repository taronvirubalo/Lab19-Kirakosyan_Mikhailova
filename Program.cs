string text = "я изучаю c#";

Console.WriteLine($"Исходная строка: [{text}]");

string cleanedText = text.Trim();

Console.WriteLine($"После Trim: [{cleanedText}]");
Console.WriteLine($"Верхний регистр: {cleanedText.ToUpper()}");
Console.WriteLine($"Нижний регистр: {cleanedText.ToLower()}");