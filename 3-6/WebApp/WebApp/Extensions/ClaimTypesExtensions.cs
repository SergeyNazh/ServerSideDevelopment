using System.Security.Claims;

namespace WebApp.Extensions
{
    public static class ClaimTypesExtensions
    {
        extension (ClaimTypes)
        {
            public static string UserId => "uid";
        }
    }
}
