// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Categories.Exceptions;

public class FailedStorageCategoryException : Xeption
{
    public FailedStorageCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}