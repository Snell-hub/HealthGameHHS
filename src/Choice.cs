/// <summary>
/// This class will apply changes from user choices and will check if choices are availible 
/// </summary>
public class Choice
{
	
    // General information
    public string Description { get; private set; }
    public string Outcome { get; private set; }
	public bool IsDrugRelated { get; set; }
	public ChoiceType Type { get; }

    // Requirements
    public byte RequiredFocus { get; }
    public float RequiredGPA { get; }
    public byte RequiredJobPerformance { get; }
    public byte MaximumDependence { get; }

    // Consequences
    public int FocusChange { get; set; }
    public float GPAChange { get; set; }
    public int JobPerformanceChange { get; set; }
    public int DependenceChange { get; set; }

	public enum ChoiceType
	{
		Good,
		Bad,
		Support
	}
	
    // Constructor
public Choice(
    string Description,
    string Outcome,
    ChoiceType Type,
    bool IsDrugRelated,
    byte RequiredFocus,
    float RequiredGPA,
    byte RequiredJobPerformance,
    byte MaximumDependence,
    int FocusChange,
    float GPAChange,
    int JobPerformanceChange,
    int DependenceChange
)    {
        this.Description = Description;
        this.Outcome = Outcome;
        this.Type = Type;
        this.RequiredFocus = RequiredFocus;
        this.RequiredGPA = RequiredGPA;
        this.RequiredJobPerformance = RequiredJobPerformance;
        this.MaximumDependence = MaximumDependence;
        this.FocusChange = FocusChange;
        this.GPAChange = GPAChange;
        this.JobPerformanceChange = JobPerformanceChange;
        this.DependenceChange = DependenceChange;
        this.IsDrugRelated = IsDrugRelated;
    }

    // Public methods

    /// <summary>
    /// Checks if a choice is available to the player
    /// </summary>
    /// <param name="player">player.</param>
    /// <returns>Returns true or false depending on if the player can use the choice.</returns>
    public bool IsAvailable(Player player)
    {
		if (this.Type == ChoiceType.Support || (this.Type == ChoiceType.Bad))
        return true;
        else {
			if (this.Type == ChoiceType.Good && (player.Focus < RequiredFocus || player.GPA < RequiredGPA || player.JobPerformance < RequiredJobPerformance || player.Dependence > MaximumDependence))
			return false;
			else
			return true;
		}
    }

/// <summary>
/// Applies the consequences of the selected choice to the player
/// </summary>
/// <param name="player">The player whose stats will be changed.</param>
/// <returns>Does not return anything</returns>
public void Apply(Player player)
{
    float multiplier = 1.0f;

    if (IsDrugRelated)
    {
        multiplier += Math.Min(4, player.Dependence / 20) * 0.25f;
    }

    player.ModifyFocus((int)Math.Round(
        FocusChange < 0 ? FocusChange * multiplier : FocusChange));

    player.ModifyGPA(
        GPAChange < 0 ? GPAChange * multiplier : GPAChange);

    player.ModifyJobPerformance((int)Math.Round(
        JobPerformanceChange < 0 ? JobPerformanceChange * multiplier : JobPerformanceChange));

    player.ModifyDependence(DependenceChange);
}

}
