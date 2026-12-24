using ConsoleApp1;

var generator = new RandomNumberGenerator();
var settingsStorage = new FileSettingsStorage();
var settingsMenu = new SettingsMenu(settingsStorage);
var statictics = new StatisticsService(new FileStatisticsStorage());
var notifier = new ConsoleNotifier();


void Play()
{
    Settings settings = settingsStorage.Load();
    Difficulty[] levels =
    {
        new("ХАЛЯВА", 1, 50, 10),
        new("СРЕДНИЙ", 1, 100, 7),
        new("ТЯЖ", 1, 350, 8),
        settings.Custom
    };
    
    Console.WriteLine(("1 - ХАЛЯВА, 2 - СРЕДНИЙ, 3 - ТЯЖ, 4 - придумайте самт"));
    Difficulty level = levels[ConsoleInput.ReadInt("Уровень:", 1, 4) - 1];
    
    var game = new Game(level,settings.PlayerName,generator);
    notifier.Subscribe(game);
    statictics.Subscribe(game);
    while (!game.IsOver)
    {
        game.MakeGuess(ConsoleInput.ReadInt($"Число от {level.Min} до {level.Max}:", 
            level.Min, level.Max));
    }
}

while (true)
{
    Console.WriteLine("\n1-играть 2 - настройки 3 - статистика 0 - выход ");


    int choice = ConsoleInput.ReadInt("> ", 0, 3);
    if (choice == 0) break;
    if (choice == 1) Play();
    if (choice == 2) settingsMenu.Show();
    if  (choice == 3) statictics.Show();

}







