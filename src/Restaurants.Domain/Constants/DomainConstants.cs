namespace Restaurants.Domain.Constants;

public static class DomainConstants
{
    #region Restaurant
    public const int RestaurantNameMinLength = 3;
    public const int RestaurantNameMaxLength = 100;
    #endregion
    
    #region Address
    public const string PostalCodeRegex = @"^[A-Za-z0-9][A-Za-z0-9 \-]{1,10}[A-Za-z0-9]$";
    #endregion
    
    #region Dish
    public const int DishNameMinLength = 3;
    public const int DishNameMaxLength = 100;
    #endregion
    
    #region User
    public const string AdminRole = "Admin";
    public const string OwnerRole = "Owner";
    public const string UserRole = "User";
    #endregion
}