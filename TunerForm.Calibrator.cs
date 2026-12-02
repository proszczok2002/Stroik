using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms.Automation;

namespace Stroik;

internal sealed partial class TunerForm
{
    private readonly CheckBox _checkCalibratorOnStartup = new() { AutoSize = true };
    private readonly Button _checkCalibrator = new() { AutoSize = true };
    private readonly Button _openCalibrator = new() { AutoSize = true };
    private readonly TextBox _calibratorStatus = new() { ReadOnly = true, Dock = DockStyle.Fill };
    private bool _calibratorBusy, _calibratorOpening, _calibratorInstallOffered;
    private Version? _calibratorUpdateOffered;
    private static readonly Version LinkedCalibratorVersion = new(1, 0, 3);

    private void AddCalibratorSettings(TableLayoutPanel panel)
    {
        Add(panel, _openCalibrator);
        Add(panel, _checkCalibratorOnStartup);
        Add(panel, _checkCalibrator);
        Add(panel, _calibratorStatus);
        _openCalibrator.Click += async (_, _) => await OpenCalibratorAsync();
        _checkCalibratorOnStartup.Click += (_, _) => AnnounceCheckBoxState(_checkCalibratorOnStartup);
        _checkCalibrator.Click += async (_, _) => await CheckCalibratorAsync(startup: false);
    }

    private void ApplyCalibratorPreferences(Preferences settings)
    {
        _checkCalibratorOnStartup.Checked = settings.CheckCalibratorOnStartup;
        _calibratorInstallOffered = settings.CalibratorInstallOffered;
        Version.TryParse(settings.CalibratorUpdateOffered, out _calibratorUpdateOffered);
    }

    private void ApplyCalibratorLanguage()
    {
        _openCalibrator.AccessibleName = _openCalibrator.Text = T("Otwórz kalibrator", "Open calibrator");
        _checkCalibratorOnStartup.AccessibleName = _checkCalibratorOnStartup.Text = T("Sprawdzaj kalibrator przy uruchomieniu", "Check for the calibrator at startup");
        _checkCalibratorOnStartup.AccessibleDescription = T("Stroik pyta raz o pobranie brakującego kalibratora i raz o każdą nowszą wersję. Ręczne sprawdzanie jest dostępne niezależnie od tej opcji.",
            "Stroik offers a missing calibrator once and each newer version once. You can always check manually.");
        _checkCalibrator.AccessibleName = _checkCalibrator.Text = T("Sprawdź kalibrator teraz", "Check calibrator now");
        _calibratorStatus.AccessibleName = T("Stan kalibratora", "Calibrator status");
        if (string.IsNullOrEmpty(_calibratorStatus.Text))
            _calibratorStatus.Text = T("Kalibrator jest opcjonalny.", "The calibrator is optional.");
    }

    private void ReportCalibrator(string message)
    {
        _calibratorStatus.Text = message;
        if (IsHandleCreated)
            (_calibratorOpening ? _openCalibrator : _checkCalibrator).AccessibilityObject.RaiseAutomationNotification(AutomationNotificationKind.ActionCompleted,
                AutomationNotificationProcessing.ImportantMostRecent, message);
    }

    private async Task OpenCalibratorAsync()
    {
        if (_closing || IsDisposed || _calibratorBusy || _calibratorOpening || _updateChecks.IsRunning) return;
        _calibratorOpening = true;
        _openCalibrator.Enabled = _checkCalibrator.Enabled = false;
        CalibratorSession? session = null;
        bool preserveResult = false;
        try
        {
            string directory = _preferencesStore.ProgramDirectory;
            Version? installed = CalibratorUpdater.InstalledVersion(directory);
            if (installed is null || installed < LinkedCalibratorVersion)
            {
                if (!await CheckCalibratorAsync(startup: false, forLaunch: true) || _closing || IsDisposed) return;
                installed = CalibratorUpdater.InstalledVersion(directory);
                if (installed is null || installed < LinkedCalibratorVersion)
                {
                    ReportCalibrator(T("Do otwarcia ze Stroika potrzebny jest Kalibrator 1.0.3 lub nowszy.",
                        "Opening from Stroik requires calibrator 1.0.3 or later."));
                    return;
                }
            }

            ForkCalibration? original = _forkCalibration;
            session = CalibratorSession.Create(directory, original);
            int midi = _targetMidi >= 0 ? _targetMidi : _lastResolvedTarget;
            using var editor = Process.Start(session.LaunchInfo(Locale, midi)) ?? throw new InvalidOperationException("The calibrator did not start.");
            preserveResult = true;
            await editor.WaitForExitAsync();
            if (_closing || IsDisposed)
            {
                preserveResult = session.ReadResult() is not null;
                return;
            }
            ForkCalibration? result = session.ReadResult();
            if (result is null)
            {
                preserveResult = false;
                if (editor.ExitCode != 0) throw new InvalidOperationException("The calibrator exited with an error.");
                ReportCalibrator(T("Zamknięto kalibrator bez zastosowania zmian.", "The calibrator closed without applying changes."));
                return;
            }
            if (editor.ExitCode != 0 || !TryApplyCalibratorResult(original, result))
            {
                ReportCalibrator(Tf($"Nie zastosowano zmian. Zachowana kalibracja: {session.ResultPath}",
                    $"Changes were not applied. The calibration was kept at: {session.ResultPath}"));
                return;
            }
            preserveResult = false;
            RefreshForkAfterSelection();
            ReportCalibrator(T("Zastosowano kalibrację kamertonu.", "Fork calibration applied."));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException or
            System.Text.Json.JsonException or InvalidOperationException or Win32Exception)
        {
            if (_closing || IsDisposed) return;
            UpdateInstaller.Log("Calibrator session failed", error);
            string message = T("Nie udało się otworzyć kalibratora lub odebrać jego zmian.",
                "Could not open the calibrator or receive its changes.");
            ReportCalibrator(message);
            MessageBox.Show(this, message, _openCalibrator.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!preserveResult) session?.Cleanup();
            _calibratorOpening = false;
            if (!_closing && !IsDisposed) _openCalibrator.Enabled = _checkCalibrator.Enabled = true;
        }
    }

    private bool TryApplyCalibratorResult(ForkCalibration? original, ForkCalibration result)
    {
        if (!ReferenceEquals(_forkCalibration, original)) return false;
        var settings = ReadSettings();
        settings.ForkCalibration = result;
        if (!_preferencesStore.Save(settings)) return false;
        _forkCalibration = result;
        return true;
    }

    internal async Task<bool> CheckCalibratorAsync(bool startup, bool forLaunch = false)
    {
        if (_closing || IsDisposed || _calibratorBusy || (_calibratorOpening && !forLaunch) ||
            _updateChecks.IsRunning || (startup && !_checkCalibratorOnStartup.Checked)) return false;
        _calibratorBusy = true;
        bool confirmed = false;
        try
        {
            string directory = _preferencesStore.ProgramDirectory;
            Version? installed = CalibratorUpdater.InstalledVersion(directory);
            if (startup && installed is null && _calibratorInstallOffered) return false;
            if (!startup) ReportCalibrator(T("Sprawdzam wersję kalibratora…", "Checking the calibrator version…"));
            CalibratorRelease release = await CalibratorUpdater.FetchAsync();
            if (_closing || IsDisposed || (startup && (!_checkCalibratorOnStartup.Checked || !ContainsFocus))) return false;
            if (!CalibratorUpdater.ShouldOffer(installed, release.Version, startup, _calibratorInstallOffered, _calibratorUpdateOffered))
            {
                if (!startup) ReportCalibrator(Tf($"Kalibrator {installed} jest aktualny.", $"Calibrator {installed} is up to date."));
                return false;
            }

            string title = installed is null
                ? T("Pobieranie kalibratora", "Calibrator download")
                : T("Aktualizacja kalibratora", "Calibrator update");
            string message = installed is null
                ? Tf($"Brakuje opcjonalnego kalibratora kamertonu. Czy pobrać wersję {release.Version} z GitHuba i zapisać obok Stroik.exe?", $"The optional fork calibrator is missing. Download version {release.Version} from GitHub and save it next to Stroik.exe?")
                : Tf($"Masz kalibrator {installed}. Czy pobrać wersję {release.Version} z GitHuba i zastąpić plik obok Stroik.exe?", $"You have calibrator {installed}. Download version {release.Version} from GitHub and replace the file next to Stroik.exe?");
            using var offer = new CalibratorOfferDialog(title, message, Locale, _dark.Checked);
            bool yes = offer.ShowDialog(this) == DialogResult.Yes;
            if (installed is null) _calibratorInstallOffered = true;
            else _calibratorUpdateOffered = release.Version;
            Persist();
            if (!yes)
            {
                if (!startup) ReportCalibrator(T("Pobieranie kalibratora pominięte.", "Calibrator download skipped."));
                return false;
            }

            confirmed = true;
            ReportCalibrator(T("Pobieram kalibrator i sprawdzam sumę SHA-256…", "Downloading the calibrator and verifying SHA-256…"));
            await CalibratorUpdater.InstallAsync(directory, release);
            if (_closing || IsDisposed) return false;
            ReportCalibrator(Tf($"Kalibrator {release.Version} jest gotowy obok Stroik.exe.", $"Calibrator {release.Version} is ready next to Stroik.exe."));
            if (!forLaunch) MessageBox.Show(this, _calibratorStatus.Text, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or HttpRequestException or OperationCanceledException or
            System.Text.Json.JsonException or InvalidDataException or InvalidOperationException or KeyNotFoundException or FormatException)
        {
            if (_closing || IsDisposed || (startup && !confirmed)) return false;
            UpdateInstaller.Log("Calibrator check or install failed", error);
            string text = confirmed
                ? T("Nie udało się zapisać kalibratora. Zamknij kalibrator, jeśli jest uruchomiony, i sprawdź prawo zapisu w folderze. Możesz ponowić próbę w Ustawieniach.",
                    "Could not save the calibrator. Close it if it is running and check that the folder is writable. You can retry in Settings.")
                : T("Nie udało się sprawdzić kalibratora. Sprawdź połączenie i ponów próbę w Ustawieniach.", "Could not check the calibrator. Check the connection and retry in Settings.");
            ReportCalibrator(text);
            MessageBox.Show(this, text, T("Kalibrator kamertonu", "Fork calibrator"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }
        finally { _calibratorBusy = false; }
    }
}

internal sealed class CalibratorOfferDialog : Form
{
    internal CalibratorOfferDialog(string title, string message, string language, bool dark)
    {
        Text = title;
        AccessibleName = title;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = MaximizeBox = false;
        Size = new Size(540, 245);
        MinimumSize = new Size(410, 220);
        AutoScaleMode = AutoScaleMode.Dpi;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(12) };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var prompt = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
            AccessibleName = title, Text = message, TabIndex = 0 };
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, TabIndex = 1 };
        var yes = new Button { AutoSize = true, DialogResult = DialogResult.Yes, TabIndex = 0,
            Text = UiLanguages.Get(language, "Tak, pobierz kalibrator", "Yes, download the calibrator") };
        var no = new Button { AutoSize = true, DialogResult = DialogResult.No, TabIndex = 1,
            Text = UiLanguages.Get(language, "Nie", "No") };
        layout.Controls.Add(prompt, 0, 0);
        buttons.Controls.AddRange([yes, no]);
        layout.Controls.Add(buttons, 0, 1);
        Controls.Add(layout);
        AcceptButton = CancelButton = no;
        WindowsTheme.Apply(this, dark);
        Shown += (_, _) => { prompt.SelectionLength = 0; prompt.SelectionStart = 0; prompt.Focus(); };
    }
}
