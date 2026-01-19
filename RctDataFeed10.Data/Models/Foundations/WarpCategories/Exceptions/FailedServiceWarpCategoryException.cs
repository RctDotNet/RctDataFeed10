// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.WarpCategories.Exceptions;

public class FailedServiceWarpCategoryException : Xeption
{
    public FailedServiceWarpCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}