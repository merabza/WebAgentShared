using SystemTools.Application.Abstractions.Messaging;

namespace WebAgentShared.LibProjectsApi.CommandRequests;

public sealed class UpdateHtmlRequestCommand : ICommand
{
    public string? ProjectName { get; set; }
    public string? EnvironmentName { get; set; }
    public string? HtmlDeployFolder { get; set; }
    public string? ArchiveDateMask { get; set; }
    public string? ArchiveExtension { get; set; }
    public string? UserName { get; set; }
}
