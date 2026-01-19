// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.CompanyCategories.Exceptions;

public class FailedStorageCompanyCategoryException : Xeption
{
    public FailedStorageCompanyCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}