public interface INumberGenerator
{
    int Next(int min, int max);
}

public class RandomNumberGenerator:INumberGenerator
{
    public int Next(int min, int max) => Random.Shared.Next(min, max + 1);
}

