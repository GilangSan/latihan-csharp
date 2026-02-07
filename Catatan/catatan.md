Fungsi Input pada C#

Nah kakau tadi fungsi Write() dan WriteLine() untuk output, sekarang untuk input ada fungsi Read(), ReadKey(), dan ReadLine().

Fungsi ReadLine() akan membaca teks yang kita ketik dalam satu baris (teks).

Sedangkan Fungsi Read() dan ReadKey() akan membaca satu huruf saja dari teks yang kita ketik. Read() akan menghasilkan tipe data int sedangkan ReadKey() akan menghasilkan data dengan tipe character.

Console.ReadLine(), Console.Read(), dan Console.ReadKey() adalah fungsi input konsol di C#. ReadLine() membaca satu baris teks sebagai string. Read() mengambil satu karakter (kode ASCII) sebagai int. ReadKey() menangkap satu tombol yang ditekan sebagai ConsoleKeyInfo, sering digunakan untuk jeda program.

1. Console.ReadLine()
- Fungsi: Membaca seluruh baris karakter hingga pengguna menekan tombol Enter.
- Return: string.
- Penggunaan: Paling umum digunakan untuk mengambil input teks atau angka (yang harus dikonversi) dari pengguna.
- Contoh:
``` csharp
Console.Write("Masukkan nama: ");
string nama = Console.ReadLine();
Console.WriteLine("Halo, " + nama);
```

2. Console.Read()
- Fungsi: Membaca satu karakter berikutnya dari input.
- Return: int (kode ASCII/nilai karakter tersebut).
- Penggunaan: Membaca karakter pertama dari input, seringkali meninggalkan karakter sisanya di buffer.
- Contoh:
``` csharp
Console.Write("Masukkan satu huruf: ");
int karakter = Console.Read();
Console.WriteLine("Kode ASCII: " + karakter);
```

3. Console.ReadKey()
- Fungsi: Membaca tombol atau karakter tunggal yang ditekan pengguna secara langsung, tanpa perlu menekan Enter.
- Return: ConsoleKeyInfo.
- Penggunaaan: Sering digunakan untuk menahan konsol agar tidak langsung tertutup saat program selesai ("Press any key to exit")
- Contoh
``` csharp
Console.WriteLine("Tekan tombol apapun untuk keluar..")
Console.ReadKey();
```