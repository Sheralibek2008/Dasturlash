
using System;

class Program
{
    static void Main()
    {
        Console.Write("Parolni kiriting: ");
        string parol = Console.ReadLine();

        bool katta = false;
        bool kichik = false;
        bool raqam = false;
        bool belgi = false;

        foreach (char harf in parol)
        {
            if (char.IsUpper(harf))
                katta = true;

            if (char.IsLower(harf))
                kichik = true;

            if (char.IsDigit(harf))
                raqam = true;

            if ("!@#$%".Contains(harf))
                belgi = true;
        }

        if (parol.Length >= 8 && katta && kichik && raqam && belgi)
        {
            Console.WriteLine("Parol kuchli!");
        }
        else
        {
            Console.WriteLine("Parol kuchsiz!");
        }
    }
}
