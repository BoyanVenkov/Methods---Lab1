string input = Console.ReadLine();
int n = int.Parse(Console.ReadLine());

Counter(input, n);
static void Counter(string input, int n)
{
    for (int i = 1; i <= n; i++)
    {
        Console.Write($"{input}");


    }

}