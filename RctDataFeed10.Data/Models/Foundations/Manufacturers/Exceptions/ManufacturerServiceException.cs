// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Manufacturers.Exceptions;

public class ManufacturerServiceException : Xeption
{
    public ManufacturerServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}