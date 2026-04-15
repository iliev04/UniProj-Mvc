using System;
using System.ComponentModel.DataAnnotations;

namespace FootballClubClient.Models
{
    public class CreateMatchViewModel
    {
        [Required]
        [Display(Name = "Home Team")]
        public int HomeTeamId { get; set; }

        [Required]
        [Display(Name = "Away Team")]
        public int AwayTeamId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateOnly Date { get; set; }

        [Required]
        [MaxLength(100)]
        public string Stadium { get; set; }

        [Range(0, 100)]
        [Display(Name = "Home Goals")]
        public int HomeGoals { get; set; }

        [Range(0, 100)]
        [Display(Name = "Away Goals")]
        public int AwayGoals { get; set; }
    }
}