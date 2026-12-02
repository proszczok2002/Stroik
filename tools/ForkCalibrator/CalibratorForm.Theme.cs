namespace Stroik;

internal sealed partial class CalibratorForm
{
    private readonly Label _appearanceLabel = new();
    private readonly ComboBox _appearance = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private CalibratorTheme _appearanceChoice;
    private bool _translatingAppearance;

    private void InitializeAppearance()
    {
        _appearanceChoice = CalibratorThemeSettings.Load(AppContext.BaseDirectory);
        _appearance.SelectedIndexChanged += (_, _) =>
        {
            if (_translatingAppearance || _appearance.SelectedIndex < 0) return;
            _appearanceChoice = (CalibratorTheme)_appearance.SelectedIndex;
            ApplyAppearance();
            if (!CalibratorThemeSettings.TrySave(AppContext.BaseDirectory, _appearanceChoice))
                MessageBox.Show(this, T("Nie udało się zapisać ustawienia motywu obok Kalibratora.",
                    "Could not save the theme setting next to the calibrator."),
                    T("Nie można zapisać", "Cannot save"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        };
        Activated += (_, _) =>
        {
            if (_appearanceChoice == CalibratorTheme.MatchStroik) ApplyAppearance();
        };
        ApplyAppearance();
    }

    private void TranslateAppearance()
    {
        _appearanceLabel.Text = _appearance.AccessibleName = T("Motyw wyglądu", "Appearance theme");
        _translatingAppearance = true;
        _appearance.BeginUpdate();
        try
        {
            _appearance.Items.Clear();
            _appearance.Items.AddRange([T("Jak w Stroiku", "Match Stroik"), T("Jasny", "Light"), T("Ciemny", "Dark")]);
            _appearance.SelectedIndex = (int)_appearanceChoice;
        }
        finally
        {
            _appearance.EndUpdate();
            _translatingAppearance = false;
        }
    }

    private void ApplyAppearance() => WindowsTheme.Apply(this,
        CalibratorThemeSettings.IsDark(AppContext.BaseDirectory, _appearanceChoice));

    protected override void OnSystemColorsChanged(EventArgs e)
    {
        base.OnSystemColorsChanged(e);
        if (IsHandleCreated) ApplyAppearance();
    }
}
