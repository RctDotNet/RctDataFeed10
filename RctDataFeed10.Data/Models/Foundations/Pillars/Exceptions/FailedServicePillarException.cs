// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Pillars.Exceptions;

public class FailedServicePillarException : Xeption
{
    public FailedServicePillarException(string message, Exception innerException)
        : base(message, innerException)
    { }
}