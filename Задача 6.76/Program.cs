
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Введите b: ");
        int b = int.Parse(Console.ReadLine());
        
        int c = 0;
        int r = a, g = b;
        bool h = true;
        while (r > 0 && g > 0)
        {
            double i = (a + b) / 2;
            if (h)
            {
                c += g - 1;
                r--;
                h = false;
            }
            else
            {
                c += r - 1;
                g--;
                h = true;
            }
            
        }
        
        Console.WriteLine($"{c}");
    }
}