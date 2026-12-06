using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;
using MovementSpeedLimiter.Common.Diagnostics;

namespace MovementSpeedLimiter.Common.UI;

internal sealed class MovementStatisticsUIState : UIState
{
    private readonly Mod owner;
    private readonly Action close;
    private readonly Func<Vector2> pointer;
    private readonly MovementStatisticsWindowLayout layout;
    private readonly List<UIText> values = new();
    private readonly List<string> ids = new();
    private UIPanel panel;
    private UIList entries;
    private UIScrollbar scrollbar;
    private UIText opacityText;
    private UIAutoScaleTextTextPanel<string> lockButton;
    private bool dragging;
    private Vector2 offset;
    private ulong lastRefresh;
    private float previousWidth = -1, previousHeight = -1;

    internal MovementStatisticsUIState(Mod owner, Action close, Func<Vector2> pointer)
    {
        this.owner = owner;
        this.close = close;
        this.pointer = pointer;
        layout = MovementStatisticsWindowLayout.Load(owner);
    }

    internal bool OwnsPointer => panel != null && (dragging || panel.ContainsPoint(pointer()));
    private static string L(string key) => MovementDiagnostics.L(key);

    public override void OnInitialize()
    {
        panel = new UIPanel { BorderColor = new Color(190, 155, 75) };
        panel.SetPadding(8);
        Append(panel);

        var title = new UIAutoScaleTextTextPanel<string>(L("Title"), 1f) { TextColor = new Color(110, 215, 180) };
        title.SetPadding(3);
        title.Width.Set(-40, 1);
        title.Height.Set(30, 0);
        title.OnLeftMouseDown += (evt, _) =>
        {
            if (layout.Locked)
                return;
            dragging = true;
            var bounds = panel.GetDimensions();
            offset = evt.MousePosition - new Vector2(bounds.X, bounds.Y);
        };
        title.OnLeftMouseUp += (_, _) => EndDrag();
        panel.Append(title);
        var dismiss = Button("X", 0, 34, close, 0);
        dismiss.Left.Set(-34, 1);

        Button("-", 0, 30, () => ChangeOpacity(-5));
        opacityText = new UIText("", 0.75f) { IgnoresMouseInteraction = true };
        opacityText.Left.Set(35, 0);
        opacityText.Top.Set(43, 0);
        panel.Append(opacityText);
        Button("+", 118, 30, () => ChangeOpacity(5));
        lockButton = Button("", 0, 94, () =>
        {
            EndDrag();
            layout.Locked = !layout.Locked;
            ApplyAppearance();
            layout.Save(owner);
        });
        lockButton.Left.Set(-194, 1);
        var resetLayout = Button(L("Reset"), 0, 94, () =>
        {
            dragging = false;
            layout.X = layout.Y = -1;
            layout.Opacity = 75;
            layout.Locked = false;
            ApplyBounds();
            ApplyAppearance();
            layout.Save(owner);
        });

        resetLayout.Left.Set(-94, 1);

        entries = new UIList { ListPadding = 4, ManualSortMethod = _ => { } };
        entries.Top.Set(76, 0);
        entries.Width.Set(-23, 1);
        entries.Height.Set(-76, 1);
        panel.Append(entries);
        scrollbar = new UIScrollbar();
        scrollbar.Top.Set(76, 0);
        scrollbar.Left.Set(-16, 1);
        scrollbar.Height.Set(-76, 1);
        panel.Append(scrollbar);
        entries.SetScrollbar(scrollbar);
        ApplyAppearance();
        ApplyBounds();
        Refresh();
    }

    private UIAutoScaleTextTextPanel<string> Button(string label, float left, float width, Action action, float top = 36)
    {
        UIAutoScaleTextTextPanel<string> button = label is "+" or "-"
            ? new StepButton(label == "+")
            : new UIAutoScaleTextTextPanel<string>(label, 0.75f);
        button.SetPadding(3);
        button.Left.Set(left, 0);
        button.Top.Set(top, 0);
        button.Width.Set(width, 0);
        button.Height.Set(30, 0);
        button.OnLeftClick += (_, _) => action();
        panel.Append(button);
        return button;
    }

    private void ChangeOpacity(int delta)
    {
        layout.Opacity = Math.Clamp(layout.Opacity + delta, 10, 100);
        ApplyAppearance();
        layout.Save(owner);
    }

    private void ApplyAppearance()
    {
        panel.BackgroundColor = new Color(23, 34, 56) * (layout.Opacity / 100f);
        opacityText.SetText(layout.Opacity + "%");
        lockButton.SetText(L(layout.Locked ? "Unlock" : "Lock"));
    }

    private Vector2 ViewSize()
    {
        var area = GetDimensions();
        return new Vector2(area.Width > 0 ? area.Width : Main.screenWidth / Main.UIScale,
            area.Height > 0 ? area.Height : Main.screenHeight / Main.UIScale);
    }

    private void ApplyBounds()
    {
        Vector2 viewport = ViewSize();
        float w = Math.Min(480, Math.Max(1, viewport.X));
        float h = Math.Min(520, Math.Max(1, viewport.Y));
        layout.X = Math.Clamp(layout.X < 0 ? viewport.X - w - 30 : layout.X, 0, Math.Max(0, viewport.X - w));
        layout.Y = Math.Clamp(layout.Y < 0 ? 100 : layout.Y, 0, Math.Max(0, viewport.Y - h));
        panel.Left.Set(layout.X, 0);
        panel.Top.Set(layout.Y, 0);
        panel.Width.Set(w, 0);
        panel.Height.Set(h, 0);
        panel.Recalculate();
        previousWidth = viewport.X;
        previousHeight = viewport.Y;
    }

    private void EndDrag()
    {
        if (!dragging)
            return;
        dragging = false;
        layout.Save(owner);
    }

    internal void Persist()
    {
        dragging = false;
        layout.Save(owner);
    }

    public override void Update(GameTime gameTime)
    {
        Vector2 viewport = ViewSize();
        if (viewport.X != previousWidth || viewport.Y != previousHeight)
            ApplyBounds();
        if (dragging)
        {
            if (!Main.hasFocus || Mouse.GetState().LeftButton != ButtonState.Pressed)
                EndDrag();
            else
            {
                Vector2 position = pointer() - offset;
                layout.X = Math.Max(0, position.X);
                layout.Y = Math.Max(0, position.Y);
                ApplyBounds();
            }
        }
        if (OwnsPointer)
        {
            Main.LocalPlayer.mouseInterface = true;
            PlayerInput.LockVanillaMouseScroll("MovementSpeedLimiter/Statistics");
        }

        ulong now = Main.GameUpdateCount;
        if (now - lastRefresh >= 6)
        {
            lastRefresh = now;
            Refresh();
        }
        base.Update(gameTime);
    }

    private void Refresh()
    {
        string[][] rows = MovementDiagnostics.GetRows();
        bool rebuild = rows.Length != ids.Count;
        if (!rebuild)
            for (int i = 0; i < rows.Length; i++)
                if (rows[i][0] != ids[i])
                {
                    rebuild = true;
                    break;
                }
        if (rebuild)
        {
            entries.Clear();
            values.Clear();
            ids.Clear();
            string group = null;
            foreach (string[] row in rows)
            {
                if (group != row[1])
                {
                    group = row[1];
                    var heading = new UIText(group, 0.95f) { TextColor = Color.White };
                    heading.Height.Set(29, 0);
                    heading.Top.Set(4, 0);
                    var section = new UIElement();
                    section.Width.Set(0, 1);
                    section.Height.Set(33, 0);
                    section.Append(heading);
                    entries.Add(section);
                }
                var text = new UIText("", 0.78f) { TextColor = new Color(179, 231, 213) };
                text.Height.Set(21, 0);
                entries.Add(text);
                values.Add(text);
                ids.Add(row[0]);
            }
        }
        for (int i = 0; i < rows.Length; i++)
            values[i].SetText(rows[i][2] + ": " + rows[i][3]);
    }
}
