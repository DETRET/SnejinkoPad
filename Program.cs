using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            Console.ForegroundColor = ConsoleColor.White;

            int width = Console.WindowWidth - 1, height = Console.WindowHeight - 1;

            Random random = new Random();

            int K = 100;

            int[] x = new int[K];
            int[] y = new int[K];
            int modify = random.Next(-3,3);
            int m2 = 100;
            if (modify < 0) {
                 m2 = modify * -75; }
            else {  m2= modify; }
            
            for (int i = 0; i < K; i++)
            {
                x[i] = random.Next(width);
                y[i] = random.Next(height);
            }
            while (true)
            {
                
                Console.Clear();
                for (int i = 0; i < K; i++)
                {
                    Console.SetCursorPosition(x[i], y[i]);
                    Console.Write("*");
                    if (y[i] >= height)
                    {
                        y[i] = 0;
                    }
                    else
                    {
                        y[i]++;
                        if (x[i] >= 3&& x[i] <=116) { x[i] += random.Next(-1+modify, 2+modify); }
                        if(x[i] <= 2) { x[i] += 5; }
                        if (x[i] >= 116) { x[i] -= 5; }
                    }
                }
                Thread.Sleep(m2);
            }
        }
    }
}
