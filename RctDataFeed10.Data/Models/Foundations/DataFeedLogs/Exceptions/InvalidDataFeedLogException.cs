// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedLogs.Exceptions;

public class InvalidDataFeedLogException : Xeption
{
    public InvalidDataFeedLogException(string message)
        : base(message)
    { }
}