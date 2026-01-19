// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.CompanyTypes.Exceptions;

public class LockedCompanyTypeException : Xeption
{
    public LockedCompanyTypeException(string message, Exception innerException)
        : base(message, innerException)
    { }
}