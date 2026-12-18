using System.Globalization;

namespace Stroik;

internal sealed partial class TunerForm
{
    private void ConfigureUpdateTimer()
    {
        _updateTimer.Stop();
        _updateTimer.Interval = (int)_updateMinutes.Value * 60000;
        _updateMinutes.Enabled = _automaticUpdates.Checked;
        if (!_initializing && Visible && !_closing && _automaticUpdates.Checked) _updateTimer.Start();
    }
    private void UpdateIntervalHelp()
    {
        _forkHelp.AccessibleDescription = T("W trybie hybrydowym głośnikowym po wzorcu czekaj na jego wybrzmienie. Odsłuch mikrofonu włączaj tylko w słuchawkach. Przy nasłuchiwaniu dwóch stuków automatyczny kamerton ma co najmniej 6,5 sekundy odstępu. Stuki mogą też wykryć dwa przypadkowe hałasy.", "In speaker hybrid mode, wait for the reference to decay. Enable microphone monitoring only with headphones. When listening for two taps, automatic fork strikes are at least 6.5 seconds apart. Two accidental noises can also trigger navigation.");
        if (_activeInterval is not IntervalTarget pair)
        {
            _consonanceHelp.Text = SelectedConsonance == Consonance.Custom
                ? T("Wpisz dźwięki mieszczące się w zakresie klawiatury.", "Enter notes within the keyboard range.") : "";
            _consonance.AccessibleDescription = _consonanceHelp.Text;
            return;
        }
        int lower = pair.Lower, upper = pair.Upper;
        _consonanceHelp.Text = upper > HighestNote
            ? T("Górny dźwięk poza zakresem — wybierz niższy dźwięk docelowy.", "Upper note is out of range — choose a lower target.")
            : Tf($"Od dołu: {NoteCatalog.Label(lower, Locale)} i {NoteCatalog.Label(upper, Locale)}. ", $"Bottom up: {NoteCatalog.Label(lower, Locale)} and {NoteCatalog.Label(upper, Locale)}. ") +
              (_together ? T("Zagraj razem przez około 2 sekundy. Wynik eksperymentalny: harmoniczna może udawać drugi dźwięk. Sprawdź także osobno.", "Play together for about 2 seconds. Experimental: a harmonic can mimic a second note. Also check separately.")
              : T("Zagraj dolny dźwięk, wycisz, potem górny i wycisz. Dudnienia są szacowane dla idealnych harmonicznych; pianino może wymagać rozciągnięcia oktaw.", "Play lower, mute, then upper and mute. Beats are estimated for ideal harmonics; a piano may need stretched octaves."));
        if (_activeMethod == TuningMethod.TuningFork && upper <= HighestNote)
            _consonanceHelp.Text = Tf($"Kamerton zagra razem: {NoteCatalog.Label(lower, Locale)} i {NoteCatalog.Label(upper, Locale)}.", $"The fork plays together: {NoteCatalog.Label(lower, Locale)} and {NoteCatalog.Label(upper, Locale)}.");
        _consonance.AccessibleDescription = _consonanceHelp.Text;
    }
    private void ReceiveIntervalNote(double frequency)
    {
        if (_activeInterval is not IntervalTarget pair) return;
        int wanted = _lowerIntervalFrequency is null ? pair.Lower : pair.Upper;
        if (pair.Upper > HighestNote) { Announce(T("Wybierz niższy cel.", "Choose a lower target.")); return; }
        double expected = TargetFrequency(wanted, _reference);
        if (Math.Abs(1200 * Math.Log2(frequency / expected)) > 90)
        {
            ReadResult(Tf($"Nie ten dźwięk. Zagraj {NoteCatalog.Label(wanted, Locale)}.", $"Wrong note. Play {NoteCatalog.Label(wanted, Locale)}."));
            _ignoreUntil = DateTime.UtcNow.AddMilliseconds(1500); return;
        }
        if (_lowerIntervalFrequency is null)
        {
            _lowerIntervalFrequency = frequency;
            _ignoreUntil = DateTime.UtcNow.AddMilliseconds(1500);
            _result.Text = T("Dolny zapisany. Zagraj górny dźwięk i wycisz.", "Lower note stored. Play the upper note and mute.");
            ReadResult(_result.Text);
        }
        else
        {
            double lower = _lowerIntervalFrequency.Value;
            _lowerIntervalFrequency = null;
            ShowInterval(IntervalAnalysis.Compare(lower, frequency, pair.Semitones), false);
        }
    }
    private void ProcessIntervalTogether(short[] samples, DateTime now, int generation, IntervalTarget pair)
    {
        if (PitchDetector.Rms(samples) < _minimumRms) { _pairCount = 0; return; }
        int count = Math.Min(samples.Length, _pairWindow.Length - _pairCount);
        Array.Copy(samples, 0, _pairWindow, _pairCount, count); _pairCount += count;
        if (_pairCount < _pairWindow.Length) return;
        _pairCount = 0;
        if (now - _lastPairAt < TimeSpan.FromSeconds(2)) return;
        _lastPairAt = now;
        double correction = _correctionFactor;
        var reading = pair.Upper <= NoteCatalog.HighestMidi
            ? IntervalAnalysis.Together(_pairWindow, _microphone?.SampleRate ?? 48000,
                TargetFrequency(pair.Lower, _reference) / correction, TargetFrequency(pair.Upper, _reference) / correction,
                pair.Semitones) : null;
        try
        {
            BeginInvoke((Action)(() =>
            {
                if (generation != Volatile.Read(ref _measurementGeneration) || _closing) return;
                if (reading is IntervalReading measured) ShowInterval(IntervalAnalysis.Compare(measured.Lower * correction, measured.Upper * correction, pair.Semitones), true);
                else { _result.Text = T("Brak dwóch wyraźnych składowych. Spróbuj pomiaru osobno.", "Two clear components not found. Try separate measurement."); ReadResult(_result.Text); }
            }));
        }
        catch (InvalidOperationException) { }
    }
    private void ShowInterval(IntervalReading reading, bool experimental)
    {
        string prefix = experimental ? T("Eksperymentalny pomiar składowych. ", "Experimental component measurement. ") : "";
        var culture = UiLanguages.Culture(Locale);
        string cents = reading.Cents.ToString("+0.0;-0.0;0.0", culture), beats = reading.Beats.ToString("0.00", culture);
        _result.Text = prefix + (double.IsFinite(reading.Beats)
            ? Tf($"Odchyłka od stroju równomiernego: {cents} centów. Szacowane dudnienia: {beats} na sekundę.", $"Deviation from equal temperament: {cents} cents. Estimated beats: {beats} per second.")
            : Tf($"Odchyłka od stroju równomiernego: {cents} centów.", $"Deviation from equal temperament: {cents} cents."));
        _details.Text = $"{reading.Lower.ToString("0.00", culture)} Hz / {reading.Upper.ToString("0.00", culture)} Hz";
        if (_intervalPairs.Length > 1)
        {
            AdvanceInterval();
            Interlocked.Increment(ref _measurementGeneration);
            if (_activeInterval is IntervalTarget next)
                _result.Text += Tf($" Następna para: {NoteCatalog.Label(next.Lower, Locale)} i {NoteCatalog.Label(next.Upper, Locale)}.",
                    $" Next pair: {NoteCatalog.Label(next.Lower, Locale)} and {NoteCatalog.Label(next.Upper, Locale)}.");
        }
        _lastAnnouncement = _result.Text; _repeat.Enabled = true;
        _ignoreUntil = DateTime.UtcNow.AddSeconds(4);
        ReadResult(_result.Text);
    }
}
