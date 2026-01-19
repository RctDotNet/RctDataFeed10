// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.WarpSubClasses.Exceptions;

public class WarpSubClassDependencyValidationException : Xeption
{
    public WarpSubClassDependencyValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}