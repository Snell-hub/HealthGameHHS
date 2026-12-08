/// <summary>
/// Special scenerio stuff, checks if it can display
/// </summary>
public class SpecialScenario : Scenario
{
// Trigger requirements
public float MinimumGPA { get; }
public float MaximumGPA { get; }

public byte MinimumFocus { get; }
public byte MaximumFocus { get; }

public byte MinimumJobPerformance { get; }
public byte MaximumJobPerformance { get; }

public byte MinimumDependence { get; }
public byte MaximumDependence { get; }

// Trigger state
public bool HasTriggered { get; private set; }


// Constructor
public SpecialScenario(
    string Title,
    string Description,
    List<Choice> Choices,
    float MinimumGPA,
    float MaximumGPA,
    byte MinimumFocus,
    byte MaximumFocus,
    byte MinimumJobPerformance,
    byte MaximumJobPerformance,
    byte MinimumDependence,
    byte MaximumDependence
) : base(Title, Description, Choices)
{
    this.MinimumGPA = MinimumGPA;
    this.MaximumGPA = MaximumGPA;
    this.MinimumFocus = MinimumFocus;
    this.MaximumFocus = MaximumFocus;
    this.MinimumJobPerformance = MinimumJobPerformance;
    this.MaximumJobPerformance = MaximumJobPerformance;
    this.MinimumDependence = MinimumDependence;
    this.MaximumDependence = MaximumDependence;
    this.HasTriggered = false;
    }
    
    // Public methods

    /// <summary>
    /// Checks if the special event can be triggered
    /// </summary>
    /// <param name="player">player.</param>
    /// <returns>True or false depending on if the even can triger.</returns>
    public bool CanTrigger(Player player)
    {
       if (HasTriggered == false &&
        player.GPA >= MinimumGPA &&
        player.GPA <= MaximumGPA &&
        player.Focus >= MinimumFocus &&
        player.Focus <= MaximumFocus &&
        player.JobPerformance >= MinimumJobPerformance &&
        player.JobPerformance <= MaximumJobPerformance &&
        player.Dependence >= MinimumDependence &&
        player.Dependence <= MaximumDependence)
    {
        return true;
    }
    else
    {
        return false;
    }
    }
    
    /// <summary>
    /// Marks the event as triggered.
    /// </summary>
    public void MarkTriggered()
    {
		    HasTriggered = true;
	}
}
