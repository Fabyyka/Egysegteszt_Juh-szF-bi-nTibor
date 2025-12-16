using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Egysegteszt_JuhaszFabianTibor
{
    public class Rectangle
    {
        public static double CalculateArea(double width, double height)
        {
            if (width < 0 || height < 0)
            {
                throw new Exception("Negatív érték nem elfogadott!");
            }

            return width * height;
        }

        static void Main(string[] args)
        {
            Console.Write("A téglalap egyik oldala: ");
            double width = Convert.ToDouble(Console.ReadLine());

            Console.Write("A téglalap másik oldala: ");
            double height = Convert.ToDouble(Console.ReadLine());

            try
            {
                double area = Rectangle.CalculateArea(width, height);
                Console.WriteLine($"A téglalap területe: {area}");
            }
            catch (Exception ex)
            { Console.WriteLine(ex.Message); }

            Console.ReadKey();
        }
    }
}

