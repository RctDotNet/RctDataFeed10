// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedUsers.Exceptions;

public class DataFeedUserValidationException : Xeption
{
    public DataFeedUserValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}