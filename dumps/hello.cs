using System;
using System.Collections;
using System.Security.Cryptography.X509Certificates;

class ProgramOutput
{
    public static string name;
    public static ArrayList listChildren = [];

    public static char readKey()
    {
        ConsoleKeyInfo key = Console.ReadKey();
        return (char)key.Key;
    }

    public static void checkMenu()
    {
        Console.Clear();
        Console.WriteLine($"Nama: {name}");
        Console.WriteLine($"List Anak: ");

        foreach (string item in listChildren)
        {
            Console.WriteLine($"- {item}");
        }

        Console.WriteLine("Press any button to back.");
        Console.ReadKey();
        Main();
    }

    public static void deleteMenu()
    {
        Console.Clear();
        Console.WriteLine("Are u sure?\nY / N");
        char key = readKey();

        if (key.Equals(Char.Parse("Y")))
        {
            name = null;
            listChildren = [];
            Console.WriteLine("Success deleted all the biodata.");
            Console.WriteLine("Press any button to back.");
            Console.ReadKey();
            Main();
        }
        else
        {
            Main();
        }
    }

    public static void insertMenu(string? args = "0")
    {
        Console.Clear();
        if (args == "err_format")
        {
            Console.WriteLine("Format input `jumlah` harus berupa angka!");
        }
        Console.Write("Masukkan nama: ");
        name = Console.ReadLine();
        Console.Write("Masukkan jumlah anak: ");
        string? stringNumber = Console.ReadLine();

        try
        {
            int? numOfChildren = int.Parse(stringNumber);

            int i = 1;
            while (i <= numOfChildren)
            {
                Console.Write($"Masukkan nama anak ke-{i}: ");
                string? children = Console.ReadLine();
                listChildren.Add(children);
                i++;
            }
        }
        catch (FormatException)
        {
            insertMenu("err_format");
        }
        Console.WriteLine("Sukses memasukkan biodata.\n\n1 | Check Biodata\n2 | Back");
        char key = readKey();
        if (key.Equals(Char.Parse("1")))
        {
            checkMenu();
        }
        else if (key.Equals(Char.Parse("2")))
        {
            Main();
        }
    }

    public static void Main()
    {
        Console.Clear();
        Console.WriteLine("Pilih menu dibawah.\n1 | Insert Biodata\n2 | Delete Biodata\n3 | Check Biodata");
        char key = readKey();
        if (key.Equals(Char.Parse("1")))
        {
            insertMenu();
        }
        else if (key.Equals(Char.Parse("2")))
        {
            deleteMenu();
        }
        else if (key.Equals(Char.Parse("3")))
        {
            checkMenu();
        }
        else
        {
            Main();
        }
    }
}