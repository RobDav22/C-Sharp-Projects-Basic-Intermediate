using System;

namespace Rock_Paper_Scissors
{
    class  Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            int playerScore = 0;
            int enemyScore = 0;

            Console.WriteLine("¡Bienvenido a piedra papel o tijera!");

            while(playerScore != 3 && enemyScore != 3)
            {
                Console.WriteLine("Puntos del jugador - " + playerScore + ". Puntos del enemigo " + enemyScore + ".");
                Console.WriteLine("Por favor ingresa 'r' para piedra, 'p' para papel o lo que sea para tijeras");
                string playerChoice = Console.ReadLine();

                int enemyChoice = random.Next(0, 3);

                if(enemyChoice == 0)
                {
                    Console.WriteLine("El enemigo escoge piedra.");

                    switch (playerChoice)
                    {
                        case "r":
                            Console.WriteLine("¡Empate!");
                            break;
                        case "p":
                            Console.WriteLine("¡El jugador gana esta ronda!");
                            playerScore++;
                            break;
                        default:
                            Console.WriteLine("¡El enemigo gana esta ronda!");
                            enemyScore++;
                            break;
                    }
                }
                else if(enemyChoice == 1)
                {
                    Console.WriteLine("El enemigo escoge papel.");

                    switch (playerChoice)
                    {
                        case "r":
                            Console.WriteLine("¡El enemigo gana esta ronda!");
                            enemyScore++;
                            break;
                        case "p":
                            Console.WriteLine("¡Empate!");
                            break;
                        default:
                            Console.WriteLine("¡El jugador gana esta ronda!");
                            playerScore++;
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("El enemigo escoge tijera.");

                    switch (playerChoice)
                    {
                        case "r":
                            Console.WriteLine("¡El jugador gana esta ronda!");
                            playerScore++;
                            break;
                        case "p":
                            Console.WriteLine("¡El enemigo gana esta ronda!");
                            enemyScore++;
                            break;
                        default:
                            Console.WriteLine("¡Empate!");
                            break;
                    }
                }
            }
            if(playerScore == 3)
            {
                Console.WriteLine("¡Has ganado!");
            }
            else
            {
                Console.WriteLine("¡Has perdido!");
            }
        }
    }
}