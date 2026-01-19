// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedLogs.Exceptions;

public class NotFoundDataFeedLogException : Xeption
{
    public NotFoundDataFeedLogException(string message)
        : base(message)
    { }
}