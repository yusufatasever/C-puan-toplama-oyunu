using System;
using System.IO;
using System.Threading;

namespace oyun
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int oyuncuX = 20;
            int yildizX = 10; 
            int yildizY = 0; 
            int puan = 0;
            int alan = 40;
            
            Random rnd = new Random();
            File.WriteAllText("log.txt", "OYUN BASLADI\n");

            while(puan < 5)
            {
                Console.Clear();
                Console.WriteLine("PUAN: " + puan);

                for(int x = 0;x < 10; x++)
                {
                    for(int y = 0; y < alan; y++)
                    {
                        if (y == oyuncuX && x == 9)
                        {
                            Console.Write("@");
                        }
                        else if (y == yildizX && x == yildizY)
                        {
                            Console.Write("*");
                        }
                        else
                        {
                            Console.Write(".");
                        }
                    }
                        Console.WriteLine();
                }

                if (Console.KeyAvailable)
                {
                    var tus = Console.ReadKey(true).Key;
                    if(tus==ConsoleKey.LeftArrow && oyuncuX > 0)
                    {
                        oyuncuX--;
                    }
                    if(tus==ConsoleKey.RightArrow && oyuncuX < alan - 1)
                    {
                        oyuncuX++;
                    }
                    Logla("INPUT -> key=" + tus + "playerX=" + oyuncuX);
                }

                yildizY++;
                Logla("UPDATE -> yildizY=" + yildizY);

                if(yildizY >= 10)
                {
                    if (yildizX == oyuncuX)
                    {
                        puan++;
                        Logla("COLLISION -> puan=" + puan);
                    }
                    yildizY = 0;
                    yildizX = rnd.Next(0, alan);
                    Logla("UPDATE -> itemReset x=" + yildizX);
                
                }
                Thread.Sleep(150);
            }
            Console.Clear();
            Console.WriteLine("OYUN BITTI ----- PUANINIZ:" + puan);
            Logla("GAME_OVER -> FinalScore=" + puan);
        }
        static void Logla(string mesaj)
        {
            File.AppendAllText("log.txt", DateTime.Now.ToString("HH:mm:ss") + " " + mesaj + Environment.NewLine);
        }

    }
}
