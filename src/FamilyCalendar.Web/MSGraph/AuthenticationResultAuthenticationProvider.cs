using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Identity.Client;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;

namespace FamilyCalendar.Web.MSGraph
{
    public class AuthenticationResultAuthenticationProvider : IAuthenticationProvider
    {
        private readonly AuthenticationResult _authResult;

        public AuthenticationResultAuthenticationProvider(AuthenticationResult authResult)
        {
            _authResult = authResult;
        }

        public Task AuthenticateRequestAsync(RequestInformation request, Dictionary<string, object> additionalAuthenticationContext = null, CancellationToken cancellationToken = default)
        {
            request.Headers.Add("Authorization", $"Bearer {_authResult.AccessToken}");
            return Task.CompletedTask;
        }
    }
}