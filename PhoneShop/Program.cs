using System;
class PhoneShop
{
    public static void Main()
    {
        Console.Clear();
        Stock stock = new Stock();

        Console.Write("Jumlah Phone: ");
        int jumlah = int.Parse(Console.ReadLine()!);

        for (int i = 0; i < jumlah; i++)
        {
            Console.Write("Merek: ");
            string merek = Console.ReadLine();
            Console.Write("Harga: ");
            int harga = int.Parse(Console.ReadLine()!);
            Console.Write("Skor: ");
            int skor = int.Parse(Console.ReadLine()!);
            stock.Add(new Phone(merek, harga, skor));
        }

        Console.WriteLine(stock.ToString());
    }
}

class Phone
{
    public string Merek { get; set; }
    public int Harga { get; set; }
    public int Skor { get; set; }

    public Phone(string merek, int harga, int skor)
    {
        Merek = merek;
        Harga = harga;
        Skor = skor;
    }

    public string GetString()
    {
        return $"{Merek} | Score {Skor} | Rp. {Harga}";
    }
}

class Stock
{
    public List<Phone> phones = new List<Phone>();

    public string ToString()
    {
        string text = "";
        phones.ForEach(item =>
        {
            text += $"{item.GetString()}\n";
        });

        return text;
    }

    public List<Phone> All()
    {
        return phones;
    }

    public Phone Get(int index)
    {
        return phones[index];
    }

    public void Add(Phone item)
    {
        phones.Add(item);
    }
}