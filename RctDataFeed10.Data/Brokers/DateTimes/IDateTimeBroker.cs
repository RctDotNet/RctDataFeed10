// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

namespace RctDataFeed10.Data.Brokers.DateTimes;

public interface IDateTimeBroker
{
    ValueTask<DateTimeOffset> GetCurrentDateTimeOffsetAsync();
    ValueTask<DateOnly> GetCurrentDateOnlyAsync();
    ValueTask<DateTime> GetCurrentDateTimeAsync();
}
