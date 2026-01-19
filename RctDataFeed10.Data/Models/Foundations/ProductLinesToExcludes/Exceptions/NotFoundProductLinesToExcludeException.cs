// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ProductLinesToExcludes.Exceptions;

public class NotFoundProductLinesToExcludeException : Xeption
{
    public NotFoundProductLinesToExcludeException(string message)
        : base(message)
    { }
}