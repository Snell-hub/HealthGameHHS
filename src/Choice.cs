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
    /// Applies changes to player stats
    /// </summary>
    /// <param name="player">player.</param>
    public void Apply(Player player)
    {
		player.ModifyGPA((float)GPAChange);
		player.ModifyFocus(FocusChange); 
		player.ModifyJobPerformance(JobPerformanceChange);
		player.ModifyDependence(DependenceChange);
	}

}
