namespace StockInvestmentsUI.Services
{
    public class TokenService
    {
        public string? AccessToken { get; private set; }
        public string? RefreshToken { get; private set; }

        public void SetTokens(string accessToken, string refreshToken)
        {
            AccessToken = accessToken;
            RefreshToken = refreshToken;
        }

        public void Clear()
        {
            AccessToken = null;
            RefreshToken = null;
        }

        public bool IsAuthenticated => !string.IsNullOrEmpty(AccessToken);
    }
}
