// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.CompanyCategories.Exceptions;

public class AlreadyExistsCompanyCategoryException : Xeption
{
    public AlreadyExistsCompanyCategoryException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}