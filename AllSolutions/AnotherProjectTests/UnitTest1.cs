namespace AnotherProjectTests
{
    public class UnitTest1
    {
        [Fact]
        public async Task CheckConfigurationFromAnotherProject()
        {
            var solutionDirectory = AttributeReader.GetSolutionDirectory();
            await VerifyChecks.Run();
        }
    }
}