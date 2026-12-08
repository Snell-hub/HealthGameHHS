/// <summary>
/// Orchestrates the game
/// </summary>
using System;
using System.Collections.Generic;

public class Game
{
    private readonly Player player;
    private readonly List<Scenario> scenarios;
    private readonly List<SpecialScenario> specialScenarios;
    private readonly List<Ending> endings;

    public Game()
    {
        UI.ShowTitle();
        Audio.PlayVoice("intro.ogg");

        player = new Player(UI.GetName());
        Audio.StopVoice();

        scenarios = ScenarioLibrary.GetMainScenarios();
        specialScenarios = ScenarioLibrary.GetSpecialScenarios();
        endings = ScenarioLibrary.GetEndings();
    }

    /// <summary>
    /// Runs the main game.
    /// </summary>
    public void Start()
    {
        int scenarioNumber = 0;

        foreach (Scenario scenario in scenarios)
        {
            RunScenario(scenario);
            CheckSpecialEvents();

            scenarioNumber++;

            switch (scenarioNumber)
            {
                case 1:
                    UI.ShowFact("TODO: Fact 1");
                Audio.PlayVoice("fact1.ogg");
                    UI.WaitForContinue();
        Audio.StopVoice();
                    break;

                case 3:
                    if (Random.Shared.Next(2) == 0)
                    {
                        UI.ShowFact("TODO: Fact 2");
                Audio.PlayVoice("fact2.ogg");
                    }
                    else
                    {
                        UI.ShowFact("TODO: Fact 4");
                Audio.PlayVoice("fact4.ogg");
                    }

                    Console.WriteLine();
                    Console.WriteLine("Play again to potentially discover a different fact!");
                    UI.WaitForContinue();
        Audio.StopVoice();
                    break;

                case 5:
                    UI.ShowFact("TODO: Fact 3");
                Audio.PlayVoice("fact3.ogg");
                    UI.WaitForContinue();
        Audio.StopVoice();
                    break;
            }
        }

        DetermineEnding();
        UI.WaitForContinue();
        Audio.StopVoice();
        UI.ShowCredits();
        UI.WaitForContinue();
        Audio.StopVoice();
    }

    private void RunScenario(Scenario scenario)
    {
        Console.Clear();

        UI.ShowStats(player);
        UI.ShowScenario(scenario);
        UI.ShowChoices(scenario, player);

        while (true)
        {
            int selection = UI.GetInput();

            if (selection < 1 || selection > scenario.Choices.Count)
            {
                UI.ShowError("Invalid selection.");
                continue;
            }

            Choice choice = scenario.Choices[selection - 1];

            if (!choice.IsAvailable(player))
            {
                UI.ShowError("This choice is unavailable.");
                continue;
            }

            Audio.PlayClick();
            choice.Apply(player);

            UI.ShowOutcome(choice);
            UI.ShowStats(player);
            UI.WaitForContinue();
        Audio.StopVoice();

            break;
        }
    }

    /// <summary>
    /// Checks whether any special events should occur.
    /// </summary>
    private void CheckSpecialEvents()
    {
        foreach (SpecialScenario scenario in specialScenarios)
        {
            if (scenario.CanTrigger(player))
            {
                scenario.MarkTriggered();
                RunScenario(scenario);
            }
        }
    }

    /// <summary>
    /// Selects the first eligible ending.
    /// </summary>
    private void DetermineEnding()
    {
        foreach (Ending ending in endings)
        {
            if (ending.IsEligible(player))
            {
                
                UI.ShowEnding(ending);
                Audio.PlayVoice(
                    $"ending{endings.IndexOf(ending) + 1}.ogg"
                );

                return;
            }
        }

        UI.ShowError("No eligible ending was found.");
    }
}
