using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Kahve isimlerini tutacak liste
        List<string> kahveler = new List<string>();

        // Kullanıcıdan 5 kahve ismi alma
        for (int i = 1; i <= 5; i++)
        {
            Console.Write("Kahve " + i + " : ");
            string kahve = Console.ReadLine();
            kahveler.Add(kahve);
        }

        // Çıktı başlığı
        Console.WriteLine("\nGirilen kahve isimleri:");

        // Foreach ile kahve isimlerini yazdırma
        foreach (string k in kahveler)
        {
            Console.WriteLine(k);
        }
    }
}