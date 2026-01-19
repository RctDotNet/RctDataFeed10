// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.People.Exceptions;

public class PersonValidationException : Xeption
{
    public PersonValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}