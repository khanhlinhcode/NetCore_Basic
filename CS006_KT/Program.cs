// tính kế thừa A ,B -> B kế thừa A 
//  A Là cơ sở và là lớp cha
//  B Là lớp dẫn xuất và là lớp con
// class B : A
// { }
class Animal
{
    public int Legs { get; set; }
    public float Weight { get; set; }

    public void ShowLegs()
    {
        Console.WriteLine($"Legs: {Legs}");
    }
    class Cat : Animal
    {
        public string Food;
        public Cat()
        {
            this.Legs = 4;
            this.Food = "Mouse ";
        }
        public void Eat()
        {
            Console.WriteLine($"Cat is eating {Food}");
        }
 
    }
}

class Program
{
    static void Main(string[] args)
    {
        Cat cat = new Cat();
        cat.ShowLegs();
        cat.Eat();
    }
}