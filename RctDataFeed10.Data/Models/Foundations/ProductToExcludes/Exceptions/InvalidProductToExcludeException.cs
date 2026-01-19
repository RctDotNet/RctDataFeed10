// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ProductToExcludes.Exceptions;

public class InvalidProductToExcludeException : Xeption
{
    public InvalidProductToExcludeException(string message)
        : base(message)
    { }
}