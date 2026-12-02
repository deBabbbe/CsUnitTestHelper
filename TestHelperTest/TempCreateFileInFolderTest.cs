
using ClassExtensions;
using NUnit.Framework.Legacy;
using TestHelper;

namespace TestHelperTest;

[TestFixture]
public class TempCreateFileInFolderTests
{
    [Test]
    public void TempCreateFileInFolderTests_CreatesAndDeletesFileInFolder()
    {
        const string folder = "%temp%/Test/Dings";
        const string path = $"{folder}/Temp.txt";
        FileAssert.DoesNotExist(path.ExpandEnv());
        var expectedText = Guid.NewGuid().ToString();
        using (new TempSetEnvVar("temp", "."))
        using (new TempCreateFileInFolder(path, expectedText))
        {
            FileAssert.Exists(path.ExpandEnv(), expectedText);
            Assert.That(File.ReadAllText(path.ExpandEnv()), Is.EqualTo(expectedText));
        }
        FileAssert.DoesNotExist(path.ExpandEnv());
        DirectoryAssert.DoesNotExist(folder.ExpandEnv());
    }

    [Test]
    public void TempCreateFileInFolderTests_PassedPathIsNull()
    {
        Assert.Throws<ArgumentNullException>(() => new TempCreateFileInFolder(null!, "irrelevant"));
    }

    [Test]
    public void TempCreateFileInFolderTests_PassedPathCannotBeExtracted()
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new TempCreateFileInFolder(Guid.NewGuid().ToString(), "irrelevant"));
        Assert.That(exception!.Message, Does.Contain("must include a directory"));
    }
}
