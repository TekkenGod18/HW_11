using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double k = Convert.ToDouble(Console.ReadLine());
            double b = Convert.ToDouble(Console.ReadLine());

            Quadrat quadrat = new Quadrat(k, b);
            Console.WriteLine(quadrat.Root());
            Console.ReadKey();
        }
    }
}
