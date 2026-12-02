
namespace TestHelper;

public class TempCreateFileInFolder : IDisposable
{
    private readonly List<IDisposable> _toDispose = new List<IDisposable>();

    public TempCreateFileInFolder(string path, string content)
    {
        ArgumentNullException.ThrowIfNull(path);
        var directoryPath = Path.GetDirectoryName(path);
        if (string.IsNullOrEmpty(directoryPath))
        {
            throw new ArgumentException("Path must include a directory.", nameof(path));
        }

        _toDispose.Add(new TempCreateDirectory(directoryPath));
        _toDispose.Add(new TempCreateFile(path, content));
    }

    public void Dispose()
    {
        _toDispose.Reverse();
        _toDispose.ForEach(d => d.Dispose());
    }
}
