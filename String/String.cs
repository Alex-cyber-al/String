using System;
class Program
{   static void Main()
    {
        string[] fruits = new string[5];
        fruits[0] = "Apple";
        fruits[1] = "Banana";
        fruits[2] = "Cherry";
        fruits[3] = "Grape";
        fruits[4] = "Mango";
        Console.WriteLine("Array elements:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }
    }
}






