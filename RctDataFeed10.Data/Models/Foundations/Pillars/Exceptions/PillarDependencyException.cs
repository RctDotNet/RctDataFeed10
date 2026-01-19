// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Pillars.Exceptions;

public class PillarDependencyException : Xeption
{
    public PillarDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}