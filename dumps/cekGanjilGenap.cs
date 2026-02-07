using System;

class GanjilGenapCheck
{
    public static void Main()
    {
        Console.Clear();
        Console.WriteLine("Ganjil / Genap Checker\n");
        Console.Write("Masukkan nilai: ");
        try
        {
            int nilai = int.Parse(Console.ReadLine() ?? "0");
            bool result = checker(nilai);
            Console.Clear();
            Console.Write("Nilainya adalah: ");
            Console.WriteLine(result ? "Genap" : "Ganjil");
            back("", false);
        }
        catch (FormatException)
        {
            back("Format nilai salah!");
        }
    }

    private static bool checker(int nilai)
    {
        nilai %= 2;
        return nilai == 1 ? false : true;
    }

    private static void back(string message = "", bool clear = true)
    {
        if(clear) Console.Clear();
        Console.WriteLine($"{message}\n\nTekan apa saja untuk kembali.");
        Console.ReadKey();
        Main();
    }
}