using System;

namespace Kalkulator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Prosty kalkulator w C#");
            Console.WriteLine("Wybierz działanie:");
            Console.WriteLine("1 - Dodawanie");
            Console.WriteLine("2 - Odejmowanie");
            Console.WriteLine("3 - Mnożenie");
            Console.WriteLine("4 - Dzielenie");

            int wybor = Convert.ToInt32(Console.ReadLine());

            Console.Write("Podaj pierwszą liczbę: ");
            double liczba1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Podaj drugą liczbę: ");
            double liczba2 = Convert.ToDouble(Console.ReadLine());

            double wynik = 0;

            switch (wybor)
            {
                case 1:
                    wynik = liczba1 + liczba2;
                    break;
                case 2:
                    wynik = liczba1 - liczba2;
                    break;
                case 3:
                    wynik = liczba1 * liczba2;
                    break;
                case 4:
                    if (liczba2 != 0)
                        wynik = liczba1 / liczba2;
                    else
                        Console.WriteLine("Nie można dzielić przez zero!");
                    break;
                default:
                    Console.WriteLine("Nieprawidłowy wybór.");
                    return;
            }

            Console.WriteLine($"Wynik: {wynik}");
        }
    }
}
