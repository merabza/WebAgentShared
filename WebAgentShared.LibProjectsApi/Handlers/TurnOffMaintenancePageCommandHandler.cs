using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SystemTools.Application.Abstractions.Messaging;
using SystemTools.SharedKernel;
using SystemTools.SystemToolsShared;
using ToolsManagement.Installer.Models;
using ToolsManagement.Installer.ProjectManagers;
using WebAgentShared.LibProjectsApi.CommandRequests;

// ReSharper disable ConvertToPrimaryConstructor

namespace WebAgentShared.LibProjectsApi.Handlers;

//დროებითი გვერდიდან საიტზე დაბრუნება
// ReSharper disable once ClassNeverInstantiated.Global
public sealed class TurnOffMaintenancePageCommandHandler : ICommandHandler<TurnOffMaintenancePageRequestCommand>
{
    private readonly IConfiguration _config;
    private readonly ILogger<TurnOffMaintenancePageCommandHandler> _logger;
    private readonly IMessagesDataManager _messagesDataManager;

    public TurnOffMaintenancePageCommandHandler(IConfiguration config,
        ILogger<TurnOffMaintenancePageCommandHandler> logger, IMessagesDataManager messagesDataManager)
    {
        _config = config;
        _logger = logger;
        _messagesDataManager = messagesDataManager;
    }

    public async Task<Result> Handle(TurnOffMaintenancePageRequestCommand request, CancellationToken cancellationToken)
    {
        if (request.SiteDomain is null)
        {
            return ProjectsErrors.SameParametersAreEmpty;
        }

        var installerSettings = InstallerSettings.Create(_config);

        IProjectsManager? agentClient = await ProjectManagersFactory.CreateAgentClient(_logger, false,
            installerSettings.InstallFolder, _messagesDataManager, request.UserName, cancellationToken);

        if (agentClient is null)
        {
            return ProjectsErrors.AgentClientDoesNotCreated;
        }

        return await agentClient.TurnOffMaintenancePage(request.SiteDomain, cancellationToken);
    }
}
