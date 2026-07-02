namespace Atlas.Models;

public sealed class ImageReference
{
    public ImageReference(string fullPath, string rootFolder)
    {
        FullPath = fullPath;
        RootFolder = rootFolder;
        DisplayName = System.IO.Path.GetFileNameWithoutExtension(fullPath);
        FolderName = System.IO.Path.GetFileName(System.IO.Path.GetDirectoryName(fullPath) ?? string.Empty);
        RelativePath = System.IO.Path.GetRelativePath(rootFolder, fullPath).Replace('\\', '/');
    }

    public string FullPath { get; }

    public string RootFolder { get; }

    public string DisplayName { get; }

    public string FolderName { get; }

    public string RelativePath { get; }
}
