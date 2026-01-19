// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedLogs.Exceptions;

public class FailedOperationDataFeedLogException : Xeption
{
    public FailedOperationDataFeedLogException(string message, Exception innerException)
        : base(message, innerException)
    { }
}