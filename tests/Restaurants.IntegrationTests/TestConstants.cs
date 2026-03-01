namespace Restaurants.IntegrationTests;

internal static class TestConstants
{
    internal const int ValidId = 1;
    internal static readonly CancellationToken EmptyToken = CancellationToken.None;
    internal const string JsonProblemContentType = "application/problem+json";
    
    #region User
    internal const string ValidCountry = "Australia";
    internal static readonly DateOnly ValidDateOfBirth = new(1990, 1, 1);
    internal static readonly DateOnly InvalidDateOfBirth = new(2020, 1, 1);    
    #endregion
}