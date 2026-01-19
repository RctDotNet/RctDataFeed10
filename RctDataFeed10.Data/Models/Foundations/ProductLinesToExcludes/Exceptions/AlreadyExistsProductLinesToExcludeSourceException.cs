// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ProductLinesToExcludes.Exceptions;

public class AlreadyExistsProductLinesToExcludeException : Xeption
{
    public AlreadyExistsProductLinesToExcludeException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}