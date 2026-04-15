using System.ComponentModel.DataAnnotations;

namespace FootballClubAPI.Models.Auth
{
    /// <summary>
    /// Данни за вход в системата.
    /// </summary>
    public class LoginDto
    {
        /// <summary>
        /// Потребителско име.
        /// </summary>
        [Required]
        public string Username { get; set; }

        /// <summary>
        /// Парола.
        /// </summary>
        [Required]
        public string Password { get; set; }
    }
}