// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Pillars.Exceptions;

public class FailedStoragePillarException : Xeption
{
    public FailedStoragePillarException(string message, Exception innerException)
        : base(message, innerException)
    { }
}