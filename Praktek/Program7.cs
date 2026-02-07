using System;

class BelajarPercabangan
{
    static void Main()
    {
        Console.Write("Masukkan nilai: ");
        int nilai = int.Parse(Console.ReadLine()!);
        string keterangan;

        // kondisi

        if (nilai >= 75 && nilai <= 99)
        {
            keterangan = "Lulus";
        }
        else if (nilai >= 100)
        {
            keterangan = "Sempurna";
        }
        else
        {
            keterangan = "Tidak lulus";
        }

        Console.WriteLine($"Ket: {keterangan}");
    }   
}