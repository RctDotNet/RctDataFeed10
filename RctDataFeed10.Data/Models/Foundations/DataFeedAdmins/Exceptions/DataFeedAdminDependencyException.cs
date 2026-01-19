// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedAdmins.Exceptions;

public class DataFeedAdminDependencyException : Xeption
{
    public DataFeedAdminDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}