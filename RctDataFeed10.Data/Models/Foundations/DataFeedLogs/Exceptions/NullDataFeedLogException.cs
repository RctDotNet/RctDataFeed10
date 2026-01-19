// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedLogs.Exceptions;

public class NullDataFeedLogException : Xeption
{
    public NullDataFeedLogException(string message)
        : base(message)
    { }
}