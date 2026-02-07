using System;

class BelajarOperator
{
    public static void Main()
    {
        int nilai = 50;

        // buat nilainya menjadi 67 (penambahan)
        nilai += 17; // pertambahan
        Console.WriteLine(nilai);
        nilai = 50; // reset nilai

        // buat nilainya menjadi 31 (pengurangan)
        nilai -= 19; // pengurangan
        Console.WriteLine(nilai);
        nilai = 50; // reset nilai

        // buat nilainya menjadi 150 (perkalian)
        nilai *= 3; // perkalian
        Console.WriteLine(nilai);
        nilai = 50; // reset nilai

        // buat nilainya menjadi 25 (pembagian)
        nilai /= 2; // pembagian
        Console.WriteLine(nilai);

        // moodelus 3
        nilai %= 3;
        Console.WriteLine(nilai);
    }
}