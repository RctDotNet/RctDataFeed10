// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ProductLinesToExcludes.Exceptions;

public class LockedProductLinesToExcludeException : Xeption
{
    public LockedProductLinesToExcludeException(string message, Exception innerException)
        : base(message, innerException)
    { }
}