// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.WarpSubClasses.Exceptions;

public class NullWarpSubClassException : Xeption
{
    public NullWarpSubClassException(string message)
        : base(message)
    { }
}