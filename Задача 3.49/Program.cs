
Console.Write("Введите число от 1 до 2 * 3.14 + 1: ");
double y = Convert.ToDouble(Console.ReadLine());

double i;
i = 2 * 3.14 + 1;
double t;
t = (6 * y)/3.14;
double z = Math.Round(t, 0);
double p;
p = 360/3.14 * (y - (3.14/6) * z);
double k = Math.Round(p, 0);
double r;
r = (12 * y) % 2 * 3.14;
double m = Math.Round(r, 0);



if (y > 0 & y < i)
{
    Console.WriteLine($"Часы: {z}. Минуты: {k}. Угол: {m}.");
}
else
{
    Console.WriteLine($"Извините, вы не то ввели.");
}