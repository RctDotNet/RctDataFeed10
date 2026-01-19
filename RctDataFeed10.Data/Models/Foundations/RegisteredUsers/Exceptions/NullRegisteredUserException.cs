// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.RegisteredUsers.Exceptions;

public class NullRegisteredUserException : Xeption
{
    public NullRegisteredUserException(string message)
        : base(message)
    { }
}