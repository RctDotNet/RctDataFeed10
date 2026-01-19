// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedAdmins.Exceptions;

public class InvalidDataFeedAdminException : Xeption
{
    public InvalidDataFeedAdminException(string message)
        : base(message)
    { }
}