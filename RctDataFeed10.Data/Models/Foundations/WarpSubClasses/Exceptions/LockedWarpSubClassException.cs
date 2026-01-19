// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.WarpSubClasses.Exceptions;

public class LockedWarpSubClassException : Xeption
{
    public LockedWarpSubClassException(string message, Exception innerException)
        : base(message, innerException)
    { }
}