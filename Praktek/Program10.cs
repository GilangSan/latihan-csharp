using System;

class BelajarSwitch
{
    static string? keterangan;
    static void Main()
    {
        Console.Write("Masukkan nilai: ");
        // mengambil nilai
        int nilai = int.Parse(Console.ReadLine()!);
        
        // validasi nilai
        switch (nilai)
        {
            case <0:
                keterangan = "Tidak ada";
            break;
            case <=74:
                keterangan = "D (Kurang)";
            break;
            case <=80:
                keterangan = "C (Cukup)";
            break;
            case <=90:
                keterangan = "B (Baik)";
            break;
            case <=100:
                keterangan = "A (Sangat Baik)";
            break;
            default:
                keterangan = "Tidak ada";
            break;
        }

        // menampilkan keterangan
        Console.WriteLine($"Keterangan: {keterangan}");
    }
}