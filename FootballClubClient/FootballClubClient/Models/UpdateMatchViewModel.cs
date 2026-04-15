using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FootballClubClient.Models
{
    public class UpdateMatchViewModel
    {
        public int Id { get; set; }

        [Required]
        public int HomeTeamId { get; set; }

        [Required]
        public int AwayTeamId { get; set; }

        [DataType(DataType.Date)]
        public DateOnly Date { get; set; }

        [Required]
        [MaxLength(100)]
        public string Stadium { get; set; }

        [Range(0, 100)]
        public int HomeGoals { get; set; }

        [Range(0, 100)]
        public int AwayGoals { get; set; }

        //public IEnumerable<SelectListItem> TeamSelectList { get; set; }
    }
}