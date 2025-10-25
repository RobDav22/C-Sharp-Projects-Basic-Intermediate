using System;

namespace Juego_Dados
{
    class Program
    {
        static void Main(string[] args)
        {
            int playerRandomNum;
            int enemyRandomNum;

            int playerPoints = 0;
            int enemyPoints = 0;

            Random random = new Random();

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Presiona cualquier tecla para girar el dado.");

                Console.ReadKey();

                playerRandomNum = random.Next(1, 7);
                Console.WriteLine("Sacaste un " + playerRandomNum);

                Console.WriteLine("...");
                System.Threading.Thread.Sleep(1000);

                enemyRandomNum = random.Next(1, 7);
                Console.WriteLine("La IA enemiga sacó " + enemyRandomNum);

                if(playerRandomNum > enemyRandomNum)
                {
                    playerPoints++;
                    Console.WriteLine("¡El jugador gana la ronda!");
                }
                else if(playerRandomNum < enemyRandomNum)
                {
                    enemyPoints++;
                    Console.WriteLine("¡La IA enemiga gana la ronda!");
                }
                else
                {
                    Console.WriteLine("¡Empate!");
                }
                Console.WriteLine("La puntuación actual es - Jugador: " + playerPoints + ". Enemigo " + enemyPoints + ".");
                Console.WriteLine();
            }

            if(playerPoints > enemyPoints)
            {
                Console.WriteLine("¡Has ganado!");
            }
            else if(playerPoints < enemyPoints)
            {
                Console.WriteLine("¡Has perdido!");
            }
            else
            {
                Console.WriteLine("¡Han empatado!");
            }

            Console.ReadKey();
        }
    }
}