namespace ConsoleApp1;

public class Settings
{
    public string PlayerName { get; set; } = "Игрок";
    public Difficulty Custom { get; set; } = new("Свой", 1, 200, 8);
}

public interface ISettingsStorage
{
    Settings Load();
    void Save(Settings settings);
}
public class FileSettingsStorage : ISettingsStorage
{
    private const string FileName = "settings.txt";

    public Settings Load()
    {
        var settings = new Settings();
        if (!File.Exists(FileName)) return settings;

        string[] lines = File.ReadAllLines(FileName);
        settings.PlayerName = lines[0];
        settings.Custom = new Difficulty("Свой",
            int.Parse(lines[1]), int.Parse(lines[2]), int.Parse(lines[3]));
        return settings;
    }

    public void Save(Settings settings)
    {
        File.WriteAllLines(FileName, new[]
        {
            settings.PlayerName,
            settings.Custom.Min.ToString(),
            settings.Custom.Max.ToString(),
            settings.Custom.Attempts.ToString()
        });
    }
}

public class SettingsMenu
{
    private readonly ISettingsStorage _storage;

    public SettingsMenu(ISettingsStorage storage) => _storage = storage;

    public void Show()
    {
        Settings settings = _storage.Load();

        string name = ConsoleInput.ReadText($"Имя ({settings.PlayerName}): ");
        if (name != "") settings.PlayerName = name;

        int min = ConsoleInput.ReadInt("Минимальное число: ", -1000000, 999999);
        int max = ConsoleInput.ReadInt("Максимальное число: ", min + 1, 1000000);
        int attempts = ConsoleInput.ReadInt("Количество попыток: ", 1, 100);
        settings.Custom = new Difficulty("Свой", min, max, attempts);

        _storage.Save(settings);
        Console.WriteLine("Настройки сохранены.");
    }
}