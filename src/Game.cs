using System;
using System.Collections.Generic;

/// <summary>
/// Game class, runs the game and manages the scenarios,
/// player, special events and endings
/// </summary>
public class Game
{
    //Variables here
    private readonly Player player;
    private readonly List<Scenario> scenarios;
    private readonly List<SpecialScenario> specialScenarios;
    private readonly List<Ending> endings;

    // Constructor, creates the player and loads the scenarios and endings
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

    // Public methods

    /// <summary>
    /// Runs the main game and displays the educational facts
    /// </summary>
    /// <returns>Does not return anything</returns>
    public void Start()
    {
        int scenarioNumber = 0;

        // Runs each of the main scenarios in order
        foreach (Scenario scenario in scenarios)
        {
            RunScenario(scenario);
            CheckSpecialEvents();

            scenarioNumber++;

            // Displays facts after certain scenarios
            switch (scenarioNumber)
            {
                case 1:
                    UI.ShowFact("surveys indicate that heavy-drinking students in college are anywhere from 10% to 20% less likely to maintain top-tier grades than those who don't drink or drink minimally.");
                    Audio.PlayVoice("fact1.ogg");
                    UI.WaitForContinue();
                    Audio.StopVoice();
                    break;

                case 3:
                    // Randomly selects between facts 2 and 4
                    if (Random.Shared.Next(2) == 0)
                    {
                        UI.ShowFact("A study of 9,578 high school seniors found that students who used substances in the past year had 74% higher odds of receiving low grades.");
                        Audio.PlayVoice("fact2.ogg");
                    }
                    else
                    {
                        UI.ShowFact("Workers with substance use disorders miss approximately 25 days of work annually, compared to 15 days for the average worker.");
                        Audio.PlayVoice("fact4.ogg");
                    }

                    Console.WriteLine();
                    Console.WriteLine("Play again to potentially discover a different fact!");
                    UI.WaitForContinue();
                    Audio.StopVoice();
                    break;

                case 5:
                    UI.ShowFact("When you use drugs, it interferes with the normal traffic patterns that the neurotransmitters, chemical messengers inside the brain, use.");
                    Audio.PlayVoice("fact3.ogg");
                    UI.WaitForContinue();
                    Audio.StopVoice();
                    break;
            }
        }

        // Displays the ending and credits after the game
        DetermineEnding();
        UI.WaitForContinue();
        Audio.StopVoice();
        UI.ShowCredits();
        UI.WaitForContinue();
        Audio.StopVoice();
    }

    // Private methods

    /// <summary>
    /// Runs the selected scenario and allows the player to make a choice
    /// </summary>
    /// <param name="scenario">The scenario which will be run.</param>
    /// <returns>Does not return anything</returns>
    private void RunScenario(Scenario scenario)
    {
        Console.Clear();

        UI.ShowStats(player);
        UI.ShowScenario(scenario);

        if (scenario is SpecialScenario special)
        {
            Audio.PlayVoice($"special{specialScenarios.IndexOf(special) + 1}.ogg");
        }
        else
        {
            Audio.PlayVoice($"scenario{scenarios.IndexOf(scenario) + 1}.ogg");
        }
        UI.ShowChoices(scenario, player);

        // Repeats until the player makes a valid choice
        while (true)
        {
            int selection = UI.GetInput();

            // Checks if the selected choice exists
            if (selection < 1 || selection > scenario.Choices.Count)
            {
                UI.ShowError("Invalid selection.");
                continue;
            }

            Choice choice = scenario.Choices[selection - 1];

            // Checks if the player meets the requirements of the choice
            if (!choice.IsAvailable(player))
            {
                UI.ShowError("This choice is unavailable.");
                continue;
            }

            // Applies the consequences of the selected choice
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
    /// Checks if the player meets the requirements for any special scenarios
    /// </summary>
    /// <returns>Does not return anything</returns>
    private void CheckSpecialEvents()
    {
        foreach (SpecialScenario scenario in specialScenarios)
        {
            if (scenario.CanTrigger(player))
            {
                // Prevents the scenario from occurring again
                scenario.MarkTriggered();
                RunScenario(scenario);
            }
        }
    }

    /// <summary>
    /// Determines which ending the player will receive based on their stats
    /// </summary>
    /// <returns>Does not return anything</returns>
    private void DetermineEnding()
    {
        // Selects the first ending in which the requirements are met
        foreach (Ending ending in endings)
        {
            if (ending.IsEligible(player))
            {
                UI.ShowEnding(ending);

                // Plays the voiceover corresponding to the ending
                Audio.PlayVoice(
                    $"ending{endings.IndexOf(ending) + 1}.ogg"
                );

                return;
            }
        }

        UI.ShowError("No eligible ending was found.");
    }
}
