using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polygons
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Shape> shapes = new List<Shape>
            {
                new Square(5),
                new Circle(3)
            };

            foreach (var shape in shapes)
            {
                Console.WriteLine($"Area: {shape.CalculateArea():F2}");
                Console.WriteLine($"Perimeter: {shape.CalculatePerimeter():F2}");

                // Eğer shape aynı zamanda IDrawable ise Draw metodunu çağır
                if (shape is IDrawable drawable)
                {
                    drawable.Draw(); // sadece şeklin adını yazdıracak
                }

                Console.WriteLine(new string('-', 25));
            }

            // Program bitmeden konsolda sonuçları görmek için bekleyebilirsiniz
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();

        }
    }
}
