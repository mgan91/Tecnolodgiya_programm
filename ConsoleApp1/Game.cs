public enum guessresult {high, low, correct }


public record GameResult(string Player, string Difficulty,
    bool Won, int Attempts);

public class Game
{
    private readonly int _secret;
    private readonly string _player;
    
    
    public Difficulty Difficulty { get; }
    public int AttemptsUsed { get; private set; }
    public bool IsOver { get; private set; }
    
    
    public event Action<guessresult, int>? GuessMade;   
    public event Action<GameResult, int>? Finished; 

    public Game(Difficulty difficulty, string player, INumberGenerator generator)
    {
        Difficulty = difficulty;
        _player = player;
        _secret = generator.Next(difficulty.Min, difficulty.Max);
    }

    public void MakeGuess(int number)
    {
        if (IsOver) return;

        AttemptsUsed++;
        guessresult hint = number < _secret ? guessresult.high
            : number > _secret ? guessresult.low
            : guessresult.correct;
        int left = Difficulty.Attempts - AttemptsUsed;
        GuessMade?.Invoke(hint, left);

        if (hint == guessresult.correct || left == 0)
        {
            IsOver = true;
            var result = new GameResult(_player, Difficulty.Name, hint == guessresult.correct, AttemptsUsed);
            Finished?.Invoke(result, _secret);
        }
    }
}