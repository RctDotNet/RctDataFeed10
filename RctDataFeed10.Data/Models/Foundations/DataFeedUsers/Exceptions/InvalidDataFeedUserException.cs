// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedUsers.Exceptions;

public class InvalidDataFeedUserException : Xeption
{
    public InvalidDataFeedUserException(string message)
        : base(message)
    { }
}