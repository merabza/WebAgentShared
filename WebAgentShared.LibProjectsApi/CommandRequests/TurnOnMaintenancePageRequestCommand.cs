using SystemTools.Application.Abstractions.Messaging;

namespace WebAgentShared.LibProjectsApi.CommandRequests;

public sealed class TurnOnMaintenancePageRequestCommand : ICommand
{
    public string? SiteDomain { get; set; }
    public string? PageContent { get; set; }
    public string? UserName { get; set; }
}
