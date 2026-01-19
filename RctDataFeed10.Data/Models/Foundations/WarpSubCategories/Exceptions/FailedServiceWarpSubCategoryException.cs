// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.WarpSubCategories.Exceptions;

public class FailedServiceWarpSubCategoryException : Xeption
{
    public FailedServiceWarpSubCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}