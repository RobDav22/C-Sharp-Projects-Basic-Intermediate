using TBB;

Unit player = new Unit(100, 20, 12, "Gato salvaje");
Unit enemy = new Unit(75, 10, 7, "Mago enemigo");
Random random = new Random(); 

while(!player.IsDead && !enemy.IsDead)
{
    Console.WriteLine(player.UnitName + " HP = " + player.Hp + ". " + enemy.UnitName + " HP = " + enemy.Hp);
    Console.WriteLine("¡Turno del jugador! ¿Qué vas hacer?");
    string choice = Console.ReadLine();

    if (choice == "a")
        player.Attack(enemy);
    else if (choice == "c")
        player.Heal();

    if (player.IsDead || enemy.IsDead) break;

    Console.WriteLine(player.UnitName + " HP = " + player.Hp + "." + enemy.UnitName + " HP = " + enemy.Hp);

    Console.WriteLine("¡Turno del enemigo!");

    int rand = random.Next(0, 2);

    if (rand == 0)
        enemy.Attack(player);
    else
        enemy.Heal();
}