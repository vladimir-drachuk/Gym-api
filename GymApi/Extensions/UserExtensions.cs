using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace GymApi.Extensions
{
    public static class UserExtensions
    {
        /// <summary>
        /// Reads user id from JWT claims. JwtBearer often maps inbound "sub" to <see cref="ClaimTypes.NameIdentifier"/>,
        /// so both are checked.
        /// </summary>
        public static Guid? GetUserId(this ClaimsPrincipal user)
        {
            var raw = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(raw) && Guid.TryParse(raw, out var userId))
            {
                return userId;
            }

            return null;
        }
    }
}
