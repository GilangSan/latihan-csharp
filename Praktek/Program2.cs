using System;

class BelajarInput
{
    // menyiapkan variabel yang akan digunakan pada program
    // gunakan static variable agar mudah diakses pada semua methods
    public static string? nama;
    public static string? tempatLahir;
    public static int? umur;
    public static string? jenisKelamin;
    public static string? agama;
    public static string? alamat;


    // method: clear terminal agar lebih clean
    public static void clear()
    {
        Console.Clear();
        Console.WriteLine("=== Program Data Penduduk ===");
        Console.WriteLine(" ");
    }

    // method: membaca input jenis kelamin user menggunakan opsi pilihan agar lebih teratur
    public static void readKelamin()
    {
        clear();
        Console.Write("Masukkan jenis kelamin.\n1 | Laki Laki\n2 | Perempuan\nMasukkan angka saja: ");
        // meminta input key dari user
        char key = (char)Console.ReadKey().Key;
        // validasi input
        if (key.Equals(Char.Parse("1")))
        {
            jenisKelamin = "Laki-Laki";
        }
        else if (key.Equals(Char.Parse("2")))
        {
            jenisKelamin = "Perempuan";
        }
        else // jika input bukan 1/2
        {
            Console.WriteLine("Angka salah!");
            readKelamin();
        }
    }

    // method: utama untuk membaca semua data dari user
    public static void Main()
    {
        // nama
        clear();
        Console.Write("Masukkan nama: ");
        nama = Console.ReadLine();

        // tempat lahir
        clear();
        Console.Write("Masukkan tempat lahir: ");
        tempatLahir = Console.ReadLine();
        clear();

        // umur
        Console.Write("Masukkan umur: ");
        try
        {
            // validasi jika umur adalah sebuah angka, bukan string.
            umur = int.Parse(Console.ReadLine());
        }
        catch (FormatException)
        {
            // jika tidak maka ulangi
            Console.WriteLine("Format input harus berupa angka!");
            Console.WriteLine("Press any key to try again..");
            Console.ReadKey();
            Main();
        }

        // membaca jenis kelamin menggunakan method readKelamin()
        clear();
        readKelamin();

        // agama
        clear();
        Console.Write("Masukkan Agama: ");
        agama = Console.ReadLine();
        clear();

        // alamat
        Console.Write("Masukkan Alamat: ");
        alamat = Console.ReadLine();

        // menampilkan output yang telah dibaca
        clear();
        Console.WriteLine($"Nama            : {nama}");
        Console.WriteLine($"Tempat Lahir    : {tempatLahir}");
        Console.WriteLine($"Umur            : {umur} tahun");
        Console.WriteLine($"Jenis Kelamin   : {jenisKelamin}");
        Console.WriteLine($"Agama           : {agama}");
        Console.WriteLine($"Alamat          : {alamat}");
    }
}