// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.People.Exceptions;

public class PersonServiceException : Xeption
{
    public PersonServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}