// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ProductToExcludes.Exceptions;

public class NullProductToExcludeException : Xeption
{
    public NullProductToExcludeException(string message)
        : base(message)
    { }
}