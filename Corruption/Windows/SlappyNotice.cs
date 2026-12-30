using Corruption.Ipc;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Components;

namespace Corruption.Windows;

/// With Slappy & Grabby as the integration chosen, it shows climaxes and creampies, and Corruption needs it for them.
/// This says so while it isn't there, with how to install it. Nothing with Cummy chosen.
internal static class SlappyNotice
{
    /// Added in /xlsettings > Experimental > Custom Plugin Repositories.
    public const string RepoUrl = "https://raw.githubusercontent.com/CandyAppleUwU/SlappyGrabby/main/repo.json";
    public const string PageUrl = "https://github.com/CandyAppleUwU/SlappyGrabby";

    /// True while Slappy is the integration chosen, has been looked for and isn't usable.
    public static bool Applies(SlappyBridge slappy, Settings settings)
        => settings.ClimaxEffect == Corruption.Core.ClimaxEffect.Slappy && slappy.Checked && !slappy.IsAvailable;

    /// The notice, when it applies. Nothing otherwise.
    public static void Draw(SlappyBridge slappy, Settings settings, string id)
    {
        if (!Applies(slappy, settings)) return;
        ImGui.TextColored(Theme.Warning, $"Corruption is set to work with Slappy & Grabby. {slappy.Status}.");
        Theme.MutedWrapped("It shows your climaxes and creampies. Without it scenes still earn, but no creampie is counted, so nobody can get pregnant. To install it, add its link in /xlsettings > Experimental > Custom Plugin Repositories, save, then install Slappy & Grabby from the plugin installer. Or choose Cummy in Settings > Integration to use that instead.");
        if (ImGuiComponents.IconButtonWithText(FontAwesomeIcon.Copy, $"Copy the repository link##{id}"))
        {
            ImGui.SetClipboardText(RepoUrl);
            Notifier.Info("Copied Slappy & Grabby's repository link.");
        }
        if (ImGui.IsItemHovered()) ImGui.SetTooltip(RepoUrl);
        ImGui.SameLine();
        if (ImGui.Button($"Open its page##{id}")) Dalamud.Utility.Util.OpenLink(PageUrl);
        if (ImGui.IsItemHovered()) ImGui.SetTooltip(PageUrl);
    }
}
