using System;
using System.Collections.Generic;
using System.Security;
using System.Threading;
using System.Threading.Tasks;
using FamilyCalendar.Web.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;

namespace FamilyCalendar.Web.MSGraph
{
    public class AccountAuthenticationProvider : IAuthenticationProvider
    {
        private readonly AccountOptions _options;
        private readonly IOptions<Office365Options> _optionsAccessor;
        private AuthenticationResult _authResult;

        public AccountAuthenticationProvider(AccountOptions options, IOptions<Office365Options> optionsAccessor)
        {
            _options = options;
            _optionsAccessor = optionsAccessor;
        }

        public async Task AuthenticateRequestAsync(RequestInformation request, Dictionary<string, object> additionalAuthenticationContext = null, CancellationToken cancellationToken = default)
        {
            if (!AccessTokenValid())
            {
                _authResult = await AcquireAuthenticationAsync();
            }
            request.Headers.Add("Authorization", $"Bearer {_authResult.AccessToken}");
        }

        private async Task<AuthenticationResult> AcquireAuthenticationAsync()
        {
            var authority = $"https://login.microsoftonline.com/{_options.Tenant}/";
            var app = PublicClientApplicationBuilder.Create(_optionsAccessor.Value.ClientId)
                .WithAuthority(authority)
                .Build();
            string[] scopes = { "user.read", "calendars.read" };
            var password = GetSecureString(_options.Password);
            var authentication = await app.AcquireTokenByUsernamePassword(scopes, _options.Username, password).ExecuteAsync();
            return authentication;
        }

        private SecureString GetSecureString(string password)
        {
            var sp = new SecureString();
            foreach (var c in password)
            {
                sp.AppendChar(c);
            }
            return sp;
        }

        private bool AccessTokenValid()
        {
            if (_authResult == null)
            {
                return false;
            }

            var currentTime = DateTimeOffset.UtcNow.AddMinutes(5);
            if (_authResult.ExpiresOn < currentTime)
            {
                return false;
            }
            return true;
        }
    }
}