// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.People.Exceptions;

public class PersonDependencyException : Xeption
{
    public PersonDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}