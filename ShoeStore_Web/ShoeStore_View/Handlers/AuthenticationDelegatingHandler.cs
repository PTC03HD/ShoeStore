using Microsoft.Extensions.Options;
using ShoeStore_View.Model;
using ShoeStore_View.Services.Cookie;
using System.Net.Http.Headers;

namespace ShoeStore_View.Handlers
{
    public class AuthenticationDelegatingHandler : DelegatingHandler
    {
        private readonly ICookieServices cookieService;
        public AuthenticationDelegatingHandler(ICookieServices cookieService)
        {
            this.cookieService = cookieService;
        }
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var token = cookieService.GetAccessToken();
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}
