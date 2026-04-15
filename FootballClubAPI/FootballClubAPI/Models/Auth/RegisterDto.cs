using System.ComponentModel.DataAnnotations;

namespace FootballClubAPI.Models.Auth
{
    /// <summary>
    /// Данни за регистрация на нов потребител.
    /// </summary>
    public class RegisterDto
    {
        /// <summary>
        /// Потребителско име.
        /// </summary>
        [Required(ErrorMessage = "Username is required.")]
        [MaxLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
        public string Username { get; set; }

        /// <summary>
        /// Имейл адрес.
        /// </summary>
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [MaxLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; }

        /// <summary>
        /// Парола (минимум 6 символа).
        /// </summary>
        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; }
    }
}