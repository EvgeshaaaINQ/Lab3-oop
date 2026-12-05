Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.Write("Введіть текст: ");
string text = Console.ReadLine() ?? "";

Console.Write("Скільки слів видалити (X): ");
if (!int.TryParse(Console.ReadLine(), out int x) || x < 0)
{
    Console.WriteLine("Некоректне число.");
    return;
}

string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

string result = "";
for (int i = x; i < words.Length; i++)
{
    result += words[i];
    if (i < words.Length - 1)
    {
        result += " ";
    }
}

Console.WriteLine($"Результат: {result}");