
using System;

class Program
{
    static int KattaSon(params int[] sonlar)
    {
        int katta = sonlar[0];

        foreach (int son in sonlar)
        {
            if (son > katta)
            {
                katta = son;
            }
        }

        return katta;
    }

    static void Main()
    {
        Console.Write("Birinchi sonni kiriting: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Ikkinchi sonni kiriting: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine("\nYig'indi: " + (a + b));
        Console.WriteLine("Ayirma: " + (a - b));
        Console.WriteLine("Ko'paytma: " + (a * b));

        if (b != 0)
            Console.WriteLine("Bo'linma: " + ((double)a / b));
        else
            Console.WriteLine("Nolga bo'lish mumkin emas!");

        Console.WriteLine("\nEng katta son: " +
            KattaSon(a, b, 25, 40, 15));
    }
}
