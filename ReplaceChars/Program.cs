Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.Write("Введіть текст: ");
string text = Console.ReadLine() ?? "";

char[] chars = text.ToCharArray();

for (int i = 0; i < chars.Length; i++)
{
    int position = i + 1; // нумерація символів з 1

    if (position % 15 == 0)
    {
        chars[i] = '?';
    }
    else if (position % 3 == 0)
    {
        chars[i] = 'X';
    }
    else if (position % 5 == 0)
    {
        chars[i] = '9';
    }
}

Console.WriteLine($"Результат: {new string(chars)}");