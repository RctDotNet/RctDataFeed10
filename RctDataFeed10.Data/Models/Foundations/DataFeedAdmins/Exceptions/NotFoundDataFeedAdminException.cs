// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedAdmins.Exceptions;

public class NotFoundDataFeedAdminException : Xeption
{
    public NotFoundDataFeedAdminException(string message)
        : base(message)
    { }
}