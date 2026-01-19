// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.People.Exceptions;

public class FailedOperationPersonException : Xeption
{
    public FailedOperationPersonException(string message, Exception innerException)
        : base(message, innerException)
    { }
}