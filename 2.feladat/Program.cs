using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int alacsony = 0;
            int magas = 0;
            
            int[] homerseklet = { 12, 8, -1, 5, 14, 7, 2 };
            Console.WriteLine($"A heti hőmérséklet: {string.Join(" ",homerseklet)}");

            for (int i = 0; i < homerseklet.Length; i++)
            {
                alacsony = Math.Min(alacsony, homerseklet[i]);
                magas = Math.Max(magas, homerseklet[i]);
            }








            Console.WriteLine($"A legalacsonyabb");

            Console.ReadKey();
        }
    }
}
