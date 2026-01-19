// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedAdmins.Exceptions;

public class DataFeedAdminDependencyValidationException : Xeption
{
    public DataFeedAdminDependencyValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}