using WebAgentContracts.WebAgentProjectsApiContracts.V1.Requests;
using WebAgentShared.LibProjectsApi.CommandRequests;

namespace WebAgentShared.LibProjectsApi.Mappers;

public static class UpdateHtmlCommandRequestMapper
{
    public static UpdateHtmlRequestCommand AdaptTo(this UpdateHtmlRequest updateHtmlRequest, string? userName)
    {
        return new UpdateHtmlRequestCommand
        {
            ProjectName = updateHtmlRequest.ProjectName,
            EnvironmentName = updateHtmlRequest.EnvironmentName,
            HtmlDeployFolder = updateHtmlRequest.HtmlDeployFolder,
            ArchiveDateMask = updateHtmlRequest.ArchiveDateMask,
            ArchiveExtension = updateHtmlRequest.ArchiveExtension,
            UserName = userName
        };
    }
}
