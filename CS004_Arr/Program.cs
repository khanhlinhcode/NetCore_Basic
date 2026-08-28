// Console.WriteLine("Hello, World!");
// mảng là cấu trúc dữ liệu lưu trữ cái tập hợp các phần tử có cùng kiểu dữ liệu
// string singvien1 ="nguyen van a";
// string singvien2 ="nguyen van b";
// string singvien3 = "nguyen van c";

// Console.WriteLine("singvien1 = {0}",singvien1);
// Console.WriteLine("singvien2 = {0}",singvien2);
// Console.WriteLine("singvien3 = {0}",singvien3);

// array
// string[] ds;
// ds = new string[3];
// ds[0]  = "nguyen van a";
// ds[1]  = "nguyen van b";
// ds[2] = "nguyen van c"; 
// for(int i = 0; i < ds.Length; i++)
// {
//     Console.WriteLine(ds[i]);
// }
// int[] mangsonguyen;
// string[] mang1 = {"a", "b", "c"};
// double[] mang2 = {1.1, 2.2, 3.3};
// mangsonguyen = new int[3] { 1, 2, 0 };
// mangsonguyen[0] = 1;
// mangsonguyen[1] = 2;
// mangsonguyen[2] = 0;

// int[] numbers = { 1, 2, 3, 4, 5 };
// for(int i = 0; i < numbers.Length; i++)
// {
//     Console.WriteLine(numbers[i]);
// }

// foreach(int number in numbers)
// {
//     Console.WriteLine("number = {0}", number);
// }
// int[] numbers = { 1, 2, 3, 4, 5 };
// Console.WriteLine("mang numbers co {0} phan tu", numbers.Length);
// Console.WriteLine("max = {0}", numbers.Min());
// Console.WriteLine("min = {0}", numbers.Max());
double[,] numbers = new double[2, 3] { { 1.1, 2.2, 3.3 }, { 4.4, 5.5, 6.6 } };
int hang = 2;
int cot = 3;

for (int i = 0; i < hang; i++)
{
    for (int j = 0; j < cot; j++)
    {
        Console.Write(numbers[i, j]);
        Console.Write(" ");
    }
    Console.WriteLine();
}