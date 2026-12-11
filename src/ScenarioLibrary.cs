/// <summary>
/// This class stores the scenarios and endings
/// </summary>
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
            new Ending("Ending 1: Bright Future.", "Congratulations! Your choices paid off!, You live a long and happy life. You are very successful.", 3.6f, 80, 85, 10),
            new Ending("Ending 2: On the Right Track", "You kept your grades in a safe range, didn't get fired, and didn't get addicted. Continue making healthy decisions and reach out for support when you need it.", 2.6f, 60, 60, 25),
            new Ending("Ending 3: Rebuilding Your Future", "Some opportunities have become harder to reach, but your future is still yours. Seeking support today can make a difference tomorrow.", 1.6f, 35, 35, 65),
            new Ending("Ending 4: A Difficult Road", "You have a difficult life ahead. Substance misuse has affected your education and employment. But your story isn't over. Recovery is possible. Reach out to a trusted adult, or healthcare professional.", 0.0f, 0, 0, 100)
        };
    }

    // MAIN SCENARIOS

    private static Scenario CreateScenario1()
    {
        return new Scenario(
            "Peer Pressure",
            "Its Friday evening. Your friends invite you to a party. You have a work shift tomorrow morning, and someone at the party offers you drugs, insisting that trying them once won't hurt",
            new List<Choice>
            {
                new Choice(
                    "Refuse and leave early",
                    "You get a good night's sleep and do great work tomorrow.",
                    Choice.ChoiceType.Good, false,
                    50, 2.0f, 45, 55,
                    10, 0.20f, 10, 0
                ),
    
                new Choice(
                    "Refuse but stay at the party",
                    "You don't take any drugs but you get worse sleep.",
                    Choice.ChoiceType.Good, false,
                    20, 1.0f, 20, 85,
                    5, 0.10f, 5, 0
                ),
    
                new Choice(
                    "Give in to peer pressure",
                    "You take some of the drugs you have been offered. You feel strange...",
                    Choice.ChoiceType.Bad, true,
                    0, 0.0f, 0, 100,
                    -20, -0.35f, -20, 25
                    
                ),
    
                new Choice(
                    "Stay out extremely late without using drugs",
                    "You don't take any drugs but your sleep is ruined!",
                    Choice.ChoiceType.Bad, false,
                    0, 0.0f, 0, 100,
                    -10, -0.10f, -10, 0
                ),
    
                new Choice(
                    "Contact someone you trust for support",
                    "You seek support. You feel good about this.",
                    Choice.ChoiceType.Support, false,
                    0, 0.0f, 0, 100,
                    8, 0.10f, 8, -25
                )
            }
        );
    }

    private static Scenario CreateScenario2()
    {
        return new Scenario(
            "Quiz Tomorrow",
            "There is a quiz tomorrow, you are stressed. You think about misusing prescription stimulants to help you cram.",
            new List<Choice>
            {
                new Choice(
                    "Study thoroughly",
                    "You spend the evening studying thoroughly and completing practice questions.",
                    Choice.ChoiceType.Good, false,
                    50, 2.0f, 45, 55,
                    10, 0.20f, 10, 0
                ),
    
                new Choice(
                    "Study lightly",
                    "You review your notes briefly and get a full night's sleep.",
                    Choice.ChoiceType.Good, false,
                    20, 1.0f, 20, 85,
                    5, 0.10f, 5, 0
),
                new Choice(
                    "'It can't be that bad, it's only a little'",
                    "You take the drugs. You don't feel so good...",
                    Choice.ChoiceType.Bad, true,
                    0, 0.0f, 0, 100,
                    -20, -0.35f, -20, 25
                ),
    
                new Choice(
                    "I'm tired, ill take a nap'",
                    "You fall asleep but run out of time to study",
                    Choice.ChoiceType.Bad, false,
                    0, 0.0f, 0, 100,
                    -10, -0.10f, -10, 0
                ),
    
                new Choice(
                    "Contact someone you trust for support",
                    "You seek support. You feel good about this.",
                    Choice.ChoiceType.Support, false,
                    0, 0.0f, 0, 100,
                    8, 0.10f, 8, -25
                )
            }
        );
    }

    private static Scenario CreateScenario3()
    {
        return new Scenario(
            "A Difficult Shift",
            "You're exhausted before a long shift at your part-time job. A coworker offers you a drug, claiming it'll help you get through the evening.",
            new List<Choice>
            {
                new Choice(
                    "Stay focused",
                    "You manage your workload responsibly and take scheduled breaks",
                    Choice.ChoiceType.Good, false,
                    50, 2.0f, 45, 55,
                    10, 0.20f, 10, 0
                ),
    
                new Choice(
                    "Request a shorter shift",
                    "You get a shorter shift, you feel good.",
                    Choice.ChoiceType.Good, false,
                    20, 1.0f, 20, 85,
                    5, 0.10f, 5, 0
                ),
    
                new Choice(
                    "Accept the coworker's offer",
                    "You take the drugs, you feel better, but only for the moment.",
                    Choice.ChoiceType.Bad, true,
                    0, 0.0f, 0, 100,
                    -20, -0.35f, -20, 25
                ),
    
                new Choice(
                    "Skip work",
                    "You skip work without notifying your manager, they aren't too happy about that.",
                    Choice.ChoiceType.Bad, false,
                    0, 0.0f, 0, 100,
                    -10, -0.10f, -10, 0
                ),
    
                new Choice(
                    "Contact someone you trust for support",
                    "You seek support. You feel good about this.",
                    Choice.ChoiceType.Support, false,
                    0, 0.0f, 0, 100,
                    8, 0.10f, 8, -25
                )
            }
        );
    }

    private static Scenario CreateScenario4()
    {
        return new Scenario(
            "Escaping Stress",
            "Between school, work and personal responsibilities, you're feeling overwhelmed. Someone suggests using drugs to relax and forget about your problems.",
            new List<Choice>
            {
                new Choice(
                    "Exercise and organize your responsibilities.",
                    "You start to feel better, You even perform better too!",
                    Choice.ChoiceType.Good, false,
                    50, 2.0f, 45, 55,
                    10, 0.20f, 10, 0
                ),
    
                new Choice(
                    "Take the evening off to relax",
                    "You relax, but make sure you don't miss any assignments!",
                    Choice.ChoiceType.Good, false,
                    20, 1.0f, 20, 85,
                    5, 0.10f, 5, 0
                ),
    
                new Choice(
                    "Use drugs to escape your problems",
                    "The drugs make you drowsy. You miss your deadlines.",
                    Choice.ChoiceType.Bad, true,
                    0, 0.0f, 0, 100,
                    -20, -0.35f, -20, 25
                ),
    
                new Choice(
                    "Ignore all your responsibilities",
                    "You stay up playing video games all night, missing assignments pile up...",
                    Choice.ChoiceType.Bad, false,
                    0, 0.0f, 0, 100,
                    -10, -0.10f, -10, 0
                ),
    
                new Choice(
                    "Contact someone you trust for support",
                    "You seek support. You feel good about this.",
                    Choice.ChoiceType.Support, false,
                    0, 0.0f, 0, 100,
                    8, 0.10f, 8, -25
                )
            }
        );
    }

    private static Scenario CreateScenario5()
    {
        return new Scenario(
            "An Important Opportunity",
            "You've been offered an interview for a competitive internship. However, you're nervous about your ability to perform well.",
            new List<Choice>
            {
                new Choice(
                    "Prepare thoroughly and attend the interview",
                    "You did well in the interview! Good job!",
                    Choice.ChoiceType.Good, false,
                    50, 2.0f, 45, 55,
                    10, 0.20f, 10, 0
                ),
    
                new Choice(
                    "Attend with minimal preparation",
                    "You attend but you don't give off as good of an impression as you would like. Good thing you had good interview skills.",
                    Choice.ChoiceType.Good, false,
                    20, 1.0f, 20, 85,
                    5, 0.10f, 5, 0
                ),
    
                new Choice(
                    "Misuse medication to manage your nervousness",
                    "Intoxicated, you fumble the interview.",
                    Choice.ChoiceType.Bad, true,
                    0, 0.0f, 0, 100,
                    -20, -0.35f, -20, 25
                ),
    
                new Choice(
                    "Don't show up",
                    "You miss the oppertunity.",
                    Choice.ChoiceType.Bad, false,
                    0, 0.0f, 0, 100,
                    -10, -0.10f, -10, 0
                ),
    
                new Choice(
                    "Contact someone you trust for support",
                    "You seek support. You feel good about this.",
                    Choice.ChoiceType.Support, false,
                    0, 0.0f, 0, 100,
                    8, 0.10f, 8, -25
                )
            }
        );
    }

    // SPECIAL SCENARIOS

    private static SpecialScenario CreateSpecialScenario1()
    {
        return new SpecialScenario(
            "Academic Probation",
            "Your grades have fallen significantly. Your guidance counselor warns you that you're at risk of not graduating on time.",
            new List<Choice>
            {
                new Choice(
                    "Develop a study plan and complete missing assignments",
                    "Your grades begin to improve, as well as your skills.",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    10, 0.20f, 10, 0
                ),
    
                new Choice(
                    "Attend after-school tutoring",
                    "Your grades begin to improve.",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    5, 0.10f, 5, 0
                ),
    
                new Choice(
                    "Misuse stimulants to catch up on schoolwork",
                    "You suffer from anxiety and restlessness as a result and you cannot finish your work...",
                    Choice.ChoiceType.Bad, true,
                    0, 0.0f, 0, 100,
                    -20, -0.35f, -20, 25
                ),
    
                new Choice(
                    "Ignore the warning",
                    "You risk not graduating on time.",
                    Choice.ChoiceType.Bad, false,
                    0, 0.0f, 0, 100,
                    -10, -0.10f, -10, 0
                ),
    
                new Choice(
                    "Contact someone you trust for support",
                    "You seek support. You feel good about this.",
                    Choice.ChoiceType.Support, false,
                    0, 0.0f, 0, 100,
                    8, 0.10f, 8, -25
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
            "Losing Control",
            "Substance use is becoming increasingly difficult to control. You're struggling to concentrate at school and have received complaints about your performance at work.",
            new List<Choice>
            {
                new Choice(
                    "Commit to a recovery plan with professional guidance.",
                    "You benefit from professional guidance. Your life begins to turn around.",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    10, 0.20f, 10, -30
                ),
    
                new Choice(
                    "Acknowledge the problem and schedule an appointment with a healthcare professional.",
                    "You put off going to someone immediately but you do recognize the issue. ",
                    Choice.ChoiceType.Good, false,
                    0, 0.0f, 0, 100,
                    5, 0.10f, 5, 0
                ),
    
                new Choice(
                    "Continue using substances to cope",
                    "You take more drugs to cope with taking too many drugs.",
                    Choice.ChoiceType.Bad, true,
                    0, 0.0f, 0, 100,
                    -25, -0.4f, -25, 30
                ),
    
                new Choice(
                    "Deny that anything is wrong",
                    "You just deny the problem, it feels safer in the moment but won't get you very far.",
                    Choice.ChoiceType.Bad, false,
                    0, 0.0f, 0, 100,
                    -10, -0.10f, -10, 0
                ),
    
                new Choice(
                    "Contact someone you trust for support",
                    "You seek support. You feel good about this.",
                    Choice.ChoiceType.Support, false,
                    0, 0.0f, 0, 100,
                    8, 0.10f, 8, -25
                )
            },
            0.0f, 4.0f,
            0, 100,
            0, 100,
            50, 100
        );
    }
}


