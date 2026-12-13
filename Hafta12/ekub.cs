using System;

class Program
{
    static int EkubRekursiv(int a, int b)
    {
        if (b == 0)
            return a;

        return EkubRekursiv(b, a % b);
    }

    static int EkubIterativ(int a, int b)
    {
        while (b != 0)
        {
            int temp = a % b;
            a = b;
            b = temp;
        }

        return a;
    }

    static void Main()
    {
        int a = 36;
        int b = 24;

        Console.WriteLine(EkubRekursiv(a, b));
        Console.WriteLine(EkubIterativ(a, b));
    }
}
