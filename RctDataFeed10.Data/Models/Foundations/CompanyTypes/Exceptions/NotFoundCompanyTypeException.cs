// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.CompanyTypes.Exceptions;

public class NotFoundCompanyTypeException : Xeption
{
    public NotFoundCompanyTypeException(string message)
        : base(message)
    { }
}