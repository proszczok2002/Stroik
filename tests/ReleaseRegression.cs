using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Stroik;

internal static class ReleaseRegression
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
    private static T Field<T>(TunerForm form, string name) => (T)typeof(TunerForm).GetField(name, Hidden)!.GetValue(form)!;
    private static object? Call(TunerForm form, string method, params object[] args) => typeof(TunerForm).GetMethod(method, Hidden)!.Invoke(form, args);

    internal static void ForkConfiguration(TunerForm form)
    {
        var saved = (Preferences)Call(form, "ReadSettings")!;
        try
        {
            foreach (bool automatic in new[] {false, true})
            foreach (int midi in new[] {60, 67})
            {
                Call(form, "ApplySettings", new Preferences {Method = TuningMethod.TuningFork, TargetMidi = midi,
                    AutoStrike = automatic, AutomaticUpdates = false, Consonance = Consonance.Off});
                Call(form, "Strike");
                Field<ComboBox>(form, "_consonance").SelectedIndex = (int)Consonance.Fifth;
                CheckPair(midi, Consonance.Fifth, 440);
                Field<ComboBox>(form, "_consonance").SelectedIndex = (int)Consonance.Octave;
                CheckPair(midi, Consonance.Octave, 440);
                Field<EditableNumber>(form, "_concertA").Value = 435;
                CheckPair(midi, Consonance.Octave, 435);
                // Direct list and octave changes must work without arrow/Next handlers.
                Call(form, "SelectTarget", midi + 2);
                CheckPair(midi + 2, Consonance.Octave, 435);
                Field<ComboBox>(form, "_octave").SelectedIndex++;
                CheckPair(midi + 14, Consonance.Octave, 435);
                Field<ComboBox>(form, "_consonance").SelectedIndex = (int)Consonance.Off;
                using var single = TuningFork.BuildWave(PitchDetector.NoteFromMidi(midi + 14, 435).Frequency, lowerTone: ForkCalibration.Effective(null, midi + 14));
                var actual = (MemoryStream)typeof(TuningFork).GetField("_wave", Hidden)!.GetValue(Field<TuningFork>(form, "_fork"))!;
                if (!actual.ToArray().SequenceEqual(single.ToArray())) throw new Exception("Off left the previous interval playing.");
            }

            Call(form, "ApplySettings", new Preferences { Method = TuningMethod.TuningFork, AutomaticUpdates = false });
            Field<ComboBox>(form, "_pianoOrder").SelectedIndex = (int)PianoOrder.CenteredFifths;
            if (Field<int>(form, "_targetMidi") != 69) throw new Exception("88-key piano should start at A4.");
            CheckPitches(69, 76, 440);
            Field<ComboBox>(form, "_pianoKeys").SelectedIndex = 1;
            if (Field<int>(form, "_targetMidi") != 67 || Field<ComboBox>(form, "_target").Items.Count != 86)
                throw new Exception("85-key piano should start at G4 and list only A0–A7.");
            CheckPitches(67, 74, 440);
            Call(form, "SelectTarget", 105);
            CheckPitches(98, 105, 440);
            Field<ComboBox>(form, "_consonance").SelectedIndex = 3;
            CheckPitches(101, 105, 440);
            Call(form, "Strike");
            CheckPitches(100, 105, 440);
            Call(form, "Strike");
            CheckPitches(98, 105, 440);
            Call(form, "Strike");
            CheckPitches(93, 105, 440);

            Field<ComboBox>(form, "_consonance").SelectedIndex = 4;
            Field<TextBox>(form, "_customNotes").Text = "c4,g4,c5";
            Call(form, "CommitCustomNotes");
            CheckPitches(60, 67, 440);
            Call(form, "Strike");
            CheckPitches(60, 72, 440);

            void CheckPair(int midi, Consonance kind, double reference) =>
                CheckPitches(midi, midi + IntervalAnalysis.Semitones(kind), reference);

            void CheckPitches(int lowerMidi, int upperMidi, double reference)
            {
                var wave = (MemoryStream?)typeof(TuningFork).GetField("_wave", Hidden)!.GetValue(Field<TuningFork>(form, "_fork"));
                if (wave is null) throw new Exception("Fork configuration was not played.");
                var samples = new short[65536];
                Buffer.BlockCopy(wave.ToArray(), 44, samples, 0, samples.Length * 2);
                double lower = PitchDetector.NoteFromMidi(lowerMidi, reference).Frequency;
                double upper = PitchDetector.NoteFromMidi(upperMidi, reference).Frequency;
                var measured = IntervalAnalysis.Together(samples, 44100, lower, upperMidi - lowerMidi);
                if (measured is null || Math.Abs(measured.Value.Lower - lower) > 0.15 || Math.Abs(measured.Value.Upper - upper) > 0.15)
                    throw new Exception($"Changing consonance/reference left stale audio: MIDI {lowerMidi}/{upperMidi}, A={reference}; expected simultaneous {lower:F3} and {upper:F3} Hz.");
            }
        }
        finally { Call(form, "ApplySettings", saved); }
        Console.WriteLine("Fork consonance/reference, 85/88-key centers and preset/custom interval playback PCM: OK");
    }

    internal static void Navigation(TunerForm form)
    {
        var saved = (Preferences)Call(form, "ReadSettings")!;
        var target = Field<ComboBox>(form, "_target");
        try
        {
            RequestedFixes(form);
            foreach (bool english in new[] {false, true})
            foreach (bool automatic in new[] {false, true})
            foreach (bool open in new[] {false, true})
            {
                Call(form, "ApplySettings", new Preferences {Method = TuningMethod.TuningFork, Instrument = InstrumentKind.Piano,
                    TargetMidi = 60, PlanAnchorMidi = 60, PianoOrder = PianoOrder.Ascending, English = english,
                    AutoStrike = automatic, AutomaticUpdates = false});
                target.Focus();
                target.DroppedDown = open;
                var info = new ComboInfo { Size = Marshal.SizeOf<ComboInfo>() };
                if (!GetComboBoxInfo(target.Handle, ref info)) throw new Exception("Cannot inspect native note list.");
                IntPtr window = open ? info.List : target.Handle;
                foreach (int expected in new[] {62,64,65,67,69,71,72}) Key(Keys.Down, expected);
                foreach (int expected in new[] {71,69,67,65,64,62,60}) Key(Keys.Up, expected);
                Key(Keys.Right, 61); Key(Keys.Right, 63); Key(Keys.Left, 61); Key(Keys.Up, 60);
                Key(Keys.Up, 48, Keys.Control);
                Key(Keys.Down, 60, Keys.Control);
                Key(Keys.I, 61); Key(Keys.S, 63); Key(Keys.S, 61, Keys.Shift); Key(Keys.I, 56, Keys.Shift);
                Key(Keys.Down, 57); Key(Keys.Down, 59); Key(Keys.Down, 60);
                target.DroppedDown = false;
                // The explicit ascending plan includes every chromatic note; arrows choose white keys separately.
                for (int expected = 61; expected <= 72; expected++)
                {
                    object?[] args = [Message.Create(target.Handle, 0x100, (IntPtr)Keys.N, IntPtr.Zero), Keys.Alt | Keys.N];
                    if (!(bool)typeof(TunerForm).GetMethod("ProcessCmdKey", Hidden)!.Invoke(form, args)!) throw new Exception("Alt+N not handled.");
                    CheckTone(expected);
                }

                void Key(Keys key, int expected, Keys modifiers = Keys.None)
                {
                    if (target.DroppedDown != open) throw new Exception($"Dropdown state changed before {modifiers}+{key} (expected open={open}).");
                    var message = Message.Create(window, 0x100, (IntPtr)key, IntPtr.Zero);
                    if (!Field<NoteKeyFilter>(form, "_noteKeyFilter").FilterKey(ref message, modifiers)) throw new Exception($"Native key {modifiers}+{key} was not handled (open={open}).");
                    if (target.DroppedDown != open) throw new Exception($"Key {modifiers}+{key} changed dropdown state (expected open={open}).");
                    CheckTone(expected);
                    if (target.AccessibilityObject.Value != KeyboardGuide.Describe(expected, english)
                        || !string.IsNullOrEmpty(target.AccessibleDescription)) throw new Exception("Selected note must be the single accessible value.");
                }
                void CheckTone(int expected)
                {
                    if (Field<int>(form, "_targetMidi") != expected) throw new Exception($"Wrong fork target; expected MIDI {expected}.");
                    var wave = (MemoryStream?)typeof(TuningFork).GetField("_wave", Hidden)!.GetValue(Field<TuningFork>(form, "_fork"));
                    if (wave is null) throw new Exception("New target was not played.");
                    byte[] bytes = wave.ToArray();
                    var samples = new short[8192];
                    Buffer.BlockCopy(bytes, 44 + 4096 * 2, samples, 0, samples.Length * 2);
                    var measured = PitchDetector.Estimate(samples, 44100);
                    double hz = PitchDetector.NoteFromMidi(expected, 440).Frequency;
                    if (measured is null || Math.Abs(measured.Value.Frequency - hz) > 0.6)
                        throw new Exception($"Selected MIDI {expected}, synthesized {measured?.Frequency} Hz instead of {hz} Hz.");
                }
            }
            foreach (bool english in new[] {false, true})
            foreach (TunerView view in new[] {TunerView.Classic, TunerView.Beginner})
            {
                Call(form, "ApplySettings", new Preferences { Instrument = InstrumentKind.Piano,
                    TargetMidi = 60, English = english, View = view, AutomaticUpdates = false });
                if (target.SelectedItem!.ToString()!.Contains(KeyboardGuide.Position(60, english)) != (view == TunerView.Beginner))
                    throw new Exception("Piano description visibility does not match the view.");
                Call(form, "SelectTarget", 61);
                Call(form, "AnnounceTarget");
                string expected = view == TunerView.Beginner ? KeyboardGuide.Describe(61, english) : NoteCatalog.Spoken(61, english);
                if (target.AccessibilityObject.Value != expected || !string.IsNullOrEmpty(target.AccessibleDescription))
                    throw new Exception("Wrong classic/beginner target announcement.");
            }
            foreach (Consonance kind in new[] {Consonance.Fifth, Consonance.Octave})
            {
                Call(form, "ApplySettings", new Preferences {Method = TuningMethod.TuningFork, Consonance = kind,
                    TargetMidi = 108, AutoStrike = true, AutomaticUpdates = false});
                Call(form, "Strike");
                if (Field<System.Windows.Forms.Timer>(form, "_strikeTimer").Enabled || Field<bool>(form, "_automaticStrikesRunning"))
                    throw new Exception("Invalid interval left automatic strikes running.");
                if (typeof(TuningFork).GetField("_wave", Hidden)!.GetValue(Field<TuningFork>(form, "_fork")) is not null)
                    throw new Exception("Invalid upper note played stale fork audio.");
                int last = IntervalAnalysis.HighestTarget(kind);
                Call(form, "SelectTarget", last);
                Call(form, "AdvanceTarget", last);
                if (Field<int>(form, "_targetMidi") != last) throw new Exception("Interval plan crossed instrument boundary.");
            }
            var unrelated = Message.Create(Field<ComboBox>(form, "_method").Handle, 0x100, (IntPtr)Keys.Down, IntPtr.Zero);
            if (Application.FilterMessage(ref unrelated)) throw new Exception("Note navigation intercepted another control.");
            foreach ((int midi, Keys arrow) in new[] { (22, Keys.Up), (107, Keys.Down) })
            {
                var modified = Message.Create(target.Handle, 0x100, (IntPtr)arrow, IntPtr.Zero);
                Call(form, "SelectTarget", midi);
                if (!Field<NoteKeyFilter>(form, "_noteKeyFilter").FilterKey(ref modified, Keys.Control)
                    || Field<int>(form, "_targetMidi") != midi)
                    throw new Exception("Octave shortcut changed the pitch class at the range limit.");
            }
        }
        finally { target.DroppedDown = false; Call(form, "ApplySettings", saved); }
        Console.WriteLine("Native note-list arrows, PL/EN, open/closed, manual/automatic fork, ascending wave frequencies and interval bounds: OK");
    }

    private static void RequestedFixes(TunerForm form)
    {
        foreach (bool english in new[] {false, true})
        foreach (InstrumentKind instrument in Enum.GetValues<InstrumentKind>())
        {
            Call(form, "ApplySettings", new Preferences {English=english, Instrument=instrument, View=TunerView.Classic, AutomaticUpdates=false, VisualMode=true, VoiceInVisualMode=false});
            foreach (string name in new[] {"_beginnerHint","_playingHelp","_concertHelp","_orderHelp","_noteHelp","_forkHelp","_strikeHelp","_octave","_previous","_next"})
                if (Field<Control>(form,name).Visible) throw new Exception("Classic view exposes guidance: "+name);
            if(Field<KeyboardDiagram>(form,"_keyboard").Visible==InstrumentCatalog.HasStrings(instrument)
                || Field<StringDiagram>(form,"_stringDiagram").Visible!=InstrumentCatalog.HasStrings(instrument))
                throw new Exception("Visual diagram does not match the selected instrument.");
            if (Field<Label>(form,"_concertTitle").Text.Contains("440")) throw new Exception("Classic reference still says standard 440.");
            foreach (TuningMethod method in new[] {TuningMethod.HybridSpeakers,TuningMethod.HybridHeadphones})
            {
                Field<ComboBox>(form,"_method").SelectedIndex=(int)method;
                foreach (string name in new[] {"_strike","_autoStrike","_interval","_doubleStrike"})
                    if(Field<Control>(form,name).Visible) throw new Exception("Hybrid exposes fork/electronic control: "+name);
            }
            foreach(object item in Field<ComboBox>(form,"_method").Items)
                if(item.ToString()!.Contains('?')) throw new Exception("Corrupt hybrid label.");
        }
        Call(form,"ApplySettings",new Preferences {View=TunerView.Beginner,VisualMode=false,AutomaticUpdates=false});
        if (!Field<Button>(form,"_previous").Visible || !Field<Button>(form,"_next").Visible
            || !Field<Button>(form,"_previous").AccessibleName!.Contains("Ctrl+Shift+N")
            || !Field<Button>(form,"_next").AccessibleName!.Contains("Alt+N"))
            throw new Exception("Beginner navigation buttons or their shortcuts are missing.");
        CheckStringDiagrams();
        Call(form,"ApplySettings",new Preferences {TargetMidi=60, PlanAnchorMidi=60, AutomaticUpdates=false, VisualMode=true, VoiceInVisualMode=false});
        foreach(Keys modifier in new[] {Keys.Alt,Keys.Control})
        {
            object?[] args=[Message.Create(form.Handle,0x100,(IntPtr)Keys.N,IntPtr.Zero),modifier|Keys.N];
            typeof(TunerForm).GetMethod("ProcessCmdKey",Hidden)!.Invoke(form,args);
            args[1]=modifier|Keys.Shift|Keys.N;
            if(!(bool)typeof(TunerForm).GetMethod("ProcessCmdKey",Hidden)!.Invoke(form,args)! || Field<int>(form,"_targetMidi")!=60)
                throw new Exception("Shift+Next did not go backwards.");
        }
        var edit=Field<EditableNumber>(form,"_concertA");
        TextBox input=edit;
        input.Focus(); input.SelectAll();
        string typed="";
        foreach(char key in "435") {
            SendCharacter(input.Handle,0x0102,(IntPtr)key,IntPtr.Zero);
            typed+=key;
            if(input.Text!=typed) throw new Exception("Numeric typing changes partial input: "+input.Text+" expected "+typed);
        }
        edit.Text="435";
        form.ValidateChildren();
        if(edit.Value!=435) throw new Exception("Cannot type reference frequency.");
        edit.Text="440"; form.ValidateChildren();
        foreach(string value in new[]{"435,5","435.5"}) {
            edit.Text=value; form.ValidateChildren();
            if(edit.Value!=435.5M) throw new Exception("Decimal separator entry failed: "+value);
        }
        var keyboard=Field<KeyboardDiagram>(form,"_keyboard");
        keyboard.SetReading(20,5);
        if(keyboard.Highlight!=System.Drawing.Color.Firebrick) throw new Exception("Detuned key is not red.");
        keyboard.SetReading(0,5);
        if(keyboard.Highlight!=System.Drawing.Color.ForestGreen) throw new Exception("Tuned key is not green.");
        foreach(bool english in new[]{false,true})
        foreach(bool forkTap in new[]{false,true}) {
        Call(form,"ApplySettings",new Preferences {English=english,Method=TuningMethod.HybridSpeakers,TargetMidi=69,AutomaticUpdates=false,DoubleStrikeAdvance=true,ForkTapAdvance=forkTap,VisualMode=true,VoiceInVisualMode=false});
        DateTime origin=DateTime.UtcNow;
        for(int cycle=0;cycle<5;cycle++) {
            DateTime at=origin.AddSeconds(cycle*12+4);
            Field<PracticeCycle>(form,"_practice").Fork(at.AddSeconds(-4));
            typeof(TunerForm).GetField("_acceptAudio",Hidden)!.SetValue(form,false);
            double hz=440+cycle*2;
            for(int frame=0;frame<8;frame++) {
                short[] samples=new short[4096];
                for(int i=0;i<samples.Length;i++) samples[i]=(short)(6000*Math.Sin(2*Math.PI*hz*(i+frame*4096)/48000));
                Call(form,"ProcessFrameAt",samples,at.AddMilliseconds(frame*86));
            }
            for(int frame=8;frame<16;frame++) Call(form,"ProcessFrameAt",new short[4096],at.AddMilliseconds(frame*86));
            Application.DoEvents();
            if(!Field<bool>(form,"_hasResult") || Math.Abs(Field<double>(form,"_lastMeasured")-hz)>.7 || Field<int>(form,"_targetMidi")!=69 ||
               (cycle%2==1 && !Field<TextBox>(form,"_result").Text.Contains(english ? "too high" : "za wysoko")))
                throw new Exception("Hybrid lost a consecutive result or advanced while detuned: "+cycle);
        }
        }
        Console.WriteLine("Classic guidance, hybrid controls, UTF-8 labels, reverse shortcuts, numeric entry and key colors: OK");
    }

    private static void CheckStringDiagrams()
    {
        using var diagram = new StringDiagram { Size = new(490, 178) };
        using var bitmap = new System.Drawing.Bitmap(diagram.Width, diagram.Height);
        foreach (InstrumentKind instrument in Enum.GetValues<InstrumentKind>().Where(InstrumentCatalog.HasStrings))
        foreach (UkuleleTuning tuning in Enum.GetValues<UkuleleTuning>())
        {
            IReadOnlyList<OpenString> strings = InstrumentCatalog.Strings(instrument, tuning);
            for (int i = 0; i < strings.Count; i++)
            {
                var peg = StringDiagram.PegPosition(instrument, i, strings.Count);
                if (instrument == InstrumentKind.Ukulele &&
                    (peg.X != (i is 0 or 3 ? 136 : 74) || peg.Y != (i < 2 ? 43 : 109) ||
                    StringDiagram.UkuleleTurnClockwise(strings[i].Number, true) != (i >= 2) ||
                    StringDiagram.UkuleleTurnClockwise(strings[i].Number, false) != (i < 2)))
                    throw new Exception("Ukulele peg does not match the physical string layout.");
                diagram.Configure(instrument, tuning, strings[i].Midi, "pl");
                foreach ((double? cents, System.Drawing.Color color) in new[]
                {
                    ((double?)null, System.Drawing.Color.DeepSkyBlue),
                    ((double?)0, System.Drawing.Color.ForestGreen),
                    ((double?)-10, System.Drawing.Color.Firebrick),
                    ((double?)10, System.Drawing.Color.Firebrick)
                })
                {
                    diagram.SetReading(strings[i].Midi, cents, 5);
                    diagram.DrawToBitmap(bitmap, new System.Drawing.Rectangle(System.Drawing.Point.Empty, bitmap.Size));
                    int stringY = (int)(76 + (i - (strings.Count - 1) / 2f) * 6);
                    if (bitmap.GetPixel((int)peg.X, (int)peg.Y).ToArgb() != color.ToArgb()
                        || bitmap.GetPixel(247, stringY).ToArgb() != color.ToArgb())
                        throw new Exception($"A rendered peg or string was not highlighted: {instrument}, {tuning}, {strings[i]}.");
                }
            }
        }
    }
    [DllImport("user32.dll", EntryPoint="SendMessageW")]
    private static extern IntPtr SendCharacter(IntPtr window,uint message,IntPtr key,IntPtr data);

    internal static async Task UpdateFiles()
    {
        string root = Path.Combine(Environment.CurrentDirectory, "dist", "verify-updater", "file-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        string current = Path.Combine(root, "Stroik.exe"), stage = current + ".new-test";
        foreach (bool fail in new[] {false, true})
        {
            string backup = current + ".old-" + Guid.NewGuid().ToString("N");
            File.WriteAllText(current, "previous EXE"); File.WriteAllText(stage, "new EXE");
            try { UpdateInstaller.ReplaceFiles(stage, current, backup, () => { if (fail) throw new IOException("Simulated startup failure"); }); }
            catch (IOException) when (fail) { }
            if (File.ReadAllText(current) != (fail ? "previous EXE" : "new EXE")) throw new Exception("EXE replacement/rollback failed.");
            if (!fail && File.ReadAllText(backup) != "previous EXE") throw new Exception("Previous EXE not retained until startup.");
        }
        File.WriteAllText(stage, "new after lock");
        var held = new FileStream(current, FileMode.Open, FileAccess.Read, FileShare.Read);
        var release = Task.Run(async () => { await Task.Delay(750); held.Dispose(); });
        UpdateInstaller.ReplaceFiles(stage, current, current + ".old-" + Guid.NewGuid().ToString("N"), () => {});
        await release;
        if (File.ReadAllText(current) != "new after lock") throw new Exception("Temporary sharing lock was not retried.");
        try { UpdateInstaller.ReplaceFiles(stage, current, Path.Combine(root, "Other.exe"), () => {}); throw new Exception("Unsafe backup path accepted."); }
        catch (InvalidDataException) { }
        using var input = new MemoryStream(new byte[190000]); using var output = new MemoryStream();
        if (await Updater.CopyWithDeadlineAsync(input, output) != input.Length || output.Length != input.Length) throw new Exception("Truncated streamed copy.");
        using var stalled = new StalledStream();
        try { await Updater.CopyWithDeadlineAsync(stalled, output, TimeSpan.FromMilliseconds(60)); throw new Exception("Stalled download never timed out."); }
        catch (OperationCanceledException) { }
        Console.WriteLine("Updater replacement, startup rollback, sharing-lock retry and stalled download deadline: OK");
    }

    [StructLayout(LayoutKind.Sequential)] private struct ComboInfo
    { public int Size; public System.Drawing.Rectangle ItemRectangle, ButtonRectangle; public int ButtonState; public IntPtr Combo, Item, List; }
    [DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool GetComboBoxInfo(IntPtr window, ref ComboInfo info);

    private sealed class StalledStream : Stream
    {
        public override bool CanRead => true; public override bool CanSeek => false; public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException(); public override long Position {get => 0; set => throw new NotSupportedException();}
        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        { await Task.Delay(Timeout.Infinite, cancellationToken); return 0; }
        public override int Read(byte[] buffer,int offset,int count) => throw new NotSupportedException();
        public override long Seek(long offset,SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer,int offset,int count) => throw new NotSupportedException();
        public override void Flush() { }
    }
}
