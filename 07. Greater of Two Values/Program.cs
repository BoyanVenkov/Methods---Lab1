string type = Console.ReadLine();


BiggestType(type);
static void BiggestType(string type)
{
    if (type == "int")
    { 
        int numA = int.Parse(Console.ReadLine());
        int numB = int.Parse(Console.ReadLine());

        if (numA > numB)
        {
            Console.WriteLine(numA);
        }
        else 
        {
            Console.WriteLine(numB);
        }

    }
    if (type == "char")
    {
        char charA = char.Parse(Console.ReadLine());
        char charB = char.Parse(Console.ReadLine());

        if (charA > charB)
        {
            Console.WriteLine(charA);
        }
        else
        {
            Console.WriteLine(charB);
        }

    }
    if (type == "string")
    {
        string textA = Console.ReadLine();
        string textB = Console.ReadLine();

        if (textA.CompareTo(textB)>0)
        {
            Console.WriteLine(textA);
        }
        else
        {
            Console.WriteLine(textB);
        }

    }




}