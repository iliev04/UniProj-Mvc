using System.ComponentModel.DataAnnotations;

namespace FootballClubClient.Models
{
    public class PlayerViewModel
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateOnly BirthDate { get; set; }

        public string Position { get; set; } = string.Empty;

        public int JerseyNumber { get; set; }

        [DataType(DataType.Currency)]
        public double MarketValue { get; set; }

        public int TeamId { get; set; }
        public string? TeamName { get; set; }
    }
}
