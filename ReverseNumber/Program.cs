Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.Write("Введіть ціле число: ");
if (!long.TryParse(Console.ReadLine(), out long number))
{
    Console.WriteLine("Некоректне число.");
    return;
}

bool isNegative = number < 0;
if (isNegative)
{
    number = -number;
}

long reversed = 0;
while (number > 0)
{
    reversed = reversed * 10 + number % 10; // беремо останню цифру
    number = number / 10;                   // відкидаємо її
}

if (isNegative)
{
    reversed = -reversed;
}

Console.WriteLine($"Результат: {reversed}");