using System;
using System.ComponentModel.DataAnnotations;

namespace FootballClubClient.Models
{
    public class MatchViewModel
    {
        public int Id { get; set; }

        [Required]
        public int HomeTeamId { get; set; }

        [Required]
        public int AwayTeamId { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        [MaxLength(100)]
        public string Stadium { get; set; }

        public int HomeGoals { get; set; }
        public int AwayGoals { get; set; }
    }
}