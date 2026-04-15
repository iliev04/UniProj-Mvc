using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FootballClubAPI.Models
{
    public class Match
    {
        public int Id { get; set; }

        [ForeignKey("HomeTeam")]
        public int HomeTeamId { get; set; }

        [ForeignKey("AwayTeam")]
        public int AwayTeamId { get; set; }

        public DateOnly Date { get; set; }

        [Required]
        [MaxLength(100)]
        public string Stadium { get; set; } = string.Empty;

        public int HomeGoals { get; set; }

        public int AwayGoals { get; set; }

        public Team? HomeTeam { get; set; }
        public Team? AwayTeam { get; set; }
    }
}
