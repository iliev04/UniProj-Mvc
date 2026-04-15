using System.ComponentModel.DataAnnotations;

namespace FootballClubAPI.Dto
{
    /// <summary>
    /// Данни за редактиране на съществуващ футболен отбор.
    /// </summary>
    public class UpdateTeamDto
    {
        /// <summary>
        /// Име на отбора.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Възрастова група.
        /// </summary>
        [MaxLength(50)]
        public string AgeGroup { get; set; } = string.Empty;

        /// <summary>
        /// Име на треньора.
        /// </summary>
        [MaxLength(50)]
        public string CoachName { get; set; } = string.Empty;

        /// <summary>
        /// Държава на отбора.
        /// </summary>
        [MaxLength(50)]
        public string Country { get; set; } = string.Empty;

        /// <summary>
        /// Дата на основаване на отбора.
        /// </summary>
        public DateOnly Founded { get; set; }

        /// <summary>
        /// Бюджет на отбора.
        /// </summary>
        public double Budget { get; set; }
    }
}