/// <summary>
///This class stores scenerio and choice information.
/// </summary>
public class Scenario
{
    
    public string Title { get; }
    public string Description { get; }
	public List<Choice> Choices { get; }

    // Constructor
	public Scenario(string Title, string Description, List<Choice> Choices)    
	{
        this.Title = Title;
        this.Description = Description; 
        this.Choices = Choices;
    }
}
