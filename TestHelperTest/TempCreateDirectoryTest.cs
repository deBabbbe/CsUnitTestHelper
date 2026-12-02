// Copyright (c) 2022 deBabbbe
// Licensed under the MIT License. See LICENSE in the project root.

using ClassExtensions;
using NUnit.Framework.Legacy;
using TestHelper;

namespace TestHelperTest;

[TestFixture]
public class TempCreateDirectoryTests
{
    [Test]
    public void TempCreateDirectoryTests_CreatesAndDeletesFolder()
    {
        const string path = "%temp%/Dings";
        DirectoryAssert.DoesNotExist(path.ExpandEnv());
        using (new TempCreateDirectory(path))
        {
            DirectoryAssert.Exists(path.ExpandEnv());
        }
        DirectoryAssert.DoesNotExist(path.ExpandEnv());
    }

    [Test]
    public void TempCreateDirectoryTests_CreatesAndDeletesFolder_FolderIsNotEmpty()
    {
        const string path = "%temp%/Dings";
        DirectoryAssert.DoesNotExist(path.ExpandEnv());
        using (new TempCreateDirectory(path))
        {
            DirectoryAssert.Exists(path.ExpandEnv());
            Directory.CreateDirectory(Path.Combine(path.ExpandEnv(), "Test"));
        }
        DirectoryAssert.DoesNotExist(path.ExpandEnv());
    }
}
