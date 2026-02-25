using System.ComponentModel.DataAnnotations;

namespace StockInvestmentsUI.Models
{
    public class RegisterModel
    {
        /// <summary>
        /// 
        /// </summary>
        [Required(ErrorMessage = "Email is required.")]
        public string Email { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Role { get; set; } = "admin";
    }
}
