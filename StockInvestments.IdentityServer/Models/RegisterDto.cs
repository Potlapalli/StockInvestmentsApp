namespace StockInvestments.IdentityServer.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class RegisterDto
    {
        /// <summary>
        /// 
        /// </summary>
        public required string Email { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public required string Password { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public required string Role { get; set; }
    }
}
