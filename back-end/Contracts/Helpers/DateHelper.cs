namespace BadmintonCourt.Contracts.Helpers;

public static class DateHelper
{
    public static (DateOnly, TimeOnly) NormalizeDateTimefilter(DateOnly? date, TimeOnly? time)
    {
        var currentDateTime = DateTime.Now;
        return (date ?? DateOnly.FromDateTime(currentDateTime), time ?? ConvertTime(currentDateTime));
    }

    private static TimeOnly ConvertTime(DateTime dateTime)
    {
        if (dateTime.Minute > 0)
        {
            return new TimeOnly(dateTime.Hour, 0).AddHours(1);
        }

        return TimeOnly.FromDateTime(dateTime);
    }
}
