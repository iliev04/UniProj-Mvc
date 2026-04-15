using System;
using System.ComponentModel.DataAnnotations;

namespace FootballClubClient.Models
{
    public class TeamViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(50)]
        public string AgeGroup { get; set; }

        [MaxLength(50)]
        public string CoachName { get; set; }

        [MaxLength(50)]
        public string Country { get; set; }

        [DataType(DataType.Date)]
        public DateOnly Founded { get; set; }

        public double Budget { get; set; }
    }
}