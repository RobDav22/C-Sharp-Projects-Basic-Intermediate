using System;

namespace ShapeArea
{
    class Program
    {
        static void Main(string[] args)
        {
            string answer;
            float result;

            Console.WriteLine("¿De qué figura te gustaría encontrar el área? Por favor ingresa una 'r' para rectángulo o cualquier otra tecla para el círculo");

            answer = Console.ReadLine();

            if (answer == "r")
            {
                Console.WriteLine("Por favor ingresa la altura del rectángulo");
                float height = float.Parse(Console.ReadLine());

                Console.WriteLine("Por favor ingresa el ancho del rectángulo");
                float width = float.Parse(Console.ReadLine());

                result = height * width;
            }
            else
            {
                Console.WriteLine("por favor ingresa el radio del círculo");
                float radius = float.Parse(Console.ReadLine());

                result = (float)Math.PI * (radius * radius);
            }

            Console.WriteLine("El resultado es " + result);
            Console.ReadKey();
        }
    }
}