using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolymorphismsCs
{
    class Calculator
    {
        internal void Add(int a, int b)
        {
            int res = a + b;
            Console.WriteLine(res);
        }
        internal void Add(int a, int b, int c)
        {
            int res = a + b + c;
            Console.WriteLine(res);
        }
        internal void Add(double a, double b)
        {

            Console.WriteLine(a + b);
        }
        internal void Add(double a, double b, double c)
        {
            Console.WriteLine(a + b + c);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator cal = new Calculator();
            cal.Add(1, 2,3.2);
            cal.Add(1.2, 4.5);
            cal.Add(1, 2,3);
            cal.Add(1, 2);

        }
    }
}
