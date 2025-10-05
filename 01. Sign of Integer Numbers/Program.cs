
int n = int.Parse(Console.ReadLine());

NumberSign(n);

static void NumberSign(int n)
{
    if (n > 0)
    {
        Console.WriteLine($"The number {n} is positive.");
    }
    else if (n == 0)
    {
        Console.WriteLine($"The number {n} is zero.");
    }
    else if (n < 0)
    {
        Console.WriteLine($"The number {n} is negative.");
    }
}