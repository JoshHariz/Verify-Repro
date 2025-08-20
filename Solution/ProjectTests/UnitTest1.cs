namespace ProjectTests
{
    public class UnitTest1
    {
        [Fact]
        public async Task CheckConfigurationFromProjectTests()
        {
            var solutionDirectory = AttributeReader.GetSolutionDirectory();
            await VerifyChecks.Run();
        }
    }
}