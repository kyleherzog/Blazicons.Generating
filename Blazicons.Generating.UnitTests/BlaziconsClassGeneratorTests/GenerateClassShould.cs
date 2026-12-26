namespace Blazicons.Generating.UnitTests.BlaziconsClassGeneratorTests;

[TestClass]
public class GenerateClassShould
{
    [TestMethod]
    public void ShareAttributeSetGivenIconsDifferingOnlyByRootId()
    {
        var folder = Directory.CreateTempSubdirectory("blazicons-");
        try
        {
            File.WriteAllText(Path.Combine(folder.FullName, "first.svg"), "<svg id='mdi-first' viewBox='0 0 24 24'><path d='M1 1' /></svg>");
            File.WriteAllText(Path.Combine(folder.FullName, "second.svg"), "<svg id='mdi-second' viewBox='0 0 24 24'><path d='M2 2' /></svg>");

            var output = BlaziconsClassGenerator.GenerateClass("TestIcon", folder.FullName);

            Assert.Contains("attributeSet0", output);
            Assert.DoesNotContain("attributeSet1", output);
            Assert.DoesNotContain("mdi-", output);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }
}