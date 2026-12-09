using System;
using System.Collections.Generic;

public static class ScenarioLibrary
{
    public static List<Scenario> GetMainScenarios()
    {
        return new List<Scenario>
        {
            CreateScenario1(),
            CreateScenario2(),
            CreateScenario3(),
            CreateScenario4(),
            CreateScenario5()
        };
    }

    public static List<SpecialScenario> GetSpecialScenarios()
    {
        return new List<SpecialScenario>
        {
            CreateSpecialScenario1(),
            CreateSpecialScenario2()
        };
    }

    public static List<Ending> GetEndings()
    {
        return new List<Ending>
        {
            new Ending("Congratulations! Your choices paid off!", "You live a long and happy life. You are very sucessful.", 3.6f, 80, 85, 10),
            new Ending("TODO", "TODO", 2.6f, 60, 60, 25),
            new Ending("TODO", "TODO", 1.2f, 30, 30, 60),
            new Ending("TODO", "TODO", 0.0f, 0, 0, 100)
        };
    }

    // MAIN SCENARIOS

    private static Scenario CreateScenario1()
    {
        return new Scenario(
            "TODO: Title",
            "TODO: Description",
            new List<Choice>
            {
                new Choice(
                    "TODO: Good choice 1",
                    "TODO: Outcome",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Good choice 2",
                    "TODO: Outcome",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Drug-related bad choice",
                    "TODO: Outcome",
                    Choice.ChoiceType.Bad, true,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Bad choice 2",
                    "TODO: Outcome",
                    Choice.ChoiceType.Bad, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Support choice",
                    "TODO: Outcome",
                    Choice.ChoiceType.Support, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                )
            }
        );
    }

    private static Scenario CreateScenario2()
    {
        return new Scenario(
            "TODO: Title",
            "TODO: Description",
            new List<Choice>
            {
                new Choice(
                    "TODO: Good choice 1",
                    "TODO: Outcome",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Good choice 2",
                    "TODO: Outcome",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Drug-related bad choice",
                    "TODO: Outcome",
                    Choice.ChoiceType.Bad, true,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Bad choice 2",
                    "TODO: Outcome",
                    Choice.ChoiceType.Bad, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Support choice",
                    "TODO: Outcome",
                    Choice.ChoiceType.Support, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                )
            }
        );
    }

    private static Scenario CreateScenario3()
    {
        return new Scenario(
            "TODO: Title",
            "TODO: Description",
            new List<Choice>
            {
                new Choice(
                    "TODO: Good choice 1",
                    "TODO: Outcome",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Good choice 2",
                    "TODO: Outcome",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Drug-related bad choice",
                    "TODO: Outcome",
                    Choice.ChoiceType.Bad, true,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Bad choice 2",
                    "TODO: Outcome",
                    Choice.ChoiceType.Bad, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Support choice",
                    "TODO: Outcome",
                    Choice.ChoiceType.Support, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                )
            }
        );
    }

    private static Scenario CreateScenario4()
    {
        return new Scenario(
            "TODO: Title",
            "TODO: Description",
            new List<Choice>
            {
                new Choice(
                    "TODO: Good choice 1",
                    "TODO: Outcome",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Good choice 2",
                    "TODO: Outcome",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Drug-related bad choice",
                    "TODO: Outcome",
                    Choice.ChoiceType.Bad, true,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Bad choice 2",
                    "TODO: Outcome",
                    Choice.ChoiceType.Bad, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Support choice",
                    "TODO: Outcome",
                    Choice.ChoiceType.Support, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                )
            }
        );
    }

    private static Scenario CreateScenario5()
    {
        return new Scenario(
            "TODO: Title",
            "TODO: Description",
            new List<Choice>
            {
                new Choice(
                    "TODO: Good choice 1",
                    "TODO: Outcome",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Good choice 2",
                    "TODO: Outcome",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Drug-related bad choice",
                    "TODO: Outcome",
                    Choice.ChoiceType.Bad, true,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Bad choice 2",
                    "TODO: Outcome",
                    Choice.ChoiceType.Bad, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Support choice",
                    "TODO: Outcome",
                    Choice.ChoiceType.Support, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                )
            }
        );
    }

    // SPECIAL SCENARIOS

    private static SpecialScenario CreateSpecialScenario1()
    {
        return new SpecialScenario(
            "TODO: Title",
            "TODO: Description",
            new List<Choice>
            {
                new Choice(
                    "TODO: Good choice 1",
                    "TODO: Outcome",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Good choice 2",
                    "TODO: Outcome",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Drug-related bad choice",
                    "TODO: Outcome",
                    Choice.ChoiceType.Bad, true,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Bad choice 2",
                    "TODO: Outcome",
                    Choice.ChoiceType.Bad, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Support choice",
                    "TODO: Outcome",
                    Choice.ChoiceType.Support, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                )
            },
            0.0f, 2.0f,
            0, 100,
            0, 100,
            0, 100
        );
    }

    private static SpecialScenario CreateSpecialScenario2()
    {
        return new SpecialScenario(
            "TODO: Title",
            "TODO: Description",
            new List<Choice>
            {
                new Choice(
                    "TODO: Good choice 1",
                    "TODO: Outcome",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Good choice 2",
                    "TODO: Outcome",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Drug-related bad choice",
                    "TODO: Outcome",
                    Choice.ChoiceType.Bad, true,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Bad choice 2",
                    "TODO: Outcome",
                    Choice.ChoiceType.Bad, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                ),
    
                new Choice(
                    "TODO: Support choice",
                    "TODO: Outcome",
                    Choice.ChoiceType.Support, false,
                    0, 0.0f, 0, 100,
                    0, 0.0f, 0, 0
                )
            },
            0.0f, 4.0f,
            0, 100,
            0, 100,
            50, 100
        );
    }
}
