using System;

class Program
{
    static void Main()
    {
        double x;
        double y;
        double z;
        double maxx;
        
        Console.Write("Adjon meg egy számot: ");
        x = Convert.ToDouble(Console.ReadLine());
        Console.Write("Adjon meg egy második számot: ");
        y = Convert.ToDouble(Console.ReadLine());
        Console.Write("Egy harmadik számot is kérnék: ");
        z = Convert.ToDouble(Console.ReadLine());
        maxx = Math.Max(x, Math.Max(y, z));
        Console.WriteLine("A három közül ez a legnagyobb: " + maxx);
    }
}
