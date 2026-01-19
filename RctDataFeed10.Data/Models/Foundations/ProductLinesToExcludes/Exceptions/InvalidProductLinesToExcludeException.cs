// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ProductLinesToExcludes.Exceptions;

public class InvalidProductLinesToExcludeException : Xeption
{
    public InvalidProductLinesToExcludeException(string message)
        : base(message)
    { }
}