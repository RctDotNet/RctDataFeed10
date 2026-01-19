// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ProductToExcludes.Exceptions;

public class NotFoundProductToExcludeException : Xeption
{
    public NotFoundProductToExcludeException(string message)
        : base(message)
    { }
}