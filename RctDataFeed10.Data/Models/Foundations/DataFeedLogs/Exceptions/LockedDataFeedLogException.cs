// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedLogs.Exceptions;

public class LockedDataFeedLogException : Xeption
{
    public LockedDataFeedLogException(string message, Exception innerException)
        : base(message, innerException)
    { }
}