namespace ConsoleApp1;

public class ConsoleNotifier
{
    
    public void Subscribe(Game game)
    {

        game.GuessMade += ongueesmadde;
        game.Finished += onfinished;
    }

    private void ongueesmadde(guessresult hint, int left)
    {
        if(hint ==  guessresult.correct) return;
        string text = hint == guessresult.high ? "больше" : "меньше";
        Console.WriteLine($"{text} оставшиеся попытки: {left}");

    }

    private void onfinished(GameResult result, int secret)
    {
        Console.WriteLine(result.Won ? $"победа!!!!! попыток:{result.Attempts}" 
                                       : $"проиграли хахаха, " +
                                         $"было загадано: {secret}");
        
    }
    
}