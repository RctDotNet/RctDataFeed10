// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.WarpSubCategories.Exceptions;

public class FailedStorageWarpSubCategoryException : Xeption
{
    public FailedStorageWarpSubCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}