using System;

class BelajarSwitch
{
    static bool correct = true;

    static string? makanan;
    static int? hargaPerSatuan, totalHarga;

    static void Main()
    {
        // tampilkan menu
        Console.Clear();
        Console.WriteLine("     Menu Makanan     ");
        Console.WriteLine("======================");
        Console.WriteLine();
        Console.WriteLine("1. Mie Goreng");
        Console.WriteLine("2. Nasi Goreng");
        Console.WriteLine("3. Seblak");
        Console.WriteLine("4. Mie Ayam");
        Console.WriteLine("5. Bakso");
        Console.WriteLine();

        Console.Write("Masukkan index makanan: ");
        try
        {
            // baca input index makanan
            int choice = int.Parse(Console.ReadLine()!);

            // validasi input
            switch (choice)
            {
                case 1:
                    makanan = "Mie Goreng";
                    hargaPerSatuan = 15000;
                    break;
                case 2:
                    makanan = "Nasi Goreng";
                    hargaPerSatuan = 15000;
                    break;
                case 3:
                    makanan = "Seblak";
                    hargaPerSatuan = 20000;
                    break;
                case 4:
                    makanan = "Mie Ayam";
                    hargaPerSatuan = 15000;
                    break;
                case 5:
                    makanan = "Bakso";
                    hargaPerSatuan = 13000;
                    break;
                default:
                    correct = false;
                    break;
            }

            // validasi apakah menu tersedia
            if (correct)
            {
                // membaca dan menghitung total
                Console.Write("Masukkan jumlah makanan: ");
                int count = int.Parse(Console.ReadLine()!);

                totalHarga = hargaPerSatuan * count;

                // tampilkan total
                Console.Clear();
                Console.WriteLine("       Total        ");
                Console.WriteLine("====================");
                Console.WriteLine($"Makanan     : {makanan}");
                Console.WriteLine($"Jumlah      : {count}");
                Console.WriteLine($"Harga Satuan: {hargaPerSatuan}");
                Console.WriteLine($"Total       : {totalHarga}");
            }
            else
            {
                Console.WriteLine("Makanan dengan nomor tersebut tidak tersedia di menu.");
            }

        }
        catch (FormatException) { Console.WriteLine("Pilihan harus berupa angka."); }
    }
}