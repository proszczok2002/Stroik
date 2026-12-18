namespace Stroik;

internal sealed partial class TunerForm
{
    private readonly Label _pianoKeysTitle = MakeLabel(), _customOrderTitle = MakeLabel(), _customNotesTitle = MakeLabel();
    private readonly ComboBox _pianoKeys = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly EditableNumber _customOrder = new() { Minimum = 1, Maximum = 87, Value = 10 };
    private readonly TextBox _customNotes = new() { MaxLength = 256 };
    private static readonly Consonance[] ConsonanceChoices =
        [Consonance.Off, Consonance.Fifth, Consonance.Octave, Consonance.IntervalSet, Consonance.Custom];
    private string _committedConsonanceNotes = "c4,g4";
    private bool _centeredConsonanceConfigured, _advancePairOnNextStrike;
    private IntervalTarget[] _intervalPairs = [];
    private int _intervalPairIndex;
    private volatile IntervalTarget? _activeInterval;
    private Consonance SelectedConsonance => ConsonanceChoices[Math.Max(0, _consonance.SelectedIndex)];
    private PianoOrder SelectedOrder => (PianoOrder)Math.Max(0, _pianoOrder.SelectedIndex);
    private int PianoKeys => _pianoKeys.SelectedIndex == 1 ? 85 : 88;
    private bool CenteredPlan => _instrumentKind == InstrumentKind.Piano && SelectedOrder != PianoOrder.Ascending;
    private int HighestNote => CenteredPlan ? TuningPlan.Highest(PianoKeys) : NoteCatalog.HighestMidi;

    private void PopulateOrderChoices(Preferences settings)
    {
        _pianoOrder.Items.Clear();
        _pianoOrder.Items.AddRange([T("Rosnąco od wybranego dźwięku", "Ascending from selected note"),
            T("Kwintami na boki (od środka)", "Fifths outward from the center"),
            T("Niestandardowa", "Custom")]);
        _pianoOrder.SelectedIndex = (int)settings.PianoOrder;
        _pianoKeys.Items.Clear();
        _pianoKeys.Items.AddRange([T("88 klawiszy, od A4", "88 keys, starting from A4"), T("85 klawiszy, od G4", "85 keys, starting from G4")]);
        _pianoKeys.SelectedIndex = settings.PianoKeys == 85 ? 1 : 0;
        _customOrder.Value = settings.CustomPianoInterval;
        _consonance.Items.Clear();
        _consonance.Items.AddRange([T("Wyłączone", "Off"), T("Co kwintę", "Fifth"), T("Co oktawę", "Octave"),
            T("Tercja wielka, kwarta, kwinta i oktawa", "Major third, fourth, fifth and octave"),
            T("Niestandardowe", "Custom notes")]);
        _centeredConsonanceConfigured = settings.CenteredConsonanceConfigured;
        int index = Array.IndexOf(ConsonanceChoices, settings.Consonance);
        _consonance.SelectedIndex = index < 0 ? 1 : index;
        ApplyCenteredConsonanceDefault();
        _customNotes.Text = _committedConsonanceNotes = settings.CustomConsonanceNotes;
    }

    private void BindOrderControls()
    {
        _pianoOrder.SelectedIndexChanged += (_, _) => ChangePianoPlan();
        _pianoKeys.SelectedIndexChanged += (_, _) => ChangePianoPlan();
        _customOrder.ValueChanged += (_, _) => { if (!_initializing) Persist(); };
        _consonance.SelectedIndexChanged += (_, _) =>
        {
            if (_initializing) return;
            if (CenteredPlan) _centeredConsonanceConfigured = true;
            UpdateConsonance();
            ResetResult();
            ApplyViewUI();
            RefreshForkAfterSelection();
            Persist();
        };
        _customNotes.Validated += (_, _) => CommitCustomNotes();
        _customNotes.KeyDown += (_, args) =>
        {
            if (args.KeyCode != Keys.Enter) return;
            args.SuppressKeyPress = true;
            CommitCustomNotes();
        };
    }

    private void ApplyCenteredConsonanceDefault()
    {
        if (!CenteredPlan || _centeredConsonanceConfigured || SelectedConsonance != Consonance.Off) return;
        bool wasInitializing = _initializing;
        _initializing = true;
        _consonance.SelectedIndex = Array.IndexOf(ConsonanceChoices, Consonance.Fifth);
        _initializing = wasInitializing;
    }

    private void ChangePianoPlan()
    {
        if (_initializing || _instrumentKind != InstrumentKind.Piano) return;
        ApplyCenteredConsonanceDefault();
        _planAnchorMidi = CenteredPlan ? TuningPlan.Center(PianoKeys) : NoteCatalog.LowestMidi;
        PopulateTargets(_instrumentKind, _planAnchorMidi);
        UpdateConsonance();
        UpdateGuide();
        ApplyViewUI();
        ResetResult();
        RefreshForkAfterSelection();
        Persist();
    }

    private void ApplyOrderLanguage()
    {
        _pianoKeys.AccessibleName = _pianoKeysTitle.Text = T("Liczba klawiszy fortepianu", "Number of piano keys");
        _customOrder.AccessibleName = _customOrderTitle.Text = T("Interwał w półtonach (1–87)", "Interval in semitones (1–87)");
        _customNotes.AccessibleName = _customNotesTitle.Text = T("Dźwięki współbrzmienia po przecinku, np. c4,g4", "Consonance notes separated by commas, e.g. c4,g4");
        _orderHelp.Text = T("Plan od środka zaczyna od lewej strony i uwzględnia wszystkie półtony. Kolejność nie gwarantuje bezpiecznego rozkładu naprężeń przy zmianie stroju starego pianina.",
            "The centered order starts on the left and includes every semitone. The tuning order cannot ensure safe tension distribution when changing the pitch of an old piano.");
    }

    private void CommitCustomNotes()
    {
        string notes = _customNotes.Text.Trim();
        if (_initializing || SelectedConsonance != Consonance.Custom || notes == _committedConsonanceNotes) return;
        if (!IntervalAnalysis.TryParseNotes(notes, out _))
        {
            _customNotes.Text = _committedConsonanceNotes;
            Announce(T("Wpisz co najmniej dwa różne dźwięki z oktawami, np. c4,g4.", "Enter at least two distinct notes with octave numbers, e.g. c4,g4."));
            return;
        }
        _committedConsonanceNotes = notes;
        UpdateConsonance();
        ResetResult();
        RefreshForkAfterSelection();
        Persist();
    }

    private void UpdateConsonance()
    {
        int midi = _targetMidi < 0 ? InstrumentCatalog.DefaultMidi(_instrumentKind, _ukuleleKind) : _targetMidi;
        if (SelectedConsonance == Consonance.Custom && IntervalAnalysis.TryParseNotes(_committedConsonanceNotes, out int[] notes))
        {
            _intervalPairs = notes.Skip(1).Where(note => note <= HighestNote && notes[0] <= HighestNote)
                .Select(note => new IntervalTarget(Math.Min(notes[0], note), Math.Max(notes[0], note))).ToArray();
        }
        else
        {
            _intervalPairs = SelectedConsonance switch
            {
                Consonance.Fifth => [RelativePair(midi, 7)],
                Consonance.Octave => [RelativePair(midi, 12)],
                Consonance.IntervalSet => [RelativePair(midi, 4), RelativePair(midi, 5), RelativePair(midi, 7), RelativePair(midi, 12)],
                _ => []
            };
        }
        _advancePairOnNextStrike = false;
        _intervalPairIndex = 0;
        _activeInterval = _intervalPairs.FirstOrDefault();
        _meter.Visible = _visualMode.Checked && _activeMethod != TuningMethod.TuningFork && _activeInterval is null;
        UpdateIntervalHelp();
    }

    private IntervalTarget RelativePair(int midi, int semitones)
    {
        if (!CenteredPlan && SelectedConsonance != Consonance.IntervalSet) return new(midi, midi + semitones);
        int other = CenteredPlan && midi > _planAnchorMidi ? midi - semitones : midi + semitones;
        if (other < NoteCatalog.LowestMidi || other > HighestNote) other = 2 * midi - other;
        return new(Math.Min(midi, other), Math.Max(midi, other));
    }

    private void AdvanceInterval()
    {
        if (_intervalPairs.Length < 2) return;
        _intervalPairIndex = (_intervalPairIndex + 1) % _intervalPairs.Length;
        _activeInterval = _intervalPairs[_intervalPairIndex];
        UpdateIntervalHelp();
    }
}
