Random rand = new Random();
int secretNumber = rand.Next(1, 101);
int guess = 0;
int tries = 0;
string input;

Console.WriteLine("угадай число вiд 1-100");

while (guess != secretNumber)
{
    input = Console.ReadLine();
    tries++;

 
    guess = int.Parse(input);

    if (guess < secretNumber)
    {
        Console.WriteLine("твое шисло менше чем загадоное");
    }
    else if (guess > secretNumber)
    {
        Console.WriteLine("твое число больше чем загадоное");
    }
}

Console.WriteLine("Молодец! ти угадал число " + secretNumber + " всеголиш за " + tries +" попиток");