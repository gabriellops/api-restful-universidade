using Microsoft.AspNetCore.Http;

namespace Universidade.Domain.Utils
{
    public  static class ClaimUtils
    {
        public static string GetClaim(this HttpContext httpContext, string claimTypes)
        {
            var claim = httpContext?.User?.Claims;

            if (claim != null && claim.Any())
                return claim.FirstOrDefault(x => x.Type.Equals(claimTypes)).Value;

            return null;
        }
    }
}