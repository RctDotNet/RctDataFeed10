// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedAdmins.Exceptions;

public class AlreadyExistsDataFeedAdminException : Xeption
{
    public AlreadyExistsDataFeedAdminException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}