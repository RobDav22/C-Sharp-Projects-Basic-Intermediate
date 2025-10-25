using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyTempConverter
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("¡Bienvenido! Por favor ingresa 'd' para usar el convertidor de divisas o lo que sea para usar el convertidor de temperatura.");
            string answer = Console.ReadLine();

            if(answer == "d")
            {
                Console.WriteLine("Has seleccionado el convertidor de divisas.");
                Console.WriteLine("Por favor ingresa 'a' para convertir de libras o lo que sea para convertir de euros.");
                string choice = Console.ReadLine();
                if (choice == "a")
                {
                    Console.WriteLine("Por favor ingresa tu cantidad de libras esterlinas");
                    float pounds = float.Parse(Console.ReadLine());
                    float euros = pounds * 1.16f;
                    Console.WriteLine("La cantidad en euros es " + euros.ToString("0.00"));   
                }
                else
                {
                    Console.WriteLine("Por favor ingresa tu cantidad de euros ");
                    float euros = float.Parse(Console.ReadLine());
                    float pounds = euros / 1.16f;
                    Console.WriteLine("La cantidad en libras esterlinas es " + pounds.ToString("0.00"));
                }
            }
            else
            {
                Console.WriteLine("¡Bienvenido al convertidor de temperatura!");
                Console.WriteLine("Por favor ingresa 'a' para convertir de grados celsius o lo que sea para convertir de grados farenheit.");
                string choice = Console.ReadLine();

                if (choice == "a")
                {
                    Console.WriteLine("Ingresa la temperatura en celsius.");
                    float celsius = float.Parse(Console.ReadLine());
                    float farenheit = celsius * 1.8f + 32f;
                    Console.WriteLine("La temperatura en farenhient es " + farenheit.ToString("0.00"));
                }
                else
                {
                    Console.WriteLine("Por favor ingresa la temperatura en farenheit.");
                    float farenheit = float.Parse(Console.ReadLine());
                    float celsius = (farenheit - 32) / 1.8f;
                    Console.WriteLine("La temperatura en celsius es " + celsius.ToString("0.00"));
                }
            }
            Console.ReadKey();
        }
    }
}