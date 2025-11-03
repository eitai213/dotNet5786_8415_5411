
using System;

partial class Program
{
    private static void Main(string[] args)
    {
        Welcome8415();
        Welcome5411();
        Console.ReadKey();
    }

    private static void Welcome8415()
    {
        Console.WriteLine("Hello, What is your name?");
        string name = Console.ReadLine(); 
        Console.WriteLine("Bye Bye", name);
    }

    static partial void Welcome5411();
}