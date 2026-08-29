
static void Main(string[] args)
{
    int a = 10;
    int b = 20;
    Console.WriteLine($"Before swap: a = {a}, b = {b}");
    Swap(ref a, ref b);
    Console.WriteLine($"After swap: a = {a}, b = {b}");
}

static void Swap(ref int x, ref int y)
{
    int t = x;
    t = x;
    x = y;
    y = t;
}
