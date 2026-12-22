using FluentValidation;
using ToolsManagement.Installer.Maintenance;
using WebAgentShared.LibProjectsApi.CommandRequests;

namespace WebAgentShared.LibProjectsApi.Validators;

// ReSharper disable once UnusedType.Global
public sealed class TurnOffMaintenancePageCommandValidator : AbstractValidator<TurnOffMaintenancePageRequestCommand>
{
    public TurnOffMaintenancePageCommandValidator()
    {
        RuleFor(x => x.SiteDomain).Must(MaintenancePageSwitcher.IsValidSiteDomain)
            .WithMessage("SiteDomain is not a valid domain name");
    }
}
