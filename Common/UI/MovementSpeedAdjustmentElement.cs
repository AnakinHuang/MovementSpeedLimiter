using System;
using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameInput;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.Config.UI;
using Terraria.UI;

namespace MovementSpeedLimiter.Common.UI
{
    /// <summary>
    /// Keeps the native tModLoader float slider and adds a compact editable
    /// numeric field immediately to its left.
    /// </summary>
    public class MovementSpeedAdjustmentElement : FloatElement
    {
        public override void OnBind()
        {
            base.OnBind();

            float min = RangeAttribute?.Min is float minValue ? minValue : 0f;
            float max = RangeAttribute?.Max is float maxValue ? maxValue : 1f;
            float step = IncrementAttribute?.Increment is float increment ? increment : 0.01f;

            UIPanel inputPanel = new UIPanel();
            inputPanel.SetPadding(0f);
            inputPanel.Left.Set(-270f, 1f);
            inputPanel.Top.Set(0f, 0f);
            inputPanel.Width.Set(72f, 0f);
            inputPanel.Height.Set(30f, 0f);
            Append(inputPanel);

            FloatAdjustmentInput input = new FloatAdjustmentInput(
                () => (float)GetObject(),
                value => SetObject(Normalize(value, min, max, step))
            );

            input.Left.Set(6f, 0f);
            input.Top.Set(5f, 0f);
            input.Width.Set(-12f, 1f);
            input.Height.Set(20f, 0f);
            inputPanel.Append(input);
        }

        private static float Normalize(float value, float min, float max, float step)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
                return 0f;

            value = MathHelper.Clamp(value, min, max);

            if (step > 0f)
                value = min + (float)Math.Round((value - min) / step) * step;

            return MathHelper.Clamp(value, min, max);
        }
    }

    /// <summary>
    /// Small text-entry control. It uses Terraria's text-input pipeline and
    /// commits valid numeric input to the pending ModConfig value.
    /// </summary>
    internal sealed class FloatAdjustmentInput : UIElement
    {
        private readonly Func<float> getValue;
        private readonly Action<float> setValue;
        private readonly string hint;
        private string text;
        private bool focused;
        private int blinkCounter;

        public FloatAdjustmentInput(Func<float> getValue, Action<float> setValue)
        {
            this.getValue = getValue;
            this.setValue = setValue;
            hint = "e.g. -3.0";
            text = Format(getValue());
        }

        public override void LeftClick(UIMouseEvent evt)
        {
            base.LeftClick(evt);
            Main.clrInput();
            focused = true;
            text = Format(getValue());
        }

        public override void Update(GameTime gameTime)
        {
            if (focused && Main.mouseLeft &&
                !ContainsPoint(new Vector2(Main.mouseX, Main.mouseY)))
            {
                Commit();
            }

            if (!focused)
                text = Format(getValue());

            base.Update(gameTime);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle dimensions = GetDimensions();

            if (focused)
            {
                PlayerInput.WritingText = true;
                Main.instance.HandleIME();

                string newText = Main.GetInputText(text);

                if (Main.inputTextEscape)
                {
                    Main.inputTextEscape = false;
                    Commit();
                }
                else if (!string.Equals(newText, text, StringComparison.Ordinal))
                {
                    text = newText;
                    ApplyIfValid();
                }

                blinkCounter++;
            }

            string display = text;
            if (focused && (blinkCounter / 20) % 2 == 0)
                display += "|";

            if (string.IsNullOrEmpty(text) && !focused)
                Utils.DrawBorderString(spriteBatch, hint, new Vector2(dimensions.X, dimensions.Y), Color.Gray);
            else
                Utils.DrawBorderString(spriteBatch, display, new Vector2(dimensions.X, dimensions.Y), Color.White);
        }

        private void ApplyIfValid()
        {
            if ((float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value) ||
                 float.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)) &&
                !float.IsNaN(value) && !float.IsInfinity(value))
            {
                setValue(value);
            }
        }

        private void Commit()
        {
            focused = false;
            ApplyIfValid();
            text = Format(getValue());
        }

        private static string Format(float value)
        {
            return value.ToString("0.0##", CultureInfo.InvariantCulture);
        }
    }
}
