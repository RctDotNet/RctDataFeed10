// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedAdmins.Exceptions;

public class LockedDataFeedAdminException : Xeption
{
    public LockedDataFeedAdminException(string message, Exception innerException)
        : base(message, innerException)
    { }
}