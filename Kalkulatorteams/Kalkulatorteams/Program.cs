
int wybór = 0;

do
{
    Console.Clear();
    Console.WriteLine("Potęga - 1");
    Console.WriteLine("Pole trójkąta - 2");
    Console.WriteLine("Silnia - 3");
    Console.WriteLine("Koniec - 4");
    Console.Write("Wybierz opcję towarzyszu: ");

    while (true)
    {
        if (!int.TryParse(Console.ReadLine(), out wybór))
        {
            Console.WriteLine("Nie wpisałeś liczby, podaj liczbę:");
        }
        else
        {
            break;
        }
    }

    switch (wybór)
    {
        case 1:
            double podstawa, wykładnik;
            while (true)
            {
                Console.Write("Podstawa: ");
                if (!double.TryParse(Console.ReadLine(), out podstawa))
                {
                    Console.WriteLine("Nie wpisałeś liczby, podaj liczbę towarzyszu:");
                }
                else
                {
                    break;
                }
            }

            while (true)
            {
                Console.Write("Podaj wykładnik: ");
                if (!double.TryParse(Console.ReadLine(), out wykładnik))
                {
                    Console.WriteLine("Nie wpisałeś liczby, podaj liczbę towarzyszu:");
                }
                else
                {
                    break;
                }
                
            }

            Console.WriteLine($"Wynik: {Math.Pow(podstawa, wykładnik)}");
            break;

        case 2:
            Console.WriteLine("1. Wzór 1/2*a*h");
            Console.WriteLine("2. Wzór Herona");

            int sposób;
            while (true)
            {
                Console.Write("Wybierz sposób (1 lub 2): ");
                if (int.TryParse(Console.ReadLine(), out sposób) && (sposób == 1 || sposób == 2))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Błąd! Wybierz 1 lub 2.");
                }
            }

            if (sposób == 1)
            {
                double podstawa, wysokość;
                while (true)
                {
                    Console.Write("Podaj podstawę: ");
                    if (double.TryParse(Console.ReadLine(), out podstawa))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Błąd! Wpisz liczbę towarzyszu");
                    }
                }
                while (true)
                {
                    Console.Write("Podaj wysokość: ");
                    if (double.TryParse(Console.ReadLine(), out wysokość))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Błąd! Wpisz liczbę towarzyszu");
                    }
                }

                Console.WriteLine($"Pole = {0.5 * podstawa * wysokość}");
            }
            else
            {
                double bok1, bok2, bok3;
                while (true)
                {
                    Console.Write("Podaj pierwszy bok: ");
                    if (double.TryParse(Console.ReadLine(), out bok1))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Błąd! Wpisz liczbę towarzyszu");
                    }
                }
                while (true)
                {
                    Console.Write("Podaj drugi bok: ");
                    if (double.TryParse(Console.ReadLine(), out bok2))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Błąd! Wpisz liczbę towarzyszu");
                    }
                }
                while (true)
                {
                    Console.Write("Podaj trzeci bok: ");
                    if (double.TryParse(Console.ReadLine(), out bok3))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Błąd! Wpisz liczbę towarzyszu");
                    }
                }

                double p = (bok1 + bok2 + bok3) / 2;
                double pole = Math.Sqrt(p * (p - bok1) * (p - bok2) * (p - bok3));
                Console.WriteLine($"Pole (Heron) = {pole}");
            }
            break;

        case 3:
            int n;
            while (true)
            {
                Console.Write("Podaj liczbę całkowitą nieujemną: ");
                if (int.TryParse(Console.ReadLine(), out n) && n >= 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Błąd! Wpisz liczbę całkowitą >= 0.");
                }
            }

            long silnia = 1;
            for (int i = 2; i <= n; i++)
                silnia *= i;

            Console.WriteLine($"{n}! = {silnia}");
            break;

        case 4:
            Console.WriteLine("Program Kaput");
            break;

        default:
            Console.WriteLine("Nie ma takiej opcji!");
            break;
    }

    Console.WriteLine("Kliknij klawisz aby kontynuować");
    Console.ReadLine();
    
} while (wybór != 4);
