using System;

class BelajarInput
{
    public static void Main()
    {
        Console.Clear();

        Console.WriteLine("Program Menghitung Luas Segitiga\n");

        // membaca nilai alas
        Console.Write("Masukkan Alas: ");
        int alas = int.Parse(Console.ReadLine()!); // konversi ke integral

        // membaca nilai tinggi
        Console.Write("Masukkan Tinggi: ");
        int tinggi = int.Parse(Console.ReadLine()!); // konversi ke integral

        double luas = (double) 0.5 * alas * tinggi; // melakukan kalkuklasi terhadap nilai

        // menampilkan hasil
        Console.Clear();
        Console.WriteLine("Hasil Hitungan\n");
        Console.WriteLine($"Alas: {alas}");
        Console.WriteLine($"Tinggi: {tinggi}");
        Console.WriteLine($"Luas: {luas}");
    }
}