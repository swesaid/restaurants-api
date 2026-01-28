namespace Restaurants.Domain.Constants;

public static class DomainConstants
{
    #region Restaurant
    public const int RestaurantNameMinLength = 3;
    public const int RestaurantNameMaxLength = 100;
    #endregion
    
    #region Address
    public const string PostalCodeRegex = @"^\d{2}-\d{3}$";
    #endregion
    
    #region Dish
    public const int DishNameMinLength = 3;
    public const int DishNameMaxLength = 100;
    #endregion
}