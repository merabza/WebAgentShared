using FluentValidation;
using ToolsManagement.Installer.Html;
using WebAgentShared.LibProjectsApi.CommandRequests;

namespace WebAgentShared.LibProjectsApi.Validators;

// ReSharper disable once UnusedType.Global
public sealed class UpdateHtmlCommandValidator : AbstractValidator<UpdateHtmlRequestCommand>
{
    public UpdateHtmlCommandValidator()
    {
        RuleFor(x => x.ProjectName).FileName();
        RuleFor(x => x.EnvironmentName).Name();
        //არსებული, სრული გზა, რომელიც ფაილური სისტემის ძირი არ არის და ".." არ აქვს
        RuleFor(x => x.HtmlDeployFolder).NotEmpty().MaximumLength(256)
            .Must(folder => HtmlUpdater.CheckDeployFolder(folder) is null)
            .WithMessage(x => HtmlUpdater.CheckDeployFolder(x.HtmlDeployFolder));
        RuleFor(x => x.ArchiveDateMask).DateMask();
        RuleFor(x => x.ArchiveExtension).FileExtension();
    }
}
