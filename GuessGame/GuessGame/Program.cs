using System;

namespace GuessGame
{
    class Program
    {
        static void Main(string[] args)
        {
            bool isCorrectGuess = false;
            Random random = new Random();

            int randomNum = random.Next(1, 11);

            Console.WriteLine("¡Bienvenido al juego de adivinar un número!");
            Console.WriteLine("Un número entre 1 y 10 se generará.");
            Console.WriteLine("Si adivinas el número correcto, ¡tú ganas!");

            while (!isCorrectGuess)
            {
                Console.WriteLine("Por favor ingresa tu suposición");
                int guess = Convert.ToInt32(Console.ReadLine());

                if (guess > randomNum)
                {
                    Console.WriteLine("Tu suposición es demasiado alta");
                }
                else if (guess < randomNum)
                {
                    Console.WriteLine("Tu suposición es demasiado baja");
                }
                else
                {
                    Console.WriteLine("¡Correcto!");
                    isCorrectGuess = true;
                }
            }

            Console.WriteLine("¡Felicidades, has ganado el juego!");

            Console.ReadKey();
        }
    }
}