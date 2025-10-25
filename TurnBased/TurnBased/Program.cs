using System;

namespace TurnBased
{
    class Program
    {
        static void Main(string[] args)
        {
            int playerHP = 40;
            int enemyHP = 20;

            int playerAttack = 5;
            int enemyAttack = 7;

            int healAmount = 5;

            Random random = new Random();

            while(playerHP > 0 && enemyHP > 0)
            {
                //Player turn
                Console.WriteLine("-- Turno del jugador --");
                Console.WriteLine("La salud del jugador es " + playerHP + ". La salud del enemigo es " + enemyHP);
                Console.WriteLine("Ingresa 'a' para atacar o 'h' para curarte.");

                string choice = Console.ReadLine();

                if(choice == "a")
                {
                    enemyHP -= playerAttack;
                    Console.WriteLine("¡El jugador ataca al enemigo e inflinge " + playerAttack + " puntos de daño!");
                }
                else
                {
                    playerHP += healAmount;
                    Console.WriteLine("¡El jugador restaura " + healAmount + " puntos de salud!");
                }

                // Enemy turn
                if(enemyHP > 0)
                {
                    Console.WriteLine("-- Turno del enemigo --");
                    Console.WriteLine("La salud del jugador es " + playerHP + ". La salud del enemigo es " + enemyHP);

                    int enemyChoice = random.Next(0, 2);

                    if(enemyChoice == 0)
                    {
                        playerHP -= enemyAttack;
                        Console.WriteLine("¡El enemigo ataca al jugador e inflinge " + enemyAttack + " puntos de daño!");
                    }
                    else
                    {
                        enemyHP += healAmount;
                        Console.WriteLine("¡El enemigo restaura " + healAmount + " puntos de salud!");
                    }
                }
            }
            if(playerHP > 0)
            {
                Console.WriteLine("¡Felicidades, has ganado!");
            }
            else
            {
                Console.WriteLine("¡Has perdido!");
            }
        }
    }
}