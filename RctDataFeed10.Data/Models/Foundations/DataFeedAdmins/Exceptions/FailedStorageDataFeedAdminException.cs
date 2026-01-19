// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedAdmins.Exceptions;

public class FailedStorageDataFeedAdminException : Xeption
{
    public FailedStorageDataFeedAdminException(string message, Exception innerException)
        : base(message, innerException)
    { }
}