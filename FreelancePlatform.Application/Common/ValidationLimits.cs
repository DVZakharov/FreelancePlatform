namespace FreelancePlatform.Application.Common;

public static class ValidationLimits
{
    public const decimal MaxMoney = 1_000_000_000m;
    public const int MaxDays = 3650;

    public const int MaxPageSize = 100;
    public const int MaxPageNumber = 100_000;
}
