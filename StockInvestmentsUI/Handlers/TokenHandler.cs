using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Threading;
using StockInvestmentsUI.Services;
using System;
namespace StockInvestmentsUI.Handlers
{
    public class TokenHandler : DelegatingHandler
    {
        private readonly TokenService _tokenService;


        public TokenHandler(TokenService tokenService)
        {
              _tokenService = tokenService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(_tokenService.AccessToken))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", _tokenService.AccessToken);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
