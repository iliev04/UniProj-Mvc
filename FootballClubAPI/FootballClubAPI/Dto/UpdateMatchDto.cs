using System.ComponentModel.DataAnnotations;

namespace FootballClubAPI.Dto
{
    /// <summary>
    /// Данни за редактиране на съществуващ мач.
    /// </summary>
    public class UpdateMatchDto
    {
        /// <summary>
        /// Дата на провеждане на мача.
        /// </summary>
        [Required]
        public DateOnly Date { get; set; }

        /// <summary>
        /// Име на стадиона, на който се провежда мачът.
        /// </summary>
        [Required(ErrorMessage = "Stadium is required.")]
        [MaxLength(100, ErrorMessage = "Stadium name cannot exceed 100 characters.")]
        public string Stadium { get; set; } = string.Empty;

        /// <summary>
        /// Брой отбелязани голове от домакина.
        /// </summary>
        public int HomeGoals { get; set; }

        /// <summary>
        /// Брой отбелязани голове от госта.
        /// </summary>
        public int AwayGoals { get; set; }

        /// <summary>
        /// ID на домакинския отбор.
        /// </summary>
        [Required]
        public int HomeTeamId { get; set; }

        /// <summary>
        /// ID на гостуващия отбор.
        /// </summary>
        [Required]
        public int AwayTeamId { get; set; }
    }
}