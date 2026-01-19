// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

namespace RctDataFeed10.Shared.Services;

public interface IFileService
{
    Task<bool> SaveFileAsync(string filePath, byte[] fileData);
    //bool FileExists(string filePath);
    //bool SaveFile(string filePath, Stream fileStream);
    //bool ReadFile(string filePath, out byte[] fileData);
}
