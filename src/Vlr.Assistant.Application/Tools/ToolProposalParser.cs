using System.Text.Json;

namespace Vlr.Assistant.Application.Tools;

public sealed class ToolProposalParser
{
    private static readonly HashSet<string> AllowedTools =
    [
        "file_read",
        "file_write",
        "file_rename",
        "file_copy",
        "file_delete",
        "file_apply_patch",
        "git_status",
        "git_branch",
        "git_diff",
        "git_pull",
        "gcp",
        "dotnet_build",
        "dotnet_test",
        "task_run",
        "spawn"
    ];

    public ToolProposalParseResult Parse(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (!root.TryGetProperty("type", out var typeProp) || typeProp.GetString() != "tool_proposal")
            {
                return Invalid("Expected type='tool_proposal'.");
            }

            if (!root.TryGetProperty("tool", out var toolProp))
            {
                return Invalid("Missing tool.");
            }

            var tool = toolProp.GetString() ?? string.Empty;
            if (!AllowedTools.Contains(tool))
            {
                return Invalid($"Tool '{tool}' is not allowed.");
            }

            var arguments = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (root.TryGetProperty("arguments", out var argsProp) && argsProp.ValueKind == JsonValueKind.Object)
            {
                foreach (var item in argsProp.EnumerateObject())
                {
                    arguments[item.Name] = item.Value.ValueKind == JsonValueKind.String
                        ? item.Value.GetString() ?? string.Empty
                        : item.Value.ToString();
                }
            }

            return new ToolProposalParseResult
            {
                IsValid = true,
                Proposal = new ToolProposal
                {
                    Type = "tool_proposal",
                    Tool = tool,
                    Arguments = arguments
                }
            };
        }
        catch (JsonException ex)
        {
            return Invalid($"Invalid JSON: {ex.Message}");
        }
    }

    private static ToolProposalParseResult Invalid(string error)
    {
        return new ToolProposalParseResult
        {
            IsValid = false,
            Error = error
        };
    }
}
