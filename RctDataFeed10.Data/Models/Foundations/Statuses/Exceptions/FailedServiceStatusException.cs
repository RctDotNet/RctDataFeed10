// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Statuses.Exceptions;

public class FailedServiceStatusException : Xeption
{
    public FailedServiceStatusException(string message, Exception innerException)
        : base(message, innerException)
    { }
}