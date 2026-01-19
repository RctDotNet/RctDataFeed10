// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.RegisteredUsers.Exceptions;

public class FailedStorageRegisteredUserException : Xeption
{
    public FailedStorageRegisteredUserException(string message, Exception innerException)
        : base(message, innerException)
    { }
}