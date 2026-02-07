using System;

class BelajarPercabangan
{
    static void Main()
    {
        Console.Write("Masukkan nilai: ");
        // mengambil nilai
        int nilai = int.Parse(Console.ReadLine()!);
        string keterangan;

        // validasi nilai
        if (nilai < 0)
        {
            keterangan = "Tidak ada";
        }
        else if (nilai <= 74)
        {
            keterangan = "D (Kurang)";
        }
        else if (nilai <= 80)
        {
            keterangan = "C (Cukup)";
        }
        else if (nilai <= 90)
        {
            keterangan = "B (Baik)";
        }
        else if (nilai <= 100)
        {
            keterangan = "A (Sangat Baik)";
        }
        else
        {
            keterangan = "Tidak ada";
        }
        
        // menampilkan keterangan
        Console.WriteLine($"Keterangan: {keterangan}");
    }
}