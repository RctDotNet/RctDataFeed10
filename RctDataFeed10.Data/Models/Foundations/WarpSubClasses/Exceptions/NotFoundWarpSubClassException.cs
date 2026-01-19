// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.WarpSubClasses.Exceptions;

public class NotFoundWarpSubClassException : Xeption
{
    public NotFoundWarpSubClassException(string message)
        : base(message)
    { }
}