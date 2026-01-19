// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedAdmins.Exceptions;

public class FailedServiceDataFeedAdminException : Xeption
{
    public FailedServiceDataFeedAdminException(string message, Exception innerException)
        : base(message, innerException)
    { }
}