using System;

class BelajarKonversi
{
    public static void Main()
    {
        Console.Clear();
        Console.WriteLine("Menghitung Luas dan Keliling Trapesium");

        // membaca nilai yang akan digunakan
        Console.Write("Nilai a : ");
        double a = double.Parse(Console.ReadLine() ?? "0"); // nilai a

        Console.Write("Nilai b : ");
        double b = double.Parse(Console.ReadLine() ?? "0"); // nilai b

        Console.Write("Nilai c : ");
        double c = double.Parse(Console.ReadLine() ?? "0"); // nilai c

        Console.Write("Nilai d : ");
        double d = double.Parse(Console.ReadLine() ?? "0"); // nilai d

        Console.Write("Nilai t : ");
        double t = double.Parse(Console.ReadLine() ?? "0"); // nilai t

        // melalukan perhitungan terhadap keliling
        double keliling = a + b + c + d;

        // melakukan perhitungan terhadap luas
        double luas = a + b / 2 * t;

        // menampilkan hasil dari perhitungan
        Console.Clear();
        Console.WriteLine("Hasil Perhitungan\n");
        Console.WriteLine($"a: {a} | b: {b} | c: {c} | d: {d} | t: {t}");
        Console.WriteLine($"Keliling: {keliling}");
        Console.WriteLine($"Luas: {luas}");
    }
}