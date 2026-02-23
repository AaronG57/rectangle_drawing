using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace drawin
{
    internal class Program
    {
        static void DrawRectangle(int x, int y)
        {
            for (int i = 0; i < y; i++) 
            {
                for(int j = 0; j < x; j++) 
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
        static void Main(string[] args)
        {
            int w, h;
            do 
            {
                Console.WriteLine("Please enter width");
                w = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Please enter height");
                h = Convert.ToInt32(Console.ReadLine());
                DrawRectangle(w, h);
                Console.WriteLine();
                DrawRectangle(w-2, h+1);
             } while (w != 0 && h != 0);


            
        }
    }
}
