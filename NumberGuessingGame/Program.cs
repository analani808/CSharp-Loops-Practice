Random random = new Random();
int secretNumber = random.Next(1, 101);
int userGuess = 0;

Console.WriteLine("I have chosen a random number between 1 and 100.");

while (userGuess != secretNumber)
{
    Console.Write("Enter your guess: ");
    userGuess = int.Parse(Console.ReadLine());

    if (userGuess < secretNumber)
    {
        Console.WriteLine("Too low! Try a higher number.");
    }
    else if (userGuess > secretNumber)
    {
        Console.WriteLine("Too high! Try a lower number.");
    }
    else
    {
        Console.WriteLine($"Congratulations! You guessed the number: {secretNumber}");
    }
}

