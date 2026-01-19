// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.CompanyCategories.Exceptions;

public class LockedCompanyCategoryException : Xeption
{
    public LockedCompanyCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}