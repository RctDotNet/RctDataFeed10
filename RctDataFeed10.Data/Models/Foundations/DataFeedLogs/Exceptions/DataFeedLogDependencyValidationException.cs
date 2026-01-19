// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedLogs.Exceptions;

public class DataFeedLogDependencyValidationException : Xeption
{
    public DataFeedLogDependencyValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}