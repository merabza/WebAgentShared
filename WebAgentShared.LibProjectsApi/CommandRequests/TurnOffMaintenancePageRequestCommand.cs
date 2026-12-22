using SystemTools.Application.Abstractions.Messaging;

namespace WebAgentShared.LibProjectsApi.CommandRequests;

public sealed class TurnOffMaintenancePageRequestCommand : ICommand
{
    public string? SiteDomain { get; set; }
    public string? UserName { get; set; }
}
