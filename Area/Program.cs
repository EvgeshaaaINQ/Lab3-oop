Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Площу якої фігури обчислити?");
Console.WriteLine("1. Квадрат");
Console.WriteLine("2. Круг");
Console.WriteLine("3. Прямокутник");
Console.WriteLine("4. Трикутник");

string? choice = Console.ReadLine();

switch (choice)
{
    case "1":
    {
        double side = ReadDouble("Введіть сторону: ");
        Console.WriteLine($"Площа квадрата = {side * side}");
        break;
    }
    case "2":
    {
        double r = ReadDouble("Введіть радіус: ");
        Console.WriteLine($"Площа круга = {Math.PI * r * r}");
        break;
    }
    case "3":
    {
        double a = ReadDouble("Введіть першу сторону: ");
        double b = ReadDouble("Введіть другу сторону: ");
        Console.WriteLine($"Площа прямокутника = {a * b}");
        break;
    }
    case "4":
    {
        double baseLen = ReadDouble("Введіть основу: ");
        double height = ReadDouble("Введіть висоту: ");
        Console.WriteLine($"Площа трикутника = {baseLen * height / 2}");
        break;
    }
    default:
    {
        Console.WriteLine("Невірний вибір.");
        break;
    }
}

// Читає число, приймає і крапку, і кому (2.5 або 2,5)
static double ReadDouble(string message)
{
    while (true)
    {
        Console.Write(message);
        string input = (Console.ReadLine() ?? "").Replace(',', '.');
        if (double.TryParse(input, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out double value))
        {
            return value;
        }
        Console.WriteLine("Некоректне число, спробуйте ще раз.");
    }
}