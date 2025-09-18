using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaladoMenu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nev = "";
            int szulEv = 0;
            bool ffi = true;
            
            int currentPoint = 0;
            do
            {
                bool selected = false;
                do
                {
                    ShowMenu(currentPoint);
                    switch (Console.ReadKey().Key)
                    {
                        case ConsoleKey.Enter:
                            selected = true;
                            break;
                        case ConsoleKey.UpArrow:
                            if (currentPoint > 0)
                                currentPoint--;
                            break;
                        case ConsoleKey.DownArrow:
                            if (currentPoint < 2)
                                currentPoint++;
                            break;

                        default:
                            break;
                    }
                } while (!selected);
                switch (currentPoint)
                {
                    case 0: //adatbekérés
                        Console.Clear();
                        Console.WriteLine("*** ADATBEKÉRÉS ***");
                        Console.WriteLine("Kérem, adja meg a nevét!\t ");
                        nev = Console.ReadLine();
                        Console.WriteLine("Kérem, adja meg a születési évét!\t ");
                        szulEv = int.Parse(Console.ReadLine());
                        Console.WriteLine("Férfi? (i/n):\t ");
                        ffi = Console.ReadLine().ToLower() == "i";
                        Console.WriteLine("Az adatokat sikeresen rögzítettük. Enterre tovább...");
                        break;
                    case 1://adatkiírás
                        Console.Clear();
                        Console.WriteLine("*** ADATOK KIÍRÁSA ***");
                        Console.WriteLine($"\nNeve: {nev}\n Születési éve: {szulEv}\n Férfi?:{ffi}\n" );
                        Console.ReadLine();
                        break;
                    case 2://kilépés
                        Console.Clear();
                        Console.WriteLine("Biztosan kilép? (i/n): ");
                        if (Console.ReadKey().Key != ConsoleKey.I)
                            currentPoint = 0;
                        break;
                }
            } while (currentPoint != 2);
        }
        
        static void ShowMenu(int cPoint)
        {
            Console.Clear();
            if (cPoint == 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.White;
            }
            Console.WriteLine("1 Személyes adatok bekérése");
            if (cPoint == 1)
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.White;
            }
            Console.WriteLine("2 - Személyes adatok kiírása");
            if (cPoint == 2)
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.White;
            }
            Console.WriteLine("3 - Kilépés");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
