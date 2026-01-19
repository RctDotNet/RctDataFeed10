// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Statuses.Exceptions;

public class FailedStorageStatusException : Xeption
{
    public FailedStorageStatusException(string message, Exception innerException)
        : base(message, innerException)
    { }
}