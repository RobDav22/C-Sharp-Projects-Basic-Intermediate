using System;

namespace Calculadora
{
    class Program
    {
        static void Main (string[] args)
        {
            float num1;
            float num2;
            float result;

            string answer; 

            Console.WriteLine("¡Hola, bienvenido al programa Calculadora!");
            Console.WriteLine("Por favor ingresa tu primer número.");

            num1 = float.Parse(Console.ReadLine());

            Console.WriteLine("Por favor ingresa tu segundo número");

            num2 = float.Parse(Console.ReadLine());

            Console.WriteLine("¿Qué tipo de operación te gustaría usar?");
            Console.WriteLine("Por favor ingresa 's' para sumar, 'r' para restar, 'm' para multiplicar o cualquier otra tecla para dividir.");

            answer = Console.ReadLine().ToLower();

            if (answer == "s")
            {
                result = num1 + num2;
            }
            else if(answer == "r")
            {
                result = num1 - num2;
            }
            else if(answer == "m")
            {
                result = num1 * num2;
            }
            else
            {
                result = num2 == 0? float.NaN : num1 / num2;
            }

            if(float.IsNaN(result))
            {
                Console.WriteLine("¡No puedes dividir entre 0!");
            }
            else
            {
                Console.WriteLine("El resultado es " + result);
            }

            Console.WriteLine("¡Gracias por usar el programa Calculadora! ^^");

            Console.ReadKey();
        }
    }
}