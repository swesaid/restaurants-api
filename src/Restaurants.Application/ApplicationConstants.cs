namespace Restaurants.Application;

public static class ApplicationConstants
{
    #region Logging
    public const int SlowRequestThresholdMs = 500;
    #endregion
    
    #region User
    public const int UserMaxAge = 125;
    public const int UserMinAge = 18;
    #endregion
}