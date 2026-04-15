using System.ComponentModel.DataAnnotations;

public class Team
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50)]
    public string AgeGroup { get; set; } = string.Empty;

    [MaxLength(50)]
    public string CoachName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Country { get; set; } = string.Empty;

    public DateOnly Founded { get; set; }

    public double Budget { get; set; }

    // Премахнато ICollection<Player> Players
}