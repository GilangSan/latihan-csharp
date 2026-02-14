using System;

class FormatNumber
{
    static void Main()
    {
        string unFormatNumber = Console.ReadLine()!;

        string reversedNumber = (char) unFormatNumber.Reverse();
        Console.WriteLine(reversedNumber.Insert(3, "."));
    }
}