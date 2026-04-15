using System.ComponentModel.DataAnnotations;

namespace FootballClubAPI.Dto
{
    /// <summary>
    /// Данни за редактиране на съществуващ футболист.
    /// </summary>
    public class UpdatePlayerDto
    {
        /// <summary>
        /// Собствено име на футболиста.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Фамилно име на футболиста.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Дата на раждане.
        /// </summary>
        public DateOnly BirthDate { get; set; }

        /// <summary>
        /// Позиция на терена.
        /// </summary>
        [MaxLength(30)]
        public string Position { get; set; } = string.Empty;

        /// <summary>
        /// Номер на фланелката.
        /// </summary>
        public int JerseyNumber { get; set; }

        /// <summary>
        /// Пазарна стойност.
        /// </summary>
        public double MarketValue { get; set; }

        /// <summary>
        /// ID на отбора, в който играе футболистът.
        /// </summary>
        [Required]
        public int TeamId { get; set; }
    }
}