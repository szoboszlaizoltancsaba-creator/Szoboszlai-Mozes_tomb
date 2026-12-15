using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Feltölt egy 10 elemű tömböt 1 és 100 közötti egészekkel és kiírja a benne lévő páros
            //és páratlan számok számát!

            int[] szamok = new int[10];
            Random rnd = new Random();
            for (int i = 0; i < szamok.Length; i++)
            {
                szamok[i] = rnd.Next(1, 101);
            }
            Console.WriteLine($"A tömb elemei:{string.Join(" ",szamok)}");

            int parosDb = 0;
            int negDb=0;
            foreach (int szam in szamok)
            {
                if (szam %2==0)
                {
                    parosDb++;
                }
                
                else
                {
                    negDb++;
                }
            }



            Console.WriteLine($"A tömb páros elemei:{string.Join(" ",parosDb)}");
            Console.WriteLine($"A tömb páratlan elemei:{string.Join(" ",negDb)}");



            Console.ReadKey();



        }
    }
}
