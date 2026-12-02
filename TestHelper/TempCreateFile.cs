// Copyright (c) 2022 deBabbbe
// Licensed under the MIT License. See LICENSE in the project root.

using ClassExtensions;

namespace TestHelper;

public class TempCreateFile : IDisposable
{
    private readonly string _path;

    public TempCreateFile(string path, string content)
    {
        _path = path.ExpandEnv();
        File.WriteAllText(_path, content);
    }

    public void Dispose() => File.Delete(_path);
}
