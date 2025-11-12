using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        /* Klasa:Oceny
         * Opis: Klasa przechowująca oceny dwóch uczniów oraz ich imiona. Pobiera ich oceny, sprawdza kto ma lepszy wynik, oblicza nwd, sortuje oraz wypisuje zwycięzce
         * Pola: oceny1 - Tablica intów z rozmiarem 6 przechowująca oceny ucznia 1
         *       oceny2 - Tablica intów z rozmiarem 6 przechowująca oceny ucznia 2
         *       uczen1 - string przechowujący imie ucznia 1
         *       uczen2 - string przechowujący imie ucznia 2
         * Metody: NWD(int a, int b) - Metoda obliczająca nwd dwóch liczb
         *         Posortuj(int[] tablica) - Metoda sortująca tablice intów metodą bąbelkową
         *         ustawUczniow() - Metoda pobierająca imiona i oceny uczniów od użytkownika
         *         WypiszDane() - Metoda wypisująca dane uczniów, ich oceny, sumy ocen oraz zwycięzce wraz z przewagą wyrażoną nwd
         */
        class Oceny
        {
            public int[] oceny1 = new int[6];
            public int[] oceny2 = new int[6];
            public string uczen1 = "";
            public string uczen2 = "";

            public int NWD(int a, int b)
            {
                while (a != b)
                {
                    if (a > b)
                        a = a - b;
                    else
                        b = b - a;
                }
                return a;
            }
            public int Posortuj(int[] tablica)
            {
                int n = tablica.Length;
                if (n <= 1)
                    return 0;

                for (int i = 0; i < n - 1; i++)
                {
                    bool swapped = false;
                    for (int j = 0; j < n - 1 - i; j++)
                    {
                        if (tablica[j] > tablica[j + 1])
                        {
                            int temp = tablica[j];
                            tablica[j] = tablica[j + 1];
                            tablica[j + 1] = temp;
                            swapped = true;
                        }
                    }
                    if (!swapped)
                        break; 
                }
                return 0;
            }

            public bool ustawUczniow()
            {
                Console.WriteLine("Podaj Imie ucznia 1:");
                uczen1 = Console.ReadLine();

                Console.WriteLine("Wpisuj oceny ucznia: 1-6. Wpisz 0 aby zakończyć działanie");

                for (int i = 0; i < 6; i++)
                {
                    int liczba = int.Parse(Console.ReadLine());

                    if (liczba == 0)
                    {
                        break;
                    }
                    oceny1[i] = liczba;

                }

                Console.WriteLine("Podaj Imie ucznia 2:");
                uczen2 = Console.ReadLine();

                Console.WriteLine("Wpisuj oceny ucznia: 1-6. Wpisz 0 aby zakończyć działanie");
                for (int i = 0; i < 6; i++)
                {
                    int liczba = int.Parse(Console.ReadLine());

                    if (liczba == 0)
                    {
                        break;
                    }
                    oceny2[i] = liczba;

                }


                return true;
            }

            public bool WypiszDane()
            {
                Console.WriteLine("Uczen 1: " + uczen1);
                Console.WriteLine("Oceny:");
                int suma1 = 0;
                int suma2 = 0;
                Posortuj(oceny1);
                Posortuj(oceny2);
                for (int i = 0; i < oceny1.Length; i++)
                {
                    if (oceny1[i] == 0)
                        continue;

                    suma1 += oceny1[i];
                    Console.WriteLine(i + " [" + oceny1[i] + "]");
                }
                Console.WriteLine("Uczen1: Suma: "+suma1);
                Console.WriteLine("Uczen 2: " + uczen1);
                Console.WriteLine("Oceny:");

                for (int i = 0; i < oceny2.Length; i++)
                {
                    if (oceny1[i] == 0)
                        continue;
                    suma2 += oceny2[i];
                    Console.WriteLine(i + " [ " + oceny2[i] + " ]");
                }
                Console.WriteLine("Uczen2: Suma: " + suma2);

                if (suma1 < suma2)
                    Console.WriteLine("Uczen 2 Wygyrwa: " + suma2);
                else
                    Console.WriteLine("Uczen 1 Wygrywa: " + suma1);
                Console.WriteLine("przewaga wyrażona NWD: " + NWD(suma1, suma2));

                Console.WriteLine("Co chcesz zrobić dalej?");
                Console.WriteLine("1 - spróbuj ponownie z nowymi uczniami");
                Console.WriteLine("2 - zakończ działanie programu");
                int wybor = int.Parse(Console.ReadLine());
                if( wybor == 1)
                {
                    ustawUczniow();
                    WypiszDane();

                } else
                {
                    Console.WriteLine("Koniec programu");
                }

                    return true;
            }
        }

        static void Main(string[] args)
        {
            Oceny oceny = new Oceny();
            oceny.ustawUczniow();
            oceny.WypiszDane();
        }
    }
}
