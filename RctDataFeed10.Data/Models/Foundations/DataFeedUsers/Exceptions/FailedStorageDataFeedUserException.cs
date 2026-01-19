// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedUsers.Exceptions;

public class FailedStorageDataFeedUserException : Xeption
{
    public FailedStorageDataFeedUserException(string message, Exception innerException)
        : base(message, innerException)
    { }
}