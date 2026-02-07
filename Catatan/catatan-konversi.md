Konversi Tipe Data pada C#

Konversi atau mengubah tipe data kadang sering kita lakukan, karena variabel dengan tipe tertentu tidak akan bisa menyimpan data dengan tipe yang berbeda dengannya.

Sebagai contoh:
Kita sudah membuat variabel dengan tipe integer...
``` csharp
int score;
```
Maka variabel tersebut tidak akan bisa diisi dengan tipe data string seperti ini:
``` csharp
score = "10";
```

Lalu bagaimana cara konversi tipe data di C#?

Ada beberapa cara: 
```csharp
// eksplisit
int score = (int) "10";
```

Dengan menuliskan (int) artinya tipe data dari "10" akan kita ubah menjadi integer. Kita juga bisa mengubahnya ke dalam tipe lain seperti ini:
```csharp
float score = (float) "10";
double score = (double) "10";
```

Selain menggunakan tanda kurung (tipe data), kita juga bisa menggunakan fungsi helper Parse().

Contoh:
```csharp
int score = int.Parse("10");
```