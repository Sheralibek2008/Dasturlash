
using System;

class Program
{
    static void Main()
    {
        int tanlov;

        do
        {
            Console.WriteLine("\n===== MENING PORTFOLIOM =====");
            Console.WriteLine("1. Parol tekshiruvchi");
            Console.WriteLine("2. Faktorial hisoblash");
            Console.WriteLine("3. Kalkulyator");
            Console.WriteLine("4. Dastur haqida");
            Console.WriteLine("0. Chiqish");

            Console.Write("Tanlovni kiriting: ");
            tanlov = int.Parse(Console.ReadLine());

            switch (tanlov)
            {
                case 1:
                    Console.WriteLine("Parol tekshiruvchi loyihasi");
                    Console.Write("Parol kiriting: ");
                    string parol = Console.ReadLine();

                    if (parol.Length >= 8)
                        Console.WriteLine("Parol uzunligi yetarli.");
                    else
                        Console.WriteLine("Parol juda qisqa!");

                    break;

                case 2:
                    Console.Write("Son kiriting: ");
                    int son = int.Parse(Console.ReadLine());

                    long natija = 1;

                    for (int i = 1; i <= son; i++)
                    {
                        natija *= i;
                    }

                    Console.WriteLine("Faktorial: " + natija);
                    break;

                case 3:
                    Console.Write("Birinchi son: ");
                    int a = int.Parse(Console.ReadLine());

                    Console.Write("Ikkinchi son: ");
                    int b = int.Parse(Console.ReadLine());

                    Console.WriteLine("Yig'indi: " + (a + b));
                    Console.WriteLine("Ayirma: " + (a - b));
                    Console.WriteLine("Ko'paytma: " + (a * b));

                    if (b != 0)
                        Console.WriteLine("Bo'linma: " + ((double)a / b));
                    else
                        Console.WriteLine("Nolga bo'lish mumkin emas!");

                    break;

                case 4:
                    Console.WriteLine("Bu mening 1-semestr mustaqil ishim.");
                    Console.WriteLine("C# dasturlash tilida yaratildi.");
                    break;

                case 0:
                    Console.WriteLine("Dastur tugatildi.");
                    break;

                default:
                    Console.WriteLine("Noto'g'ri tanlov!");
                    break;
            }

        } while (tanlov != 0);
    }
}
