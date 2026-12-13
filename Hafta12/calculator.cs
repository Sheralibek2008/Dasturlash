using System;

class Program
{
    static void Hisobla(params int[] qiymatlar)
    {
        int jami = 0;

        foreach (int son in qiymatlar)
        {
            jami += son;
        }

        double ortacha = (double)jami / qiymatlar.Length;

        Console.WriteLine($"Jami: {jami}");
        Console.WriteLine($"O'rtacha qiymat: {ortacha}");
    }

    static void JoyiniAlmashtir(ref int birinchi, ref int ikkinchi)
    {
        int temp = birinchi;
        birinchi = ikkinchi;
        ikkinchi = temp;
    }

    static void Topish(int[] raqamlar, out int kichik, out int katta)
    {
        kichik = raqamlar[0];
        katta = raqamlar[0];

        foreach (int son in raqamlar)
        {
            if (son < kichik)
                kichik = son;

            if (son > katta)
                katta = son;
        }
    }

    static void Main()
    {
        // 1. Statistika
        Hisobla(15, 25, 35, 45, 55);

        // 2. Sonlarni almashtirish
        int a = 12;
        int b = 24;

        Console.WriteLine($"\nOldin: a={a}, b={b}");

        JoyiniAlmashtir(ref a, ref b);

        Console.WriteLine($"Keyin: a={a}, b={b}");

        // 3. Eng kichik va katta son
        int[] massiv = { 12, 7, 28, 4, 19, 35 };

        Topish(massiv, out int min, out int max);

        Console.WriteLine($"\nEng kichik son: {min}");
        Console.WriteLine($"Eng katta son: {max}");
    }
}
