public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            Audio.Initialize();
            Audio.PlayMusic();

            Game game = new Game();
            game.Start();
        }
        finally
        {
            Audio.Shutdown();
        }
    }
}
