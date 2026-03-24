using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 10;
            float b = a;
            Console.WriteLine("This is the value of a :" + a);
            Console.WriteLine($"This is the value of b:{b}");
            
            int c=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("This is the value of c:{0}", c);
            String s = Console.ReadLine();
            int d = Convert.ToInt32(s);

        }
        public static void Function1()
        {
            Console.WriteLine("This is the static function in the same class");

        }
        public void Function2()
        {
            Console.WriteLine("This is the Non static function in the same inner class");
        }
    }

}
