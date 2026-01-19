// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Manufacturers.Exceptions;

public class ManufacturerDependencyException : Xeption
{
    public ManufacturerDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}