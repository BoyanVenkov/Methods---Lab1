int sideA = int.Parse(Console.ReadLine());
int sideB = int.Parse(Console.ReadLine());

Console.WriteLine(Area(sideA, sideB)); ;
static int Area(int sideA, int sideB)
{
    int triangleArea = sideA * sideB;
    return triangleArea;


}