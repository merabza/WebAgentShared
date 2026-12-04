using SystemTools.Application.Abstractions.Messaging;
using WebAgentContracts.WebAgentProjectsApiContracts.V1.Responses;

namespace WebAgentShared.LibProjectsApi.CommandRequests;

public sealed class DownloadHtmlRequestCommand : ICommand<HtmlArchiveFileParameters>
{
    public string? ProjectName { get; set; }
    public string? EnvironmentName { get; set; }
    public string? HtmlDeployFolder { get; set; }
    public string? ArchiveDateMask { get; set; }
    public string? ArchiveExtension { get; set; }
    public string? UploadTempExtension { get; set; }
    public string? UserName { get; set; }
}
