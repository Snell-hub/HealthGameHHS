/// <summary>
/// Description of what this class does.
/// </summary>
public class Ending
{
	
public string Title { get; }
public string Description { get; }

public float MinimumGPA { get; }
public byte MinimumFocus { get; }
public byte MinimumJobPerformance { get; }
public byte MaximumDependence { get; }


	// Constructor
    public Ending(
    string Title,
    string Description,
    float MinimumGPA,
    byte MinimumFocus,
    byte MinimumJobPerformance,
    byte MaximumDependence
)
{
    this.Title = Title;
    this.Description = Description;
    this.MinimumGPA = MinimumGPA;
    this.MinimumFocus = MinimumFocus;
    this.MinimumJobPerformance = MinimumJobPerformance;
    this.MaximumDependence = MaximumDependence;
}

    // Public methods

    /// <summary>
    /// Checks if the player is eligable for the ending.
    /// </summary>
    /// <param name="player">player.</param>
    /// <returns>True or false depending on eligability..</returns>
    public bool IsEligible(Player player)  {
		if (player.GPA >= MinimumGPA && player.Focus >= MinimumFocus && player.JobPerformance >= MinimumJobPerformance && player.Dependence <= MaximumDependence)
		return true;
		else
		return false;
	}
}
