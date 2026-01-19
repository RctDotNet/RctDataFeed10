// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

namespace RctDataFeed10.Shared.Services;

public interface IScreenResolutionService
{
    Task<(int width, int height)> GetScreenResolutionAsync();
}