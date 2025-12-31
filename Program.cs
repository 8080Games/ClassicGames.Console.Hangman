using ClassicGames.Console;
using ClassicGames.Engine;
using ClassicGames.Games;

namespace ClassicGames.Console.Hangman;

class Program
{
    static void Main(string[] args)
    {
        var runner = new HangmanRunner();
        runner.Run();
    }
}

class HangmanRunner : ConsoleGameRunner
{
    protected override GameEngine CreateGame()
    {
        return HangmanGame.CreateGame();
    }
}
