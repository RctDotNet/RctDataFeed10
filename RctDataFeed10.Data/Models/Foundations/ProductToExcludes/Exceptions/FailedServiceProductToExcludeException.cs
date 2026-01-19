// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ProductToExcludes.Exceptions;

public class FailedServiceProductToExcludeException : Xeption
{
    public FailedServiceProductToExcludeException(string message, Exception innerException)
        : base(message, innerException)
    { }
}