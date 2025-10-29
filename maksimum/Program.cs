using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Test funkcji max:");

        TestAll(5, 3);
        TestAll(3, 10);
        TestAll(7, 7);

        
    }
    static int MaxIfElse(int a, int b)
    {
        if (a > b)
        {
            return a;
        }
        else
        {
            return b;
        }
    }
    static int MaxWithoutElse(int a, int b)
    {
        if (a > b)
        {
            return a;
        }
            return b;
        }
    static int MaxTernary(int a, int b)
    {
        return (a > b) ? a : b;
    }


    static void TestAll(int a, int b)
    {
        Console.WriteLine($"Dla wartosci a={a}, b={b}:");
        Console.WriteLine($"MaxIfElse = {MaxIfElse(a, b)}");
        Console.WriteLine($"MaxWithoutElse = {MaxWithoutElse(a, b)}");
        Console.WriteLine($"MaxTernary = {MaxTernary(a, b)}");
        
    }
}