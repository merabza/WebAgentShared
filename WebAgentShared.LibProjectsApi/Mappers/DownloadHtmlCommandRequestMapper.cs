using WebAgentContracts.WebAgentProjectsApiContracts.V1.Requests;
using WebAgentShared.LibProjectsApi.CommandRequests;

namespace WebAgentShared.LibProjectsApi.Mappers;

public static class DownloadHtmlCommandRequestMapper
{
    public static DownloadHtmlRequestCommand AdaptTo(this DownloadHtmlRequest downloadHtmlRequest, string? userName)
    {
        return new DownloadHtmlRequestCommand
        {
            ProjectName = downloadHtmlRequest.ProjectName,
            EnvironmentName = downloadHtmlRequest.EnvironmentName,
            HtmlDeployFolder = downloadHtmlRequest.HtmlDeployFolder,
            ArchiveDateMask = downloadHtmlRequest.ArchiveDateMask,
            ArchiveExtension = downloadHtmlRequest.ArchiveExtension,
            UploadTempExtension = downloadHtmlRequest.UploadTempExtension,
            UserName = userName
        };
    }
}
