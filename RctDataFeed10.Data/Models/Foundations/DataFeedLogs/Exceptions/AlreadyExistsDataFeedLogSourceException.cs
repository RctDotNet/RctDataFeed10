// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedLogs.Exceptions;

public class AlreadyExistsDataFeedLogException : Xeption
{
    public AlreadyExistsDataFeedLogException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}