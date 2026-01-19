// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

namespace RctDataFeed10.Shared.Services;

public interface IFileDownloadService
{
    Task<string> DownloadFileAsync(MemoryStream stream, string fileName);
}
