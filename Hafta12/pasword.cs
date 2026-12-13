using System;

class Program
{
    static void Main()
    {
        Console.Write("Parolni yozing: ");
        string parol = Console.ReadLine();

        bool katta = false, kichik = false, raqam = false;

        foreach (char belgi in parol)
        {
            if (char.IsUpper(belgi)) katta = true;
            if (char.IsLower(belgi)) kichik = true;
            if (char.IsDigit(belgi)) raqam = true;
        }

        Console.WriteLine($"Parol uzunligi: {parol.Length}");
        Console.WriteLine($"Katta harf: {katta}");
        Console.WriteLine($"Kichik harf: {kichik}");
        Console.WriteLine($"Raqam mavjud: {raqam}");

        if (katta && kichik && raqam && parol.Length >= 8)
            Console.WriteLine("Parol kuchli!");
        else
            Console.WriteLine("Parol zaif!");
    }
}
