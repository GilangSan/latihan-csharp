using System;

class Praktikum
{
    static void Main()
    {
        // tampilan awal
        Console.Clear();
        Console.WriteLine("=== PROGRAM CEK KELULUSAN SISWA ===");
        Console.WriteLine();
        // input biodata
        Console.Write("Masukkan Nama Siswa  : ");
        string? nama = Console.ReadLine();
        Console.Write("Masukkan Kelas       : ");
        string? kelas = Console.ReadLine();
        Console.WriteLine();
        try
        {
            // input 3 nilai dengan perulangan
            int[]? nilai = {0, 0, 0};
            for (int i = 0; i < 3; i++)
            {
                string param = i == 0 ? "Harian" : i == 1 ? "UTS" : i == 2 ? "UAS" : "None";
                Console.Write($"Masukkan Nilai {param}: ");
                int input = int.Parse(Console.ReadLine()!);
                // validasi input
                if (input < 0 || input > 100)
                {
                    Console.WriteLine("Nilai tidak valid!");
                    return;
                }
                nilai.SetValue(input, i);
            }

            // mencari nilai rata rata
            double averageNilai = nilai.Average();
            // menentukan kelulusan
            bool isLulus = averageNilai >= 75 ? true : false;

            // menampilkan hasil akhir
            Console.WriteLine();
            Console.WriteLine("=========== HASIL AKHIR ===========");
            Console.WriteLine($"Nama Siswa      : {nama}");
            Console.WriteLine($"Kelas           : {kelas}");
            Console.WriteLine($"Nilai Harian    : {nilai.GetValue(0)}");
            Console.WriteLine($"Nilai UTS       : {nilai.GetValue(1)}");
            Console.WriteLine($"Nilai UAS       : {nilai.GetValue(2)}");
            Console.WriteLine($"Rata-Rata       : {averageNilai}");
            Console.WriteLine();
            // kondisi kelulusan
            if (isLulus)
            {
                Console.WriteLine("SELAMAT! Anda LULUS");
            } else
            {
                Console.WriteLine("MOHON MAAF! Anda TIDAK LULUS");
            }
            Console.WriteLine("===================================");
        }
        catch (FormatException)
        {
            Console.WriteLine("Unsupported Format!");
        }
    }
}