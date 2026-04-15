using System.ComponentModel.DataAnnotations;

public class CreateTeamViewModel
{
    public string Name { get; set; } = string.Empty;
    public string AgeGroup { get; set; } = string.Empty;
    public string CoachName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public DateOnly Founded { get; set; }
    public double Budget { get; set; }
}