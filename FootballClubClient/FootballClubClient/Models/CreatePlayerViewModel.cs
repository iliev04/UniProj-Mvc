using System.ComponentModel.DataAnnotations;

namespace FootballClubClient.Models
{
    public class CreatePlayerViewModel
    {
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateOnly BirthDate { get; set; }

        [MaxLength(30)]
        public string Position { get; set; } = string.Empty;

        [Required]
        public int JerseyNumber { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public double MarketValue { get; set; }

        [Required]
        public int TeamId { get; set; }
    }
}
