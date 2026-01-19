// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedUsers.Exceptions;

public class DataFeedUserServiceException : Xeption
{
    public DataFeedUserServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}