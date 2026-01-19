// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.People.Exceptions;

public class FailedServicePersonException : Xeption
{
    public FailedServicePersonException(string message, Exception innerException)
        : base(message, innerException)
    { }
}