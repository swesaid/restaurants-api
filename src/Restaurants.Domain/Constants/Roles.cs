using System.Collections.Frozen;

namespace Restaurants.Domain.Constants;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Owner = "Owner";
    public const string User = "User";
    
    public static readonly FrozenSet<string> All = new[]
    {
        Admin,
        Owner,
        User
    }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
}