// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedUsers.Exceptions;

public class AlreadyExistsDataFeedUserException : Xeption
{
    public AlreadyExistsDataFeedUserException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}