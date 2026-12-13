using System;

public class Program
{
    public static void Main()
    {
        Console.Write("Parol kiriting: ");
        string parol = Console.ReadLine();

        bool kattaBor = false;
        bool kichikBor = false;
        bool raqamBor = false;
        bool belgiBor = false;

        foreach (char harf in parol)
        {
            if (char.IsUpper(harf))
                kattaBor = true;

            if (char.IsLower(harf))
                kichikBor = true;

            if (char.IsDigit(harf))
                raqamBor = true;

            if (!char.IsLetterOrDigit(harf))
                belgiBor = true;
        }

        Console.WriteLine("Uzunligi: " + parol.Length);
        Console.WriteLine("Katta harf: " + kattaBor);
        Console.WriteLine("Kichik harf: " + kichikBor);
        Console.WriteLine("Raqam: " + raqamBor);
        Console.WriteLine("Maxsus belgi: " + belgiBor);

        if (kattaBor && kichikBor && raqamBor && belgiBor && parol.Length >= 8)
            Console.WriteLine("Parol kuchli!");
        else
            Console.WriteLine("Parol zaif!");
    }
}
