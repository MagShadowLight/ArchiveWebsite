namespace ArchiveWebsite_Server.Services;

internal static class StoragePathGuard
{
    public static bool TryResolveUnderRoot(string rootPath, string path, out string fullPath)
    {
        fullPath = string.Empty;
        if (string.IsNullOrWhiteSpace(rootPath) || string.IsNullOrWhiteSpace(path))
            return false;

        try
        {
            var fullRoot = Path.GetFullPath(rootPath);
            var candidate = Path.IsPathRooted(path) ? path : Path.Combine(fullRoot, path);
            var resolvedPath = Path.GetFullPath(candidate);
            if (!IsWithinRoot(fullRoot, resolvedPath))
                return false;

            fullPath = resolvedPath;
            return true;
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or NotSupportedException)
        {
            return false;
        }
    }

    public static bool IsWithinRoot(string rootPath, string path)
    {
        try
        {
            var relativePath = Path.GetRelativePath(Path.GetFullPath(rootPath), Path.GetFullPath(path));
            return !Path.IsPathRooted(relativePath)
                   && relativePath != ".."
                   && !relativePath.StartsWith($"..{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                   && !relativePath.StartsWith($"..{Path.AltDirectorySeparatorChar}", StringComparison.Ordinal);
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or NotSupportedException)
        {
            return false;
        }
    }

    public static bool IsStrictlyWithinRoot(string rootPath, string path)
    {
        if (!IsWithinRoot(rootPath, path))
            return false;

        try
        {
            return Path.GetRelativePath(Path.GetFullPath(rootPath), Path.GetFullPath(path)) != ".";
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or NotSupportedException)
        {
            return false;
        }
    }

    public static bool HasReparsePointInPath(string rootPath, string path)
    {
        if (!TryResolveUnderRoot(rootPath, path, out var fullPath))
            return true;

        var fullRoot = Path.GetFullPath(rootPath);
        var relativePath = Path.GetRelativePath(fullRoot, fullPath);
        if (relativePath == ".")
            return false;

        var currentPath = fullRoot;
        foreach (var segment in relativePath.Split(
                     new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar },
                     StringSplitOptions.RemoveEmptyEntries))
        {
            currentPath = Path.Combine(currentPath, segment);
            try
            {
                if ((File.GetAttributes(currentPath) & FileAttributes.ReparsePoint) != 0)
                    return true;
            }
            catch (FileNotFoundException)
            {
            }
            catch (DirectoryNotFoundException)
            {
                return false;
            }
            catch (IOException)
            {
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                return true;
            }
        }

        return false;
    }
}