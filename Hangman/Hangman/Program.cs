string word = "hello";

int maxLives = 7;
int currentLives = maxLives;

bool win = false;

List<char> guessedLetters = new List<char>();

while(currentLives > 0 && !win)
{
    foreach(char c in word)
    {
        if(guessedLetters.Contains(c))
            Console.Write(c);
        else
            Console.Write("_");
    }
    Console.WriteLine("\n¡Adivina la palabra!");
    Console.WriteLine(currentLives + "/" + maxLives + " vidas restantes.");

    char guess = Convert.ToChar(Console.ReadLine());

    if (word.Contains(guess) && !guessedLetters.Contains(guess))
        Console.WriteLine("¡Acertaste!");
    else
    {
        Console.WriteLine("Incorrecto...");
        currentLives--;
    }
    guessedLetters.Add(guess);

    bool wordComplete = true;

    foreach(char c in word)
        if (!guessedLetters.Contains(c)) 
            wordComplete = false;

    win = wordComplete;
}

if(win)
    Console.WriteLine("¡Felicidades, tú ganas!");
else
    Console.WriteLine("Perdiste...");