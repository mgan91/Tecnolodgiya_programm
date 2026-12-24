namespace ConsoleApp1;

public interface IStatisticsStorage
{
    void Add(GameResult result);
    List<GameResult> LoadAll();
}


public class FileStatisticsStorage : IStatisticsStorage
{
    private const string FileName = "stats.txt";

    public void Add(GameResult r)
    {
        string name = r.Player.Replace(';', ' ');
        File.AppendAllLines(FileName, new[] { $"{name};{r.Difficulty};{r.Won};{r.Attempts}" });
    }

    public List<GameResult> LoadAll()
    {
        var results = new List<GameResult>();
        if (!File.Exists(FileName)) return results;

        foreach (string line in File.ReadAllLines(FileName))
        {
            string[] p = line.Split(';');
            results.Add(new GameResult(p[0], p[1], bool.Parse(p[2]), int.Parse(p[3])));
        }
        return results;
    }
}

public class StatisticsService
{
    private readonly IStatisticsStorage _storage;

    public StatisticsService(IStatisticsStorage storage) => _storage = storage;

    public void Subscribe(Game game) => game.Finished += OnFinished;

    private void OnFinished(GameResult result, int secret) => _storage.Add(result);

    public void Show()
    {
        List<GameResult> results = _storage.LoadAll();
        Console.WriteLine($"Игр: {results.Count}, побед: {results.Count(r => r.Won)}");
    }
}