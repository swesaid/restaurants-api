namespace Restaurants.Application;

public static class ApplicationConstants
{
    #region Logging
    public const int SlowRequestThresholdMs = 500;
    #endregion
    
    #region Pagination
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 5;
    public const int MaximumPage = 5000;
    #endregion
}