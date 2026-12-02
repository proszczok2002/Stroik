using Stroik;

internal static class CalibratorThemeChecks
{
    internal static void Run()
    {
        using var fixture = new PortablePreferencesChecks.Fixture();
        string directory = fixture.ProgramDirectory;
        Directory.CreateDirectory(directory);
        string tunerSettings = Path.Combine(directory, "Stroik.settings.json");
        string calibratorSettings = Path.Combine(directory, "Stroik-Kalibrator.settings.json");
        string calibration = Path.Combine(directory, "my-fork.json");
        const string tunerJson = "{\"DarkTheme\":true}";
        const string calibrationJson = "{\"format\":\"stroik-fork-calibration\",\"version\":2,\"notes\":{}}";
        File.WriteAllText(tunerSettings, tunerJson);
        File.WriteAllText(calibration, calibrationJson);

        if (CalibratorThemeSettings.Load(directory) != CalibratorTheme.MatchStroik ||
            !CalibratorThemeSettings.IsDark(directory, CalibratorTheme.MatchStroik) ||
            File.Exists(calibratorSettings))
            throw new Exception("Fresh calibrator did not inherit Stroik's saved dark theme without writing settings.");

        foreach (var choice in Enum.GetValues<CalibratorTheme>())
        {
            if (!CalibratorThemeSettings.TrySave(directory, choice) || CalibratorThemeSettings.Load(directory) != choice ||
                CalibratorThemeSettings.IsDark(directory, choice) != (choice != CalibratorTheme.Light))
                throw new Exception("Calibrator theme preference did not round-trip: " + choice);
        }
        if (File.ReadAllText(tunerSettings) != tunerJson || File.ReadAllText(calibration) != calibrationJson)
            throw new Exception("Changing appearance altered the tuner settings or calibration.");

        File.WriteAllText(tunerSettings, "{\"DarkTheme\":false}");
        File.WriteAllText(calibratorSettings, "{\"theme\":\"Unknown\"}");
        if (CalibratorThemeSettings.Load(directory) != CalibratorTheme.MatchStroik ||
            CalibratorThemeSettings.IsDark(directory, CalibratorTheme.MatchStroik) ||
            !CalibratorThemeSettings.IsDark(directory, CalibratorTheme.Dark))
            throw new Exception("Calibrator did not fall back to the updated Stroik theme or honor its standalone override.");

        using var window = new Form();
        using var container = new Panel();
        using var notes = new ListBox { AccessibleName = "Target note" };
        using var theme = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Appearance theme" };
        using var slider = new TrackBar { AccessibleName = "Volume" };
        using var button = new Button { Text = "Apply" };
        window.Controls.Add(container);
        container.Controls.AddRange([notes, theme, slider, button]);
        WindowsTheme.Apply(window, true);
        bool dark = !SystemInformation.HighContrast;
        if (window.BackColor != (dark ? Color.FromArgb(30, 30, 30) : SystemColors.Control) ||
            notes.BackColor != (dark ? Color.FromArgb(48, 48, 48) : SystemColors.Window) ||
            theme.BackColor != notes.BackColor || theme.DrawMode != DrawMode.OwnerDrawFixed || !theme.TabStop ||
            slider.BackColor != window.BackColor ||
            button.UseVisualStyleBackColor == dark || !notes.TabStop || !slider.TabStop || !button.TabStop)
            throw new Exception("Shared theme hid keyboard controls or did not match the accessible palette.");
        WindowsTheme.Apply(window, false);
        if (notes.BackColor != SystemColors.Window || !button.UseVisualStyleBackColor)
            throw new Exception("Switching to the light theme did not restore native colors.");
        Console.WriteLine("Calibrator portable theme, shared palette, light and dark overrides, and untouched calibration: OK");
    }
}
