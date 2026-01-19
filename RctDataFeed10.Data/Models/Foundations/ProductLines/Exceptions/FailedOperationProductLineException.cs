// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ProductLines.Exceptions;

public class FailedOperationProductLineException : Xeption
{
    public FailedOperationProductLineException(string message, Exception innerException)
        : base(message, innerException)
    { }
}