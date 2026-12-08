/// <summary>
/// Player class, stores and edits player values, such as the name and stats
/// </summary>
public class Player
{
	//Variables here
    public string Name { get; private set; }
    public byte Focus { get; private set; }
    public float GPA { get; private set; }
    public byte JobPerformance { get; private set; }
    public byte Stress { get; private set; }
    public byte Dependence { get; private set; }
    
    // Constructor, sets name and default starting stats
    public Player(string name)
    {
        Name = name;
        Focus = 75;
        GPA = 3.0f;
        JobPerformance = 75;
        Dependence = 0;
    }

    // Public methods

    /// <summary>
    /// Allows the editing of the Grade Point Average
    /// </summary>
    /// <param name="amount">The value in which GPA will be changed by.</param>
    /// <returns>Does not return anything</returns>
    public void ModifyGPA(float amount)
    {
       GPA = (float)(Math.Clamp(GPA + amount, 0.0, 4.0));
    }
    
    /// <summary>
    /// Allows the editing of the Focus score
    /// </summary>
    /// <param name="amount">The value in which Focus will be changed by.</param>
    /// <returns>Does not return anything</returns>
	public void ModifyFocus(int amount)
	{
		Focus = (byte)(Math.Clamp(Focus + amount, 0, 100));
	}
	
    /// <summary>
    /// Allows the editing of the Job Performance
    /// </summary>
    /// <param name="amount">The value in which Job Performance will be changed by.</param>
    /// <returns>Does not return anything</returns>
    public void ModifyJobPerformance(int amount)
	{
		Focus = (byte)(Math.Clamp(JobPerformance + amount, 0, 100));
	}
	
    /// <summary>
    /// Allows the editing of the Dependence (on the drugs)
    /// </summary>
    /// <param name="amount">The value in which Dependence will be changed by.</param>
    /// <returns>Does not return anything</returns>
    public void ModifyDependence(int amount)
	{
		Focus = (byte)(Math.Clamp(Dependence + amount, 0, 100));
	}
	
    /// <summary>
    /// Allows the editing of the user selected name
    /// </summary>
    /// <param name="name">The new name.</param>
    /// <returns>Does not return anything</returns>
	public void ChangeName(string name)
	{
		Name = name;
	}
	
}
