// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.WarpSubClasses.Exceptions;

public class WarpSubClassServiceException : Xeption
{
    public WarpSubClassServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}