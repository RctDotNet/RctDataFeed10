// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedUsers.Exceptions;

public class FailedOperationDataFeedUserException : Xeption
{
    public FailedOperationDataFeedUserException(string message, Exception innerException)
        : base(message, innerException)
    { }
}