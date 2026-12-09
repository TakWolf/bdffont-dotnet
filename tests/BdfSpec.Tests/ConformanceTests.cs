using BdfSpec.Tests.TestUtils;

namespace BdfSpec.Tests;

public class ConformanceTests
{
    [Theory]
    [MemberData(nameof(CommonData.TestFontFiles), MemberType = typeof(CommonData))]
    public void TestLoadSave(string fontDir, string fontFileName)
    {
        var loadPath = Path.Combine("assets", fontDir, fontFileName);
        var savePath = Path.Combine(PathUtil.CreateTempDir(), fontFileName);
        var font = BdfFont.Load(loadPath);
        font.Save(savePath);
        Assert.Equal(File.ReadAllText(loadPath).ReplaceLineEndings("\n").Replace("\nBITMAP \n", "\nBITMAP\n"), File.ReadAllText(savePath));
    }

    [Theory]
    [MemberData(nameof(CommonData.TestFontFiles), MemberType = typeof(CommonData))]
    public void TestParseDump(string fontDir, string fontFileName)
    {
        var data = File.ReadAllText(Path.Combine("assets", fontDir, fontFileName));
        var font = BdfFont.Parse(data);
        Assert.Equal(data.ReplaceLineEndings("\n").Replace("\nBITMAP \n", "\nBITMAP\n"), font.DumpToString());
    }
}
