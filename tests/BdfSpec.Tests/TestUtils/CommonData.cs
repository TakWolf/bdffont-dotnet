namespace BdfSpec.Tests.TestUtils;

internal static class CommonData
{
    public static TheoryData<string, string> TestFontFiles => new()
    {
        { "demo", "demo.bdf" },
        { "misaki", "misaki_gothic.bdf" },
        { "misaki", "misaki_gothic_2nd.bdf" },
        { "misaki", "misaki_mincho.bdf" },
        { "unifont", "unifont-18.0.02.bdf" }
    };
}
