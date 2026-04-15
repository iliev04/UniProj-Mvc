using FootballClubAPI.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

public class Player
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    public DateOnly BirthDate { get; set; }

    [MaxLength(30)]
    public string Position { get; set; } = string.Empty;

    public int JerseyNumber { get; set; }

    public double MarketValue { get; set; }

    [ForeignKey("Team")]
    public int TeamId { get; set; }
    public Team? Team { get; set; }

}
