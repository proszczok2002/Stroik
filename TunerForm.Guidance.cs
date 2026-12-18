namespace Stroik;

internal sealed partial class TunerForm
{
    private volatile bool _waitingForResultSpeech;
    private int _resultSpeechEpoch;
    private long _speakerAdvanceUntil;
    private bool ConfirmedNavigationEnabled => _activeInterval is null &&
        (_activeMethod == TuningMethod.Electronic ? _doubleStrikeEnabled :
         _activeMethod == TuningMethod.HybridHeadphones && _forkTapEnabled);

    // Arm navigation only once the user has heard the result. The microphone
    // must not interpret the synthesizer or the reference as navigation strikes.
    private async void ReadResult(string text, int inTuneMidi = -1, double frequency = 0, double tolerance = 5)
    {
        int epoch = ++_resultSpeechEpoch;
        int generation = Volatile.Read(ref _measurementGeneration);
        _waitingForResultSpeech = true;
        bool speakers = _activeMethod == TuningMethod.HybridSpeakers;
        bool hybrid = speakers || _activeMethod == TuningMethod.HybridHeadphones;
        if (hybrid) _fork.Stop();
        if (speakers) { _acceptAudio = false; _practice.Stop(); }
        if (_speech.Volume > 0 && (!_visualMode.Checked || _voiceInVisual.Checked))
        {
            if (NvdaReader.Available) await NvdaReader.ReadAsync(text, Locale, _speech.Volume);
            else if (_speech.Speak(text, Locale))
            {
                var deadline = DateTime.UtcNow.AddSeconds(120);
                while (_speech.IsSpeaking && DateTime.UtcNow < deadline && epoch == _resultSpeechEpoch && !_closing)
                    await Task.Delay(30);
            }
        }
        if (epoch != _resultSpeechEpoch || generation != Volatile.Read(ref _measurementGeneration) || _closing || IsDisposed) return;
        lock (_navigationLock)
        {
            if (inTuneMidi >= 0 && ConfirmedNavigationEnabled)
                _strikeNavigator.Arm(inTuneMidi, frequency, DateTime.UtcNow, tolerance);
            else _strikeNavigator.Reset();
        }
        _ignoreUntil = DateTime.UtcNow;
        _waitingForResultSpeech = false;
        if (speakers && _microphone is not null)
        {
            var now = DateTime.UtcNow;
            _tapNavigator.Reset();
            bool offerAdvance = inTuneMidi >= 0 && _forkTapEnabled && _activeInterval is null;
            int window = offerAdvance ? Volatile.Read(ref _doubleStrikeWindowMilliseconds) + 2200 : 0;
            Interlocked.Exchange(ref _speakerAdvanceUntil, offerAdvance ? now.AddMilliseconds(window).Ticks : 0);
            _practice.Result(now, Math.Max((int)_hybridPause.Value, (window + 999) / 1000));
            if (_hybridPause.Value == 0 && !offerAdvance) Strike();
        }
        else if (hybrid && _microphone is not null) Strike();
    }

    private void ShowLicenses()
    {
        string body = "";
        foreach (string name in new[] { "THIRD_PARTY_NOTICES.md", "NVDA-LGPL-2.1.txt" })
        {
            using var stream = typeof(TunerForm).Assembly.GetManifestResourceStream("Stroik." + name)!;
            using var reader = new StreamReader(stream); body += reader.ReadToEnd() + "\n\n";
        }
        using var dialog = new Form { Text = T("Licencje składników", "Third-party licenses"), Size = new Size(680, 540), StartPosition = FormStartPosition.CenterParent };
        var text = new TextBox { Text = body, ReadOnly = true, Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, AccessibleName = dialog.Text };
        var close = new Button { Text = T("Zamknij", "Close"), DialogResult = DialogResult.Cancel, Dock = DockStyle.Bottom, Height = 44 };
        dialog.Controls.Add(text); dialog.Controls.Add(close); dialog.CancelButton = close; dialog.ShowDialog(this);
    }

    private void UpdateMethodHelp()
    {
        _methodHelp.Text = _activeMethod switch
        {
            TuningMethod.TuningFork => T("Kamerton: wzorzec do strojenia na słuch. W trybie ręcznym Alt+U powtarza dźwięk, a automat odtwarza go cyklicznie. Pole dwóch stuknięć samodzielnie włącza i wyłącza nasłuch mikrofonu.", "Tuning fork: a reference for tuning by ear. In manual mode Alt+U repeats the note; automatic mode repeats it at intervals. The double-strike checkbox starts and stops microphone listening."),
            TuningMethod.Electronic => T("Stroik elektroniczny: pomiar mikrofonem bez wzorca. Graj jedną nutę i pozwól jej ucichnąć; wynik podaje kierunek i odchyłkę. Przydatny do samodzielnego strojenia i kontroli wysokości.", "Electronic tuner: microphone measurement without a reference tone. Play one note and let it stop; the result gives direction and deviation. Useful for independent tuning and pitch checks."),
            TuningMethod.HybridSpeakers => T("Hybryda z głośnikami: nauka strojenia na słuch bez słuchawek. Kamerton i mikrofon działają na przemian. Po wyniku program czeka na zakończenie mowy i wybraną przerwę. Najpierw wysłuchaj wskazówek.", "Speaker hybrid: learn tuning by ear without headphones. The reference and microphone alternate. After a result, the app waits for speech and the chosen pause. Listen to guidance first."),
            _ => T("Hybryda ze słuchawkami: słyszysz wzorzec, a mikrofon jednocześnie mierzy instrument. Opcjonalny odsłuch pomaga słyszeć instrument w słuchawkach. Załóż słuchawki przed jego włączeniem, aby uniknąć sprzężenia.", "Headphone hybrid: hear the reference while the microphone measures the instrument. Optional monitoring helps you hear the instrument in headphones. Put headphones on before enabling it to prevent feedback.")
        };
    }

    private string UkuleleGuidance()
    {
        string layout = _ukuleleKind == UkuleleTuning.Standard
            ? T("Ukulele standardowe: od podłogi A–E–C–G. Dolne prawe pokrętło to A, a górne prawe to G.",
                "Standard ukulele: floor to ceiling A–E–C–G. The lower right peg is A and the upper right peg is G.")
            : T("Ukulele z zamienionymi G i A: od podłogi G–E–C–A. Dolne prawe pokrętło to G, a górne prawe to A.",
                "Ukulele with G and A swapped: floor to ceiling G–E–C–A. The lower right peg is G and the upper right peg is A.");
        return layout + " " + T(
            "Trzymaj pudło po prawej, a główkę po lewej. Dolne lewe pokrętło to E, górne lewe to C. Na pokazanym ukulele, patrząc na pokrętło od zewnątrz, aby podwyższyć dźwięk, kręć dolnymi zgodnie z ruchem wskazówek zegara, a górnymi przeciwnie. Aby obniżyć dźwięk, odwróć kierunek. Sprawdź reakcję struny po małym ruchu. Graj jedną pustą strunę naraz.",
            "Hold the body to the right and the headstock to the left. The lower left peg is E and the upper left peg is C. On the ukulele shown, looking at each knob from the outside, turn the lower knobs clockwise and the upper knobs counterclockwise to raise pitch. Reverse the direction to lower the pitch. Check what the string does after a small turn. Play one open string at a time.");
    }

    private async void ReadGuidanceBeforeFork()
    {
        int epoch = ++_guidanceEpoch;
        string text = _methodHelp.Text + "\n\n" + _beginnerHint.Text;
        if (_instrumentKind == InstrumentKind.Piano) text += "\n\n" + _concertHelp.Text;
        // Native focus events reach the reader after the button handler returns.
        // Let them settle before submitting guidance, then wait for actual completion.
        await Task.Delay(300);
        if (epoch != _guidanceEpoch || _closing || IsDisposed || _microphone is null) return;
        bool finished = _speech.Volume == 0;
        if (!finished && NvdaReader.Available) finished = await NvdaReader.ReadAsync(text, Locale, _speech.Volume);
        else if (!finished && !ScreenReaderDetector.IsActive() && _speech.Speak(text, Locale))
        {
            var deadline = DateTime.UtcNow.AddSeconds(120);
            while (_speech.IsSpeaking && DateTime.UtcNow < deadline && epoch == _guidanceEpoch && !_closing) await Task.Delay(100);
            finished = !_speech.IsSpeaking;
        }
        if (epoch != _guidanceEpoch || _closing || IsDisposed || _microphone is null) return;
        if (!finished)
        {
            // Readers without a completion API keep the reference silent until the user is ready.
            using var dialog = new Form { Text = T("Wskazówki przed strojeniem", "Guidance before tuning"), Size = new Size(660, 440), StartPosition = FormStartPosition.CenterParent };
            var body = new GuidanceTextBox { Dock = DockStyle.Fill, Text = text, AccessibleName = dialog.Text };
            var start = new Button { Text = T("Rozpocznij po wysłuchaniu wskazówek", "Start after listening to guidance"), Dock = DockStyle.Bottom, Height = 60, DialogResult = DialogResult.OK };
            dialog.Controls.Add(body); dialog.Controls.Add(start); dialog.AcceptButton = start;
            if (dialog.ShowDialog(this) != DialogResult.OK) { StopMicrophone(false); return; }
        }
        if (epoch != _guidanceEpoch || _microphone is null) return;
        _waitingForGuidance = false; Strike();
    }
}

internal sealed class GuidanceTextBox : TextBox
{
    internal GuidanceTextBox()
    {
        ReadOnly = true;
        Multiline = true;
        ScrollBars = ScrollBars.Vertical;
    }

    protected override void OnGotFocus(EventArgs e)
    {
        // WinForms selects all text on the first keyboard focus after Text is set.
        // Keep the native caret or a selection the reader deliberately made.
        if (SelectionLength == 0) Select(SelectionStart, 0);
        base.OnGotFocus(e);
    }
}
