using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ParametersManagement.LibFileParameters.Models;
using SystemTools.ApiContracts.Errors;
using SystemTools.Application.Abstractions.Messaging;
using SystemTools.SharedKernel;
using SystemTools.SystemToolsShared;
using ToolsManagement.Installer.Models;
using ToolsManagement.Installer.ProjectManagers;
using WebAgentShared.LibProjectsApi.CommandRequests;
using WebAgentShared.LibWebAgentData;

// ReSharper disable ConvertToPrimaryConstructor

namespace WebAgentShared.LibProjectsApi.Handlers;

//Update Html: გაცვლის ფაილსაცავიდან html არქივის ჩამოტვირთვა და HtmlDeployFolder-ში სრული სარკით გაშლა
// ReSharper disable once ClassNeverInstantiated.Global
public sealed class UpdateHtmlCommandHandler : ICommandHandler<UpdateHtmlRequestCommand>
{
    private readonly IApplication _application;
    private readonly IConfiguration _config;
    private readonly ILogger<UpdateHtmlCommandHandler> _logger;
    private readonly IMessagesDataManager _messagesDataManager;

    public UpdateHtmlCommandHandler(IConfiguration config, ILogger<UpdateHtmlCommandHandler> logger,
        IMessagesDataManager messagesDataManager, IApplication application)
    {
        _config = config;
        _logger = logger;
        _messagesDataManager = messagesDataManager;
        _application = application;
    }

    public async Task<Result> Handle(UpdateHtmlRequestCommand request, CancellationToken cancellationToken)
    {
        var installerSettings = InstallerSettings.Create(_config);

        string? archiveDateMask = request.ArchiveDateMask ?? installerSettings.ProgramArchiveDateMask;
        string? archiveExtension = request.ArchiveExtension ?? installerSettings.ProgramArchiveExtension;

        if (request.ProjectName is null || request.EnvironmentName is null || request.HtmlDeployFolder is null ||
            archiveDateMask is null || archiveExtension is null)
        {
            return ApiErrors.SomeRequestParametersAreNotValid;
        }

        if (string.IsNullOrWhiteSpace(installerSettings.ProgramExchangeFileStorageName))
        {
            return ProjectsErrors.ProgramExchangeFileStorageNameDoesNotSpecified;
        }

        var appSettings = AppSettings.Create(_config);
        if (appSettings is null)
        {
            return ProjectsErrors.AppSettingsIsNotCreated;
        }

        var fileStorages = new FileStorages(appSettings.FileStorages);

        FileStorageData? fileStorageForDownload =
            fileStorages.GetFileStorageDataByKey(installerSettings.ProgramExchangeFileStorageName);
        if (fileStorageForDownload is null)
        {
            return ProjectsErrors.FileStorageDoesNotExists(installerSettings.ProgramExchangeFileStorageName);
        }

        IIProjectsManagerWithFileStorage? agentClient =
            await ProjectManagersFactory.CreateAgentClientWithFileStorage(_application.AppName, _logger,
                installerSettings, fileStorageForDownload, false, _messagesDataManager, request.UserName,
                cancellationToken);

        if (agentClient is null)
        {
            return ProjectsErrors.AgentClientDoesNotCreated;
        }

        Result updateHtmlResult = await agentClient.UpdateHtml(request.ProjectName, request.EnvironmentName,
            request.HtmlDeployFolder, archiveDateMask, archiveExtension, cancellationToken);

        if (updateHtmlResult.IsSuccess)
        {
            return updateHtmlResult;
        }

        Error err = ProjectsErrors.HtmlCannotBeUpdated(request.ProjectName);
        _logger.LogError("Html update error: {Description}", err.Description);
        return new ValidationError([.. updateHtmlResult.Error.ToErrorArray(), err]);
    }
}
