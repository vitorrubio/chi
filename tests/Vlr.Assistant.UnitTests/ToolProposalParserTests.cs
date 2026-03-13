using Vlr.Assistant.Application.Tools;

namespace Vlr.Assistant.UnitTests;

public sealed class ToolProposalParserTests
{
    [Fact]
    public void Parse_ShouldAcceptWhitelistedTool()
    {
        var sut = new ToolProposalParser();
        var json = """
                   {
                     "type":"tool_proposal",
                     "tool":"file_write",
                     "arguments":{"path":"/mnt/projects/edge/a.txt","content":"x"}
                   }
                   """;

        var result = sut.Parse(json);

        Assert.True(result.IsValid);
        Assert.NotNull(result.Proposal);
        Assert.Equal("file_write", result.Proposal!.Tool);
    }

    [Fact]
    public void Parse_ShouldRejectNonWhitelistedTool()
    {
        var sut = new ToolProposalParser();
        var json = """{"type":"tool_proposal","tool":"shell_exec","arguments":{"cmd":"rm -rf /"}}""";

        var result = sut.Parse(json);

        Assert.False(result.IsValid);
        Assert.Contains("not allowed", result.Error, StringComparison.OrdinalIgnoreCase);
    }
}
