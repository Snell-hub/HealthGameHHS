/// <summary>
/// This class starts the gane
/// </summary>
using System;

public class Program
{
    private static bool muted;

    public static void Main(string[] args)
    {
        if (Array.Exists(args, arg =>
            arg == "--help" || arg == "-h"))
        {
            ShowHelp();
            return;
        }

        muted = Array.Exists(args, arg =>
            arg == "--mute" || arg == "-m");

        try
        {
            if (!muted)
            {
                Audio.Initialize();
                Audio.PlayMusic();
            }

            MainMenu();
        }
        finally
        {
            Audio.Shutdown();
        }
    }

    private static void MainMenu()
    {
        while (true)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("                     HEALTH GAME HHS");
            Console.WriteLine(new string('=', 60));
            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine("Don't let drugs decide your future.");
            Console.WriteLine();

            Console.WriteLine("[1] Start Game");
            Console.WriteLine(
                $"[2] Audio: {(muted ? "DISABLED" : "ENABLED")}"
            );
            Console.WriteLine("[3] Help");
            Console.WriteLine("[4] Credits");
            Console.WriteLine("[5] Exit");

            Console.WriteLine();
            Console.Write("Select an option: ");

            string? input = Console.ReadLine();

            if (input == null) return;

            switch (input.Trim())
            {
                case "1":
                    Audio.PlayClick();
                    StartGame();
                    break;

                case "2":
                    ToggleAudio();
                    break;

                case "3":
                    Audio.PlayClick();
                    Console.Clear();
                    ShowHelp();
                    UI.WaitForContinue();
                    break;

                case "4":
                    Audio.PlayClick();
                    UI.ShowCredits();
                    UI.WaitForContinue();
                    break;

                case "5":
                    return;

                default:
                    UI.ShowError("Invalid selection.");
                    UI.WaitForContinue();
                    break;
            }
        }
    }

    private static void ToggleAudio()
    {
        if (muted)
        {
            Audio.Initialize();
            Audio.PlayMusic();
            muted = false;
            Audio.PlayClick();
        }
        else
        {
            Audio.Shutdown();
            muted = true;
        }
    }

    private static void StartGame()
    {
        while (true)
        {
            Game game = new Game();
            game.Start();

            Console.WriteLine();
            Console.WriteLine("[1] Play again");
            Console.WriteLine("[2] Return to main menu");
            Console.Write("Select an option: ");

            if (Console.ReadLine()?.Trim() != "1")
                return;
        }
    }

    private static void ShowHelp()
    {
        Console.WriteLine("HEALTH GAME HHS - HELP");
        Console.WriteLine(new string('=', 60));
        Console.WriteLine();
        Console.WriteLine("Enter the number of your desired choice.");
        Console.WriteLine("Your decisions affect four statistics:");
        Console.WriteLine();
        Console.WriteLine("  Focus");
        Console.WriteLine("  GPA");
        Console.WriteLine("  Job Performance");
        Console.WriteLine("  Dependence");
        Console.WriteLine();
        Console.WriteLine("Some choices require certain statistics.");
        Console.WriteLine("Support options are always available.");
        Console.WriteLine("Different decisions lead to different endings.");
        Console.WriteLine();
        Console.WriteLine("Command-line options:");
        Console.WriteLine("  --help, -h    Display help");
        Console.WriteLine("  --mute, -m    Start with audio disabled");
        Console.WriteLine();
    }
}
