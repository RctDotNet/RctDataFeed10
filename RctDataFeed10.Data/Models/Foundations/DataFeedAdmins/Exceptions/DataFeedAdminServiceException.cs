// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedAdmins.Exceptions;

public class DataFeedAdminServiceException : Xeption
{
    public DataFeedAdminServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}