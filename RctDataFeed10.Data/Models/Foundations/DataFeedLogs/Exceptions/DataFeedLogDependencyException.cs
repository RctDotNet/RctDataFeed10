// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedLogs.Exceptions;

public class DataFeedLogDependencyException : Xeption
{
    public DataFeedLogDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}