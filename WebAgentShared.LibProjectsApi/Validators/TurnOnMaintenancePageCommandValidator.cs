using FluentValidation;
using ToolsManagement.Installer.Maintenance;
using WebAgentShared.LibProjectsApi.CommandRequests;

namespace WebAgentShared.LibProjectsApi.Validators;

// ReSharper disable once UnusedType.Global
public sealed class TurnOnMaintenancePageCommandValidator : AbstractValidator<TurnOnMaintenancePageRequestCommand>
{
    //გვერდი ერთი html ფაილია, ჩაშენებული სტილებითა და სურათებით
    private const int PageContentMaxLength = 5 * 1024 * 1024;

    public TurnOnMaintenancePageCommandValidator()
    {
        RuleFor(x => x.SiteDomain).Must(MaintenancePageSwitcher.IsValidSiteDomain)
            .WithMessage("SiteDomain is not a valid domain name");
        RuleFor(x => x.PageContent).NotEmpty().MaximumLength(PageContentMaxLength);
    }
}
