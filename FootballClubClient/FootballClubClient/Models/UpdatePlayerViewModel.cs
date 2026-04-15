using System.ComponentModel.DataAnnotations;

namespace FootballClubClient.Models
{
    public class UpdatePlayerViewModel : CreatePlayerViewModel
    {
        [Required]
        public int Id { get; set; }
    }
}
