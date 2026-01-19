// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ProductLines.Exceptions;

public class NullProductLineException : Xeption
{
    public NullProductLineException(string message)
        : base(message)
    { }
}