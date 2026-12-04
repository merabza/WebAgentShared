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
using WebAgentContracts.WebAgentProjectsApiContracts.V1.Responses;
using WebAgentShared.LibProjectsApi.CommandRequests;
using WebAgentShared.LibWebAgentData;

// ReSharper disable ConvertToPrimaryConstructor

namespace WebAgentShared.LibProjectsApi.Handlers;

//Download Html: HtmlDeployFolder-ის შიგთავსის დაარქივება და გაცვლის ფაილსაცავში ატვირთვა; ბრუნდება არქივის სახელი
// ReSharper disable once ClassNeverInstantiated.Global
public sealed class DownloadHtmlCommandHandler : ICommandHandler<DownloadHtmlRequestCommand, HtmlArchiveFileParameters>
{
    private readonly IApplication _application;
    private readonly IConfiguration _config;
    private readonly ILogger<DownloadHtmlCommandHandler> _logger;
    private readonly IMessagesDataManager _messagesDataManager;

    public DownloadHtmlCommandHandler(IConfiguration config, ILogger<DownloadHtmlCommandHandler> logger,
        IMessagesDataManager messagesDataManager, IApplication application)
    {
        _config = config;
        _logger = logger;
        _messagesDataManager = messagesDataManager;
        _application = application;
    }

    public async Task<Result<HtmlArchiveFileParameters>> Handle(DownloadHtmlRequestCommand request,
        CancellationToken cancellationToken)
    {
        var installerSettings = InstallerSettings.Create(_config);

        string? archiveDateMask = request.ArchiveDateMask ?? installerSettings.ProgramArchiveDateMask;
        string? archiveExtension = request.ArchiveExtension ?? installerSettings.ProgramArchiveExtension;

        if (request.ProjectName is null || request.EnvironmentName is null || request.HtmlDeployFolder is null ||
            request.UploadTempExtension is null || archiveDateMask is null || archiveExtension is null)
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

        FileStorageData? exchangeFileStorage =
            fileStorages.GetFileStorageDataByKey(installerSettings.ProgramExchangeFileStorageName);
        if (exchangeFileStorage is null)
        {
            return ProjectsErrors.FileStorageDoesNotExists(installerSettings.ProgramExchangeFileStorageName);
        }

        IIProjectsManagerWithFileStorage? agentClient =
            await ProjectManagersFactory.CreateAgentClientWithFileStorage(_application.AppName, _logger,
                installerSettings, exchangeFileStorage, false, _messagesDataManager, request.UserName,
                cancellationToken);

        if (agentClient is null)
        {
            return ProjectsErrors.AgentClientDoesNotCreated;
        }

        Result<HtmlArchiveFileParameters> downloadHtmlResult = await agentClient.DownloadHtml(request.ProjectName,
            request.EnvironmentName, request.HtmlDeployFolder, archiveDateMask, archiveExtension,
            request.UploadTempExtension, cancellationToken);

        if (downloadHtmlResult.IsSuccess)
        {
            return downloadHtmlResult;
        }

        Error err = ProjectsErrors.HtmlCannotBeDownloaded(request.ProjectName);
        _logger.LogError("Html download error: {Description}", err.Description);
        return new ValidationError([.. downloadHtmlResult.Error.ToErrorArray(), err]);
    }
}
