
using System;

class Program
{
    static long Rekursiv(int n)
    {
        if (n <= 1)
            return 1;

        return n * Rekursiv(n - 1);
    }

    static long Iterativ(int n)
    {
        long natija = 1;

        for (int i = 1; i <= n; i++)
        {
            natija *= i;
        }

        return natija;
    }

    static void Main()
    {
        Console.Write("Sonni kiriting: ");
        int son = int.Parse(Console.ReadLine());

        if (son < 0 || son > 20)
        {
            Console.WriteLine("0 dan 20 gacha son kiriting!");
            return;
        }

        long a = Rekursiv(son);
        long b = Iterativ(son);

        Console.WriteLine("Rekursiv natija: " + a);
        Console.WriteLine("Iterativ natija: " + b);

        if (a == b)
            Console.WriteLine("Natijalar bir xil.");
        else
            Console.WriteLine("Natijalar har xil.");
    }
}
