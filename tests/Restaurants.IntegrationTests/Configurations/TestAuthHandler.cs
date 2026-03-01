using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Restaurants.Infrastructure.Constants;

namespace Restaurants.IntegrationTests.Configurations;

public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string AuthenticationScheme = "Test";

    public TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
                           ILoggerFactory logger,
                           UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        Context.Request.Headers.TryGetValue("X-Test-User-Id", out var userId);
        Context.Request.Headers.TryGetValue("X-Test-Role", out var role);
        Context.Request.Headers.TryGetValue("X-Test-Date-Of-Birth", out var dateOfBirth);
        Context.Request.Headers.TryGetValue("X-Test-Country", out var country);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Task.FromResult(AuthenticateResult.Fail("No test user provided."));
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, string.IsNullOrEmpty(role) ? "User" : role.ToString())
        };
        
        if (!string.IsNullOrWhiteSpace(dateOfBirth) && DateOnly.TryParse(dateOfBirth, out var parsedDate))
        {
            claims.Add(new Claim(AppClaimTypes.DateOfBirth, parsedDate.ToString(AppClaimTypes.DateOfBirthFormat)));
        }

        if (!string.IsNullOrWhiteSpace(country))
        {
            claims.Add(new Claim(AppClaimTypes.Country, country.ToString()));
        }

        var identity = new ClaimsIdentity(claims, AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, AuthenticationScheme);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}