using Microsoft.AspNetCore.Identity;

namespace Nadra.Api.Services
{
    public interface IJwtTokenService
    {
        string CreateToken(IdentityUser user, IEnumerable<string> roles);
    }
}
