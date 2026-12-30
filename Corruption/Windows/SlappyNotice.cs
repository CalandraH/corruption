using Corruption.Ipc;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Components;

namespace Corruption.Windows;

/// Slappy & Grabby shows climaxes and creampies, and Corruption needs it for them. This says so while it isn't there,
/// with how to install it.
internal static class SlappyNotice
{
    /// Added in /xlsettings > Experimental > Custom Plugin Repositories.
    public const string RepoUrl = "https://raw.githubusercontent.com/CandyAppleUwU/SlappyGrabby/main/repo.json";
    public const string PageUrl = "https://github.com/CandyAppleUwU/SlappyGrabby";

    /// True while Slappy has been looked for and isn't usable.
    public static bool Applies(SlappyBridge slappy) => slappy.Checked && !slappy.IsAvailable;

    /// The notice, when it applies. Nothing otherwise.
    public static void Draw(SlappyBridge slappy, string id)
    {
        if (!Applies(slappy)) return;
        ImGui.TextColored(Theme.Warning, $"Corruption now needs Slappy & Grabby. {slappy.Status}.");
        Theme.MutedWrapped("It shows your climaxes and creampies, which Cummy used to. Without it scenes still earn, but no creampie is counted, so nobody can get pregnant. To install it, add its link in /xlsettings > Experimental > Custom Plugin Repositories, save, then install Slappy & Grabby from the plugin installer.");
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
