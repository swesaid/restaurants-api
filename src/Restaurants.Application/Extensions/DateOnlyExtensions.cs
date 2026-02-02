namespace Restaurants.Application.Extensions;

public static class DateOnlyExtensions
{
    public static bool IsWithinAgeRange(this DateOnly dateOfBirth, int minimumAge, int maximumAge)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (dateOfBirth > today)
        {
            return false;
        }
        
        int age = today.Year - dateOfBirth.Year;

        if (dateOfBirth > today.AddYears(-age))
        {
            age--;
        }

        return age >= minimumAge && age <= maximumAge;
    }
}