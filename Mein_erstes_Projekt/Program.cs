using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace Mein_erstes_Projekt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Test";

            Console.WriteLine("Der Döner kostet 6,50$.\nGib mir jetzt dein Geld, sonst setzts was.");

            double cash = Convert.ToDouble(Console.ReadLine());

            double fehlend = 6.5 - cash;

            double extra = cash - 6.5;

            if (cash < 6.5) {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Gib mir jetzt noch die fehlenden " + fehlend + "$, du Hurensohn!");

                double rest1 = Convert.ToDouble(Console.ReadLine());

                if (rest1 < fehlend)
                {
                    double fehlend1 = 6.5 - (rest1 + cash);

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ich schwöre, was machst du? willst du mich hier pranken oder was?!\nEs fehlen noch " + fehlend1 + "$.");

                    double rest2 = Convert.ToDouble(Console.ReadLine());

                    if (rest2 < fehlend1)
                    {
                        double fehlend2 = 6.5 - (rest1 + rest2 + cash);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Willst du mich eigentlich verarschen du scheiß Chinese? Sind deine Augen zu klein um zu sehen das das immernoch " + fehlend2 + "$ zu wenig sind?");
                        double rest3 = Convert.ToDouble(Console.ReadLine());

                        if (rest3 < fehlend2)
                        {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Du verdammter Franzose.\nDu kriegst jetzt mein Baguette in den Arsch, und ein Croissant in die Fresse geschoben.");

                        }
                        else if (rest3 == fehlend2)
                        {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Du hast meine Lebenszeit verschwendet. Hausverbot. Ich will dich nie wieder sehen.");
                        }
                        else
                        {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Hier dein scheiß Döner. Beim nächsten mal gibst du mir mehr, sonst krachts.");
                        }

                    }
                    else if (rest2 == fehlend1)
                    {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Hat zu lange gedauert. Du hast Hausverbot.");
                    }
                    else
                    {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Du hast meine Zeit verschwendet du Kek. Besser isses das du mir jetzt mehr gibst.");
                    }

                }
                else if (rest1 == fehlend)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Hättest du ja auch mal früher so machen können.\nDu Opfer.");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Hättest ja mal früher so nett sein können!");
                }
            }
            else if (cash == 6.5)
            {

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Vielen danke, Bruder!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Mashalla du geile Sau einfach " + extra + "$ zu viel, lass heiraten!");
            }

            Console.ReadLine();
        }
    }
}