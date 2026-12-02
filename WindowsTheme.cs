using System.Runtime.InteropServices;

namespace Stroik;

internal static class WindowsTheme
{
    internal static bool IsDark(bool requested) => requested && !SystemInformation.HighContrast;

    internal static void Apply(Form form, bool requested)
    {
        bool dark = IsDark(requested);
        Color background = dark ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
        Color foreground = dark ? Color.WhiteSmoke : SystemColors.ControlText;
        Color field = dark ? Color.FromArgb(48, 48, 48) : SystemColors.Window;
        ApplyToControls(form);
        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
        {
            int enabled = dark ? 1 : 0;
            if (DwmSetWindowAttribute(form.Handle, 20, ref enabled, sizeof(int)) != 0)
                DwmSetWindowAttribute(form.Handle, 19, ref enabled, sizeof(int));
        }

        void ApplyToControls(Control control)
        {
            bool input = control is TextBoxBase or ListControl or NumericUpDown;
            control.BackColor = input ? field : background;
            control.ForeColor = input && !dark ? SystemColors.WindowText : foreground;
            if (control is Button button) button.UseVisualStyleBackColor = !dark;
            if (control is ComboBox { DropDownStyle: ComboBoxStyle.DropDownList, DrawMode: DrawMode.Normal } combo)
            {
                // Native visual styles can paint a light selection field even when
                // ForeColor is light. Draw the item while retaining the native control.
                combo.DrawMode = DrawMode.OwnerDrawFixed;
                combo.DrawItem += DrawComboItem;
            }
            foreach (Control child in control.Controls) ApplyToControls(child);
        }
    }

    private static void DrawComboItem(object? sender, DrawItemEventArgs e)
    {
        var combo = (ComboBox)sender!;
        bool selected = (e.State & DrawItemState.Selected) != 0 && (e.State & DrawItemState.ComboBoxEdit) == 0;
        Color background = selected ? SystemColors.Highlight : combo.BackColor;
        Color foreground = !combo.Enabled ? SystemColors.GrayText : selected ? SystemColors.HighlightText : combo.ForeColor;
        using var fill = new SolidBrush(background);
        e.Graphics.FillRectangle(fill, e.Bounds);
        if (e.Index >= 0 && e.Index < combo.Items.Count)
        {
            var textBounds = Rectangle.Inflate(e.Bounds, -2, 0);
            TextRenderer.DrawText(e.Graphics, combo.GetItemText(combo.Items[e.Index]), combo.Font, textBounds, foreground,
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        if ((e.State & (DrawItemState.Focus | DrawItemState.NoFocusRect)) == DrawItemState.Focus)
            ControlPaint.DrawFocusRectangle(e.Graphics, e.Bounds, foreground, background);
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int valueSize);
}
