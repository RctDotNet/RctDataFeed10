// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedAdmins.Exceptions;

public class FailedOperationDataFeedAdminException : Xeption
{
    public FailedOperationDataFeedAdminException(string message, Exception innerException)
        : base(message, innerException)
    { }
}