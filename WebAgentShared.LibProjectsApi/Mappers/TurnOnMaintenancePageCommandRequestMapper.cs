using WebAgentContracts.WebAgentProjectsApiContracts.V1.Requests;
using WebAgentShared.LibProjectsApi.CommandRequests;

namespace WebAgentShared.LibProjectsApi.Mappers;

public static class TurnOnMaintenancePageCommandRequestMapper
{
    public static TurnOnMaintenancePageRequestCommand AdaptTo(
        this TurnOnMaintenancePageRequest turnOnMaintenancePageRequest, string? userName)
    {
        return new TurnOnMaintenancePageRequestCommand
        {
            SiteDomain = turnOnMaintenancePageRequest.SiteDomain,
            PageContent = turnOnMaintenancePageRequest.PageContent,
            UserName = userName
        };
    }
}
