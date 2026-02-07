using System;
using System.Runtime.CompilerServices;

class BelajarPenugasan
{
    // deklarasi variabel
    private static int samsung = 25, iphone = 18, xiaomi = 30, oppo = 22;
    private static int jumlahSamsungTerjual, jumlahIphoneTerjual, jumlahXiaomiTerjual, jumlahOppoTerjual = 0;

    // method utama
    public static void Main()
    {
        Console.Clear();

        show();

        Console.WriteLine("\nApakah kamu ingin menginput penjualan? Y / N");
        char choice = (char)Console.ReadKey().Key; // membaca input user

        if (choice.Equals(char.Parse("Y")))
        {
            Console.Clear();
            show();
            Console.WriteLine("\nInput Penjualan Smartphone\n");

            // input penjualan
            try
            {
                Console.Write("Samsung: ");
                jumlahSamsungTerjual = int.Parse(Console.ReadLine() ?? "0");
                if (jumlahSamsungTerjual > samsung) alert($"Penjualan melebihi stok! (Jumlah {samsung})"); // validasi
                samsung -= jumlahSamsungTerjual; // penugasan

                Console.Write("iPhone: ");
                jumlahIphoneTerjual = int.Parse(Console.ReadLine() ?? "0");
                if (jumlahIphoneTerjual > iphone) alert($"Penjualan melebihi stok! (Jumlah {iphone})");
                iphone -= jumlahIphoneTerjual;

                Console.Write("Xiaomi: ");
                jumlahXiaomiTerjual = int.Parse(Console.ReadLine() ?? "0");
                if (jumlahXiaomiTerjual > xiaomi) alert($"Penjualan melebihi stok! (Jumlah {xiaomi})");
                xiaomi -= jumlahXiaomiTerjual;

                Console.Write("Oppo: ");
                jumlahOppoTerjual = int.Parse(Console.ReadLine() ?? "0");
                if (jumlahOppoTerjual > oppo) alert($"Penjualan melebihi stok! (Jumlah {oppo})");
                oppo -= jumlahOppoTerjual;

                Main();
            }
            catch (FormatException)
            {
                alert("Format input harus berupa angka!");
            }
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Program exited!");
        }
    }

    // alert method reuseable
    private static void alert(string message)
    {
        Console.WriteLine($"\n{message}");
        Console.WriteLine("\nTekan tombol apa saja untuk kembali.");
        Console.ReadKey();
        Main();
    }

    // method show jumlah smartphone
    private static void show()
    {
        Console.WriteLine("Stok Smartphone\n");
        Console.WriteLine($"Samsung: {samsung} (Terjual {jumlahSamsungTerjual})");
        Console.WriteLine($"iPhone: {iphone} (Terjual {jumlahIphoneTerjual})");
        Console.WriteLine($"Xiaomi: {xiaomi} (Terjual {jumlahXiaomiTerjual})");
        Console.WriteLine($"Oppo: {oppo} (Terjual {jumlahOppoTerjual})");
    }
}