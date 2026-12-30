using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Corruption.Core;
using Corruption.Ipc;
using Corruption.Scene;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Components;
using Dalamud.Interface.Windowing;

namespace Corruption.Windows;

/// Which hole your climax lands in: open for 10 seconds after it, near the middle of the screen. A click picks; closing it or
/// letting it run out lets the climax land by itself.
public sealed class ClimaxPickerWindow : Window
{
    private const ImGuiWindowFlags PickerFlags = ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.AlwaysAutoResize
        | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoFocusOnAppearing;

    private readonly SceneService scene;

    public ClimaxPickerWindow(SceneService scene) : base("Where it lands###CorruptionPicker", PickerFlags)
    {
        this.scene = scene;
        RespectCloseHotkey = false;
        IsOpen = true;
    }

    public override bool DrawConditions() => scene.Engine?.Picker is not null && scene.PickerCanShow;

    public override void PreDraw()
    {
        var viewport = ImGui.GetMainViewport();
        ImGui.SetNextWindowPos(viewport.Pos + new Vector2(viewport.Size.X / 2f, viewport.Size.Y * 0.3f), ImGuiCond.Appearing, new Vector2(0.5f, 0f));
    }

    public override void Draw()
    {
        using var content = Theme.Content();
        if (scene.Engine is not { Picker: { } pick } engine) return;
        var now = DateTime.UtcNow;
        Theme.Heading(FontAwesomeIcon.Tint, pick.Partner is { } partner ? $"Inside {partner.Name}?" : "Where?");
        var left = Math.Max(0, (pick.ClosesAt - now).TotalSeconds);
        Theme.GradientBar((float)(left / ClimaxPicker.OpenFor.TotalSeconds), Theme.VioletDeep, Theme.Pink, $"{Math.Ceiling(left):0}s");

        for (var i = 0; i < pick.Spots.Count; i++)
        {
            if (i > 0) ImGui.SameLine();
            var spot = pick.Spots[i];
            if (Theme.PrimaryButton(FontAwesomeIcon.Heart, spot == CreampieAim.Pussy ? "Pussy" : "Ass")) Tell(engine.PickLanding(now, spot));
        }
        if (ImGuiComponents.IconButtonWithText(FontAwesomeIcon.Random, "Let it land")) Tell(engine.PickLanding(now, null));
        if (ImGui.IsItemHovered()) ImGui.SetTooltip("Where your bodies are, as it worked before. The same happens if you don't pick.");
    }

    private static void Tell(string? refusal)
    {
        if (refusal is not null) Notifier.Info(refusal);
    }
}
