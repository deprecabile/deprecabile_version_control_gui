using Deprecabile.GitGui.Presentation;

namespace Deprecabile.GitGui.Tests.Fakes;

internal sealed class FakeSettingsDialog : ISettingsDialog
{
    public List<SettingsViewModel> Shown { get; } = [];

    public void Show(SettingsViewModel settings) => Shown.Add(settings);
}
