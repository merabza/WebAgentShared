using System.Collections.Generic;
using SystemTools.Application.Abstractions.Messaging;
using WebAgentContracts.WebAgentProjectsApiContracts.V1.Responses;

namespace WebAgentShared.LibProjectsApi.CommandRequests;

public sealed class UpdateServiceRequestCommand : ICommand<ProgramInstallResult>
{
    public string? ProjectName { get; set; }
    public string? EnvironmentName { get; set; }
    public string? ServiceUserName { get; set; }
    public string? AppSettingsFileName { get; set; }
    public string? ProgramArchiveDateMask { get; set; }
    public string? ProgramArchiveExtension { get; set; }
    public string? ParametersFileDateMask { get; set; }
    public string? ParametersFileExtension { get; set; }
    public string? UserName { get; set; }
    public string? ServiceDescriptionSignature { get; set; }
    public string? ProjectDescription { get; set; }

    //firewall-ში გასახსნელი პორტები; null ან ცარიელი სია ნიშნავს, რომ არაფერი იხსნება
    public List<int>? PortsToOpen { get; set; }

    //პროგრამის არქივის სახელის ნაწილი; null ან ცარიელი ნიშნავს, რომ სახელში არ შედის
    public string? SpaEnvMode { get; set; }

    //აუცილებელი დაინსტალირება: false-ისას უკვე დაინსტალირებული ბოლო ვერსია თავიდან აღარ ინსტალირდება
    public bool ForceInstall { get; set; }
}
