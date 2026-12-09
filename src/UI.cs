/// <summary>
/// The entire user interface
/// </summary>

using System;

public static class UI
{
    private const int Width = 60;

    /// <summary>
    /// Displays a horizontal divider.
    /// </summary>
    private static void Divider()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(new string('=', Width));
        Console.ResetColor();
    }

    /// <summary>
    /// Displays colored text.
    /// </summary>
    private static void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    /// <summary>
    /// Displays the game title.
    /// </summary>
    public static void ShowTitle()
    {
        Console.Clear();

        Divider();
        WriteColored("                    Health Game Hall High School", ConsoleColor.Cyan);
        Divider();

        Console.WriteLine();
        Console.WriteLine("Your choices lead to your future.");
        Console.WriteLine("Every decision can have huge consequences.");
        Console.WriteLine();
    }

    /// <summary>
    /// Receives the player's name.
    /// </summary>
    public static string GetName()
    {
        while (true)
        {
            Console.Write("Enter your name: ");

            string name = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowError("Please enter a name.");
                continue;
            }

            if (NameFilter.IsBlocked(name))
            {
                ShowError("This name is not permitted.");
                continue;
            }

            return name;
        }
    }

    /// <summary>
    /// Displays a graphical statistics bar.
    /// </summary>
    private static void ShowBar(
        string label,
        double value,
        double maximum,
        ConsoleColor color,
        string displayValue)
    {
        const int barWidth = 20;

        int filled = (int)Math.Round(value / maximum * barWidth);
        filled = Math.Clamp(filled, 0, barWidth);

        Console.Write($"{label,-18} [");

        Console.ForegroundColor = color;
        Console.Write(new string('#', filled));

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write(new string('-', barWidth - filled));

        Console.ResetColor();
        Console.WriteLine($"] {displayValue}");
    }

    /// <summary>
    /// Displays the player's current statistics.
    /// </summary>
    public static void ShowStats(Player player)
    {
        Divider();

        WriteColored($"PLAYER: {player.Name}", ConsoleColor.Cyan);
        Console.WriteLine();

        ShowBar("Focus", player.Focus, 100,
            ConsoleColor.Cyan, $"{player.Focus}/100");

        ShowBar("GPA", player.GPA, 4,
            ConsoleColor.Green, $"{player.GPA:F2}/4.00");

        ShowBar("Job Performance", player.JobPerformance, 100,
            ConsoleColor.Green, $"{player.JobPerformance}/100");

        ShowBar("Dependence", player.Dependence, 100,
            ConsoleColor.Red, $"{player.Dependence}/100");

        Divider();
    }

    /// <summary>
    /// Displays a scenario.
    /// </summary>
    public static void ShowScenario(Scenario scenario)
    {
        Console.WriteLine();

        WriteColored(
            scenario.Title.ToUpper(),
            ConsoleColor.Yellow
        );

        Console.WriteLine();
        Console.WriteLine(scenario.Description);
        Console.WriteLine();
    }

    /// <summary>
    /// Displays choices and their availability.
    /// </summary>
    public static void ShowChoices(Scenario scenario, Player player)
    {
        for (int i = 0; i < scenario.Choices.Count; i++)
        {
            Choice choice = scenario.Choices[i];

            if (!choice.IsAvailable(player))
            {
                WriteColored(
                    $"[{i + 1}] {choice.Description} (LOCKED)",
                    ConsoleColor.DarkGray
                );
            }
            else
            {
                WriteColored(
                    $"[{i + 1}] {choice.Description}",
                    ConsoleColor.White
                );
            }
        }

        Console.WriteLine();
    }

    /// <summary>
    /// Receives a numerical selection.
    /// </summary>
    public static int GetInput()
    {
        while (true)
        {
            Console.Write("Select an option: ");

            if (int.TryParse(Console.ReadLine(), out int selection))
            {
                return selection;
            }

            ShowError("Please enter a number.");
        }
    }

    /// <summary>
    /// Displays an error message.
    /// </summary>
    public static void ShowError(string message)
    {
        WriteColored(message, ConsoleColor.Red);
    }

    /// <summary>
    /// Displays the outcome of a selected choice.
    /// </summary>
    public static void ShowOutcome(Choice choice)
    {
        Console.WriteLine();
        Divider();

        WriteColored("OUTCOME", ConsoleColor.Yellow);

        Console.WriteLine();
        Console.WriteLine(choice.Outcome);
        Console.WriteLine();

        Divider();
    }

    /// <summary>
    /// Displays an educational fact.
    /// </summary>
    public static void ShowFact(string fact)
    {
        Console.WriteLine();
        Divider();

        WriteColored("DID YOU KNOW?", ConsoleColor.Cyan);

        Console.WriteLine();
        Console.WriteLine(fact);
        Console.WriteLine();

        Divider();
    }

    /// <summary>
    /// Displays the player's ending.
    /// </summary>
    public static void ShowEnding(Ending ending)
    {
        Console.Clear();

        Divider();
        WriteColored("YOUR FUTURE", ConsoleColor.Cyan);
        Divider();

        Console.WriteLine();

        WriteColored(ending.Title, ConsoleColor.Yellow);

        Console.WriteLine();
        Console.WriteLine(ending.Description);
        Console.WriteLine();

        Divider();

        WriteColored(
            "Don't let drugs decide your future.",
            ConsoleColor.Cyan
        );

        Console.WriteLine();
    }

    /// <summary>
    /// Displays credits and educational resources.
    /// </summary>
    public static void ShowCredits()
    {
        Console.Clear();

        Divider();
        WriteColored("HEALTH GAME - CREDITS", ConsoleColor.Cyan);
        Divider();

        Console.WriteLine();
        Console.WriteLine("Created and developed by D. Snell");
        Console.WriteLine();
        Console.WriteLine("AI development assistance:");
        Console.WriteLine("ChatGPT by OpenAI");
        Console.WriteLine();
        Console.WriteLine("Background music:");
        Console.WriteLine("Emotional Piano by triangelx");
        Console.WriteLine("CC0 1.0 Universal");
        Console.WriteLine();
        Console.WriteLine("Application icon: Health Icons (CC0)");
        Console.WriteLine("healthicons.org");
        Console.WriteLine();
        Console.WriteLine("UI sound effects: Kenney (CC0)");
        Console.WriteLine("kenney.nl/assets/ui-audio");
        Console.WriteLine();
        Console.WriteLine("Audio technology: Raylib / Raylib-cs");
        Console.WriteLine("Source code license: The Unlicense. This software is dedicated to the public domain.");
        Console.WriteLine();
        Console.WriteLine("Educational Sources:");
		Console.WriteLine();
		Console.WriteLine("Bugbee et al. (2019).");
		Console.WriteLine("Substance Use, Academic Performance, and Academic");
		Console.WriteLine("Engagement Among High School Seniors.");
		Console.WriteLine("Journal of School Health, 89(2), 145-156.");
		Console.WriteLine("https://doi.org/10.1111/josh.12723");
		Console.WriteLine();
		Console.WriteLine("National Safety Council.");
		Console.WriteLine("Substance Use.");
		Console.WriteLine("https://www.nsc.org/workplace/workplace-wellbeing-hub/risk-based-education-resources/substance-use");
		Console.WriteLine();
		Console.WriteLine("U.S. Drug Enforcement Administration.");
		Console.WriteLine("How Does Drug Use Affect Your High School Grades?");
		Console.WriteLine("https://www.justthinktwice.gov/how-does-drug-use-affect-your-high-school-grades");
		Console.WriteLine();
		Console.WriteLine("Sugue, M. (2024). Addiction Group.");
		Console.WriteLine("The Relationship Between Substance Abuse");
		Console.WriteLine("and Academic Performance.");
		Console.WriteLine("https://www.addictiongroup.org/resources/academic-performance-statistics/");
		Console.WriteLine();
		Console.WriteLine("Gameplay statistics are fictional.");
		Console.WriteLine();
        Console.WriteLine("Created for educational purposes.");
        Console.WriteLine();
        Console.WriteLine("Need support?");
        Console.WriteLine("SAMHSA: 1-800-662-4357");
        Console.WriteLine("FindTreatment.gov");
        Console.WriteLine();
        Divider();
    }

    /// <summary>
    /// Waits for the player to continue.
    /// </summary>
    public static void WaitForContinue()
    {
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("Press any key to continue...");
        Console.ResetColor();

        Console.ReadKey(true);
        Console.WriteLine();
    }
}
