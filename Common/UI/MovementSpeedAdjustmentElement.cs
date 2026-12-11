using AnakinsQoL.Internal;
using System;
using System.Globalization;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameInput;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader.Config.UI;
using Terraria.UI;

namespace MovementSpeedLimiter.Common.UI;

/// <summary>
/// A single native float setting with a text/step row above a native slider.
/// Both rows bind the same pending member; no proxy fields or config copies.
/// </summary>
public sealed class MovementSpeedAdjustmentElement : ConfigElement
{
    private readonly Dictionary<UIElement, bool> originalMouse = new();
    private bool Editable => MemberInfo.CanWrite &&
        (MemberInfo.Name != "GlobalMovementScale" || (Item switch
        {
            MovementSpeedClientConfig client => client.ScaleGlobalMovement,
            MovementSpeedServerConfig server => server.ScaleGlobalMovement,
            _ => false
        }));
    public override void OnBind()
    {
        base.OnBind();
        DrawLabel = false;
        Height.Set(66f, 0f);

        float min = RangeAttribute?.Min is float minValue ? minValue : 0f;
        float max = RangeAttribute?.Max is float maxValue ? maxValue : 1f;
        float increment = IncrementAttribute?.Increment is float step && step > 0f ? step : 0.1f;
        float Read() => GlobalMovementPolicy.NormalizeEditor((float)GetObject(), min, max, increment);
        void Write(float value)
        {
            if (!Editable || !float.IsFinite(value))
                return;
            float normalized = GlobalMovementPolicy.NormalizeEditor(value, min, max, increment);
            if ((float)GetObject() != normalized)
                SetObject(normalized);
        }

        var inputPanel = new UIPanel();
        inputPanel.SetPadding(0f);
        inputPanel.Left.Set(-116f, 1f);
        inputPanel.Top.Set(2f, 0f);
        inputPanel.Width.Set(72f, 0f);
        inputPanel.Height.Set(28f, 0f);
        Append(inputPanel);

        var input = new FloatAdjustmentInput(Read, Write, increment == 1f ? "0" : "0.0");
        // Full visible numeric box; keep the accepted text inset.
        input.Left.Set(0f, 0f);
        input.Top.Set(0f, 0f);
        input.Width.Set(0f, 1f);
        input.Height.Set(0f, 1f);
        input.IgnoresMouseInteraction = !MemberInfo.CanWrite;
        inputPanel.Append(input);

        AddStepButton("-", -increment, -42f);
        AddStepButton("+", increment, -21f);

        void AddStepButton(string label, float delta, float left)
        {
            var button = new StepButton(label == "+");
            button.SetPadding(0f);
            button.Left.Set(left, 1f);
            button.Top.Set(2f, 0f);
            button.Width.Set(19f, 0f);
            button.Height.Set(28f, 0f);
            button.IgnoresMouseInteraction = !MemberInfo.CanWrite;
            button.OnLeftClick += (_, _) =>
            {
                if (!Editable) return;
                input.Commit();
                Write(Read() + delta);
                input.Refresh();
            };
            Append(button);
        }

        // Bind the real native FloatElement to the very same pending
        // member, not to a mirror property. Its native drag/tooltip logic
        // and SetObject -> SetPendingChanges pipeline remain intact.
        var slider = new AdjustmentSlider(() => Editable);
        slider.Bind(MemberInfo, Item, List, Index);
        slider.OnBind();
        slider.Top.Set(34f, 0f);
        slider.Height.Set(30f, 0f);
        slider.Width.Set(0f, 1f);
        Append(slider);
        originalMouse.Clear();
        foreach (var child in Children) Capture(child);
        UpdateMouse();
    }

    private void Capture(UIElement child)
    {
        originalMouse[child] = child.IgnoresMouseInteraction;
        foreach (var element in child.Children) Capture(element);
    }

    private void UpdateMouse()
    {
        foreach (var entry in originalMouse)
            entry.Key.IgnoresMouseInteraction = !Editable || entry.Value;
    }

    public override void Update(GameTime gameTime)
    {
        UpdateMouse();
        base.Update(gameTime);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        NativePrecisionLabel.Draw(spriteBatch, GetDimensions(), TextDisplayFunction(), Editable, ReloadRequired && ValueChanged);
    }

    private sealed class AdjustmentSlider : FloatElement
    {
        private readonly Func<bool> editable;
        internal AdjustmentSlider(Func<bool> editable) => this.editable = editable;
        public override void OnBind()
        {
            base.OnBind();
            DrawLabel = false;
        }

        protected override float GetValue() =>
            GlobalMovementPolicy.NormalizeEditor(base.GetValue(), Min, Max, Increment);

        protected override void SetValue(object value)
        {
            if (editable() && MemberInfo.CanWrite && value is float number && float.IsFinite(number))
            {
                float normalized = GlobalMovementPolicy.NormalizeEditor(number, Min, Max, Increment);
                if ((float)GetObject() != normalized)
                    base.SetValue(normalized);
            }
        }
    }
}

// tML's UIFocusInputTextField is internal. Use the same public Terraria
// text-input pipeline instead of reflecting private UI or duplicating data.
internal sealed class FloatAdjustmentInput : UIElement
{
    private readonly Func<float> getValue;
    private readonly Action<float> setValue;
    private readonly string format;
    private string text;
    private bool focused;
    private int blinkCounter;

    internal FloatAdjustmentInput(Func<float> getValue, Action<float> setValue, string format)
    {
        this.getValue = getValue;
        this.setValue = setValue;
        this.format = format;
        Refresh();
    }

    internal void Refresh() => text = getValue().ToString(format, CultureInfo.InvariantCulture);

    public override void LeftClick(UIMouseEvent evt)
    {
        base.LeftClick(evt);
        // Restore the original MSL native local focus lifecycle.
        if (IgnoresMouseInteraction || focused || !Main.hasFocus)
            return;

        Main.clrInput();
        Main.inputTextEnter = false;
        Main.inputTextEscape = false;
        focused = true;
        blinkCounter = 0;
        Refresh();
    }

    public override void Update(GameTime gameTime)
    {
        if (focused && (!Main.hasFocus || IgnoresMouseInteraction))
            Cancel();

        if (focused && Main.mouseLeft &&
            !ContainsPoint(new Vector2(Main.mouseX, Main.mouseY)))
            Commit();

        if (!focused)
            Refresh();

        base.Update(gameTime);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        if (focused && (!Main.hasFocus || IgnoresMouseInteraction)) Cancel();
        if (focused)
        {
            PlayerInput.WritingText = true;
            Main.instance.HandleIME();
            string next = Main.GetInputText(text);
            if (next.Length <= 32 || next.Length < text.Length) text = next;
            if (Main.inputTextEscape)
            {
                Main.inputTextEscape = false;
                Cancel();
            }
            else if (Main.inputTextEnter)
            {
                Main.inputTextEnter = false;
                Commit();
            }
            blinkCounter++;
        }
        else
        {
            // The native slider may have changed the pending value in this
            // draw/update cycle. Do not display a stale cached number.
            Refresh();
        }

        string display = text;
        // Keep long invalid drafts from drawing outside the small input box.
        if (display.Length > 6)
            display = display.Substring(display.Length - 6);
        if (focused && (blinkCounter / 20) % 2 == 0)
            display += "|";
        CalculatedStyle dimensions = GetDimensions();
        Utils.DrawBorderString(spriteBatch, display,
            new Vector2(dimensions.X + 5f, dimensions.Y + 4f), Color.White, 0.85f);
    }

    private void ReleaseFocus()
    {
        focused = false;
    }

    private void Cancel()
    {
        ReleaseFocus();
        Refresh();
    }

    public override void OnDeactivate()
    {
        Cancel();
        base.OnDeactivate();
    }

    internal void Commit()
    {
        if (!focused)
            return;

        ReleaseFocus();
        if ((float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value) ||
             float.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)) &&
            float.IsFinite(value))
            setValue(value);
        Refresh();
    }
}
