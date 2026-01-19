// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Statuses.Exceptions;

public class AlreadyExistsStatusException : Xeption
{
    public AlreadyExistsStatusException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}