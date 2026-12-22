using ConsoleApp1;

var game = new Game(new Difficulty("Средний", 1, 100, 7),
    "player", new RandomNumberGenerator());
new ConsoleNotifier().Subscribe(game);
while (!game.IsOver)
{
    game.MakeGuess(ConsoleInput.ReadInt("ваше число: ", 1, 100));
}

