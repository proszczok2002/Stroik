using Stroik;
using System.Net;

// An isolated apphost renamed Stroik.exe can exercise the real helper handshake,
// replacement and restart without replacing the owner's working installation.
if (args.Length == 2 && args[0] == "--replacement-probe")
{
    await Updater.LaunchReplacementAsync(args[1]);
    Console.WriteLine("Helper ready; probe client exits normally.");
    return;
}
if(args.Contains("--speech-probe")) {
    Exception? failure=null;
    var thread=new Thread(()=>{
        try {
            using var speech=new SpeechOutput();
            if(!speech.Speak("Stroik. Próba syntezy mowy.",false)) throw new Exception(speech.LastError);
            bool active=speech.IsSpeaking;
            var until=DateTime.UtcNow.AddSeconds(30);
            while(speech.IsSpeaking && DateTime.UtcNow<until) Thread.Sleep(50);
            if(!active || speech.IsSpeaking) throw new Exception("SAPI start/completion not observed");
            Console.WriteLine("Actual SAPI asynchronous start and completion PASS (not human listening).");
        } catch(Exception error){failure=error;}
    });
    thread.SetApartmentState(ApartmentState.STA);thread.Start();thread.Join();
    if(failure!=null)throw failure;
    return;
}
if(args.Contains("--nvda-probe")) {
    if(!NvdaReader.Available)throw new Exception("NVDA controller is unavailable");
    var read=NvdaReader.ReadAsync("Stroik. Próba oczekiwania na zakończenie wskazówek. Kamerton rozpocznie się dopiero po zakończeniu tej wypowiedzi.");
    bool speaking=false;
    while(!read.IsCompleted){speaking|=NvdaReader.IsSpeaking;await Task.Delay(50);}
    if(!await read || !speaking)throw new Exception("NVDA speech completion was not observed");
    Console.WriteLine("Actual NVDA synchronous guidance and speaking/completion transition PASS.");
    return;
}
if(args.Contains("--guidance-probe")) {CurrentReleaseChecks.GuidanceProbe();return;}
if(args.Contains("--hybrid-probe")) {CurrentReleaseChecks.HybridProbe();return;}
if (args is ["--calibrator-probe", var previousCalibrator])
{
    await CalibratorChecks.CheckPublicInstallation(previousCalibrator);
    return;
}
if (args.Contains("--mixer-probe"))
{
    using var forkSession = new WindowsAudioStream(44100, WindowsAudioStream.Fork, "Stroik — tuning fork");
    using var monitorSession = new WindowsAudioStream(48000, WindowsAudioStream.Monitor, "Stroik — microphone monitoring");
    var silence = new short[960];
    forkSession.Write(silence, 0, Math.Min(silence.Length, forkSession.Available));
    monitorSession.Write(silence, 0, Math.Min(silence.Length, monitorSession.Available));
    if (WindowsAudioStream.Fork == WindowsAudioStream.Monitor) throw new Exception("Mixer session IDs must differ");
    Console.WriteLine("Default Windows endpoint accepted both independently named and grouped WASAPI sessions at once (silent PCM).");
    return;
}

int natural = 60;
foreach (int expectedNatural in new[] {62, 64, 65, 67, 69, 71, 72})
{
    natural = NoteCatalog.NextNatural(natural, 1);
    if (natural != expectedNatural) throw new Exception("Nawigacja białych klawiszy nie daje C D E F G A H C.");
}
foreach (int expectedNatural in new[] {71, 69, 67, 65, 64, 62, 60})
{
    natural = NoteCatalog.NextNatural(natural, -1);
    if (natural != expectedNatural) throw new Exception("Nawigacja białych klawiszy wstecz jest błędna.");
}
if (NoteCatalog.NextNatural(61, 1) != 62 || NoteCatalog.NextNatural(61, -1) != 60 ||
    NoteCatalog.NextNatural(108, 1) != 108 || NoteCatalog.NextNatural(21, -1) != 21)
    throw new Exception("Błędne granice lub przejście z czarnego klawisza.");
if (TuningPlan.Next(100, 94, PianoOrder.CenteredFifths, 101) != 93 ||
    TuningPlan.Next(100, 101, PianoOrder.Ascending, 101) is not null)
    throw new Exception("Plan współbrzmień nie pomija niedostępnych par lub nie kończy zakresu rosnącego.");

if (NoteCatalog.Spoken(67, false) != "g razkreślne" || !new Preferences().VoiceInVisualMode)
    throw new Exception("Nieprawidłowa krótka nazwa lub domyślna opcja głosu.");
if (!(TuningFork.Level(110) > TuningFork.Level(440) && TuningFork.Level(440) > TuningFork.Level(1760)) || TuningFork.Level(27.5) > 0.6)
    throw new Exception("Brak ograniczonej korekty głośności kamertonu.");

var checks = new UpdateCheckState();
var cycle = new PracticeCycle();
DateTime cycleStart = DateTime.UtcNow;
cycle.Fork(cycleStart);
if (cycle.Listening(cycleStart.AddSeconds(3)) || !cycle.Listening(cycleStart.AddSeconds(3.5)))
    throw new Exception("Hybryda słucha własnego kamertonu lub nie otwiera nasłuchu.");
cycle.Result(cycleStart.AddSeconds(4));
if (cycle.Listening(cycleStart.AddSeconds(6)) || cycle.NeedsFork(cycleStart.AddSeconds(8)) || !cycle.NeedsFork(cycleStart.AddSeconds(10)))
    throw new Exception("Hybryda nie oddziela wyniku od kolejnego kamertonu.");
cycle.Stop();
if (cycle.NeedsFork(cycleStart.AddSeconds(20))) throw new Exception("Zatrzymany cykl odtwarza kamerton.");
foreach (Consonance kind in new[] { Consonance.Fifth, Consonance.Octave })
{
    double upper = 261.625565 * Math.Pow(2, IntervalAnalysis.Semitones(kind) / 12.0);
    var comparison = IntervalAnalysis.Compare(261.625565, upper, kind);
    if (Math.Abs(comparison.Cents) > 0.001 || (kind == Consonance.Fifth && comparison.Beats < 0.5))
        throw new Exception("Błędna odchyłka interwału lub dudnienia kwinty temperowanej.");
    foreach (int rate in new[] { 44100, 48000 })
    {
        short[] pair = Enumerable.Range(0, 65536).Select(i => (short)(7000 * Math.Sin(2 * Math.PI * 261.625565 * i / rate) + 4000 * Math.Sin(2 * Math.PI * (upper + 2) * i / rate))).ToArray();
        var detected = IntervalAnalysis.Together(pair, rate, 261.625565, kind);
        if (detected is null || Math.Abs(detected.Value.Upper - upper - 2) > 0.15 || Math.Abs(detected.Value.Lower - 261.625565) > 0.15)
            throw new Exception($"Analiza współbrzmienia {kind} nie mierzy dwóch tonów ({rate} Hz).");
    }
}
if (IntervalAnalysis.Together(new short[65536], 48000, 261.625565, Consonance.Octave) is not null)
    throw new Exception("Cisza została uznana za współbrzmienie.");
using (var pairWave = TuningFork.BuildWave(261.625565, 391.995436))
{
    pairWave.Position = 44;
    using var reader = new BinaryReader(pairWave);
    short[] pairSamples = Enumerable.Range(0, 65536).Select(_ => reader.ReadInt16()).ToArray();
    var forkPair = IntervalAnalysis.Together(pairSamples, 44100, 261.625565, Consonance.Fifth);
    if (forkPair is null || Math.Abs(forkPair.Value.Upper - 391.995436) > 0.15)
        throw new Exception("Wzorzec kamertonu nie zawiera obu dźwięków kwinty.");
}
foreach (int badInterval in new[] { 0, 1441 })
{
    try { new Preferences { UpdateMinutes = badInterval }.Validate(); throw new Exception("Błędny odstęp aktualizacji został przyjęty."); }
    catch (InvalidDataException) { }
}
var tap = new TapNavigator();
tap.Observe(0,0.008,cycleStart.AddMilliseconds(-300),1200);tap.Observe(0,0.008,cycleStart.AddMilliseconds(-100),1200);
if (tap.Observe(0.03, 0.008, cycleStart, 1200)) throw new Exception("Jeden stuk przesuwa cel.");
tap.Observe(0, 0.008, cycleStart.AddMilliseconds(200), 1200);
if (!tap.Observe(0.018, 0.008, cycleStart.AddMilliseconds(800), 1200)) throw new Exception("Dwa stuki nie przesuwają celu.");
tap.Reset();
tap.Observe(0,0.008,cycleStart.AddMilliseconds(-300),500);tap.Observe(0,0.008,cycleStart.AddMilliseconds(-100),500);
tap.Observe(0.03, 0.008, cycleStart, 500);
tap.Observe(0, 0.008, cycleStart.AddMilliseconds(200), 500);
if (tap.Observe(0.03, 0.008, cycleStart.AddMilliseconds(800), 500)) throw new Exception("Przekroczono czas dwóch stuków.");
if (UpdateCheckState.IntervalMilliseconds != 300000 || !checks.TryBegin() || checks.TryBegin())
    throw new Exception("Sprawdzenia aktualizacji nakładają się lub mają zły odstęp.");
checks.End();
if (!checks.TryBegin()) throw new Exception("Sprawdzanie nie wraca po zakończeniu poprzedniego.");
checks.End();
var offeredVersion = new Version(1, 0, 14);
if (!checks.ShouldPrompt(offeredVersion, true)) throw new Exception("Nowa wersja nie wywołuje pytania.");
checks.MarkPrompted(offeredVersion);
if (checks.ShouldPrompt(offeredVersion, true) || !checks.ShouldPrompt(offeredVersion, false) ||
    !checks.ShouldPrompt(new Version(1, 0, 15), true))
    throw new Exception("Ponowne pytania w tle lub ręczne sprawdzanie działają błędnie.");

if (args.Length == 3 && args[0] == "--verify-public-changelog")
{
    using var client = new HttpClient();
    client.DefaultRequestHeaders.UserAgent.ParseAdd("Stroik-Changelog-Check/1.0");
    string publicJson = await client.GetStringAsync("https://api.github.com/repos/proszczok2002/Stroik/releases/latest");
    ReleaseInfo? publicRelease = Updater.ParseRelease(publicJson, Version.Parse(args[1]));
    if (publicRelease?.Version != Version.Parse(args[2]) || string.IsNullOrWhiteSpace(publicRelease.Notes) ||
        ReleaseNotes.ForLanguage(publicRelease.Notes, false) == "Opis zmian tej wersji nie jest dostępny." ||
        ReleaseNotes.ForLanguage(publicRelease.Notes, true) == "No release notes are available for this version.")
        throw new Exception("Publiczny changelog nie jest dostępny dla starej wersji w obu językach.");
    Console.WriteLine($"Publiczny changelog {publicRelease.Version}: PL i EN dostępne dla {args[1]}.");
    return;
}

foreach (double expected in new[] { 65.406, 110.0, 261.626, 440.0, 523.251, 880.0, 1174.659 })
{
    short[] samples = Tone(expected, 48000, 8192);
    var estimate = PitchDetector.Estimate(samples, 48000);
    if (estimate is null || Math.Abs(estimate.Value.Frequency - expected) > 0.6 || estimate.Value.Confidence < 0.75)
        throw new Exception($"Zły pomiar {expected} Hz: {estimate}");
    Console.WriteLine($"{expected:F3} Hz -> {estimate.Value.Frequency:F3} Hz; pewność {estimate.Value.Confidence:F3}");
}

if (PitchDetector.Estimate(new short[8192], 48000) is not null)
    throw new Exception("Cisza nie może mieć wysokości dźwięku.");

Note a = PitchDetector.Nearest(440, 440);
if (a.Name != "A4" || Math.Abs(a.Frequency - 440) > 0.001)
    throw new Exception("Błędne przypisanie nuty A4.");

var session = new NoteSession();
DateTime start = DateTime.UtcNow;
session.Observe(true, 439.5, start);
session.Observe(true, 439.6, start.AddMilliseconds(100));
session.Observe(true, 439.4, start.AddMilliseconds(200));
if (session.Observe(false, null, start.AddMilliseconds(500)) is not null)
    throw new Exception("Wynik zgłoszono przed 450 ms ciszy.");
double? completed = session.Observe(false, null, start.AddMilliseconds(700));
if (completed is null || Math.Abs(completed.Value - 439.5) > 0.01)
    throw new Exception("Brak końcowego wyniku nuty.");
if (session.Observe(false, null, start.AddMilliseconds(800)) is not null)
    throw new Exception("Wynik tej samej nuty ogłoszono drugi raz.");

session.Reset();
for (int i = 0; i < 3; i++) session.Observe(true, 440, start.AddMilliseconds(i * 85));
if (session.Observe(true, null, start.AddMilliseconds(700)) is not > 439)
    throw new Exception("Szum bez rozpoznanej wysokości blokuje zakończenie nuty.");
session.Reset();
for (int i = 0; i < 3; i++) session.Observe(true, 330, start.AddMilliseconds(i * 85));
if (session.Observe(false, null, start.AddMilliseconds(700)) is not > 329)
    throw new Exception("Nowa nuta nie działa po wcześniejszym szumie.");
if (PitchDetector.Rms(Enumerable.Repeat((short)2000, 4096).ToArray()) != 0)
    throw new Exception("Stałe przesunięcie sygnału jest błędnie uznawane za dźwięk.");

if (TunerForm.DecideForkShortcut(false, false) != ForkShortcutAction.SingleStrike ||
    TunerForm.DecideForkShortcut(false, true) != ForkShortcutAction.SingleStrike ||
    TunerForm.DecideForkShortcut(true, true) != ForkShortcutAction.Pause ||
    TunerForm.DecideForkShortcut(true, false) != ForkShortcutAction.Resume)
    throw new Exception("Alt+U ma rozróżniać ręczne uderzenie od pauzy i wznowienia automatu.");
string hash = new string('a', 64);
if (Updater.ParseChecksum($"{hash}  Stroik.exe\n") != hash)
    throw new Exception("Błędny odczyt sumy SHA-256.");
try
{
    Updater.ParseChecksum($"{hash}  Other.exe\n");
    throw new Exception("Zaakceptowano sumę dla innego pliku.");
}
catch (InvalidDataException) { }

string releaseJson = System.Text.Json.JsonSerializer.Serialize(new
{
    tag_name = "v1.1.0",
    draft = false,
    prerelease = false,
    body = "## Polski\n- **Nowa opcja**\n\n## English\n- **New option**",
    assets = new[]
    {
        new { name = "Stroik.exe", browser_download_url = "https://github.com/proszczok2002/Stroik/releases/download/v1.1.0/Stroik.exe" },
        new { name = "Stroik.exe.sha256", browser_download_url = "https://github.com/proszczok2002/Stroik/releases/download/v1.1.0/Stroik.exe.sha256" }
    }
});
ReleaseInfo? parsedRelease = Updater.ParseRelease(releaseJson, new Version(1, 0, 0, 0));
if (parsedRelease?.Version != new Version(1, 1, 0) ||
    ReleaseNotes.ForLanguage(parsedRelease.Notes, false) != "• Nowa opcja" ||
    ReleaseNotes.ForLanguage(parsedRelease.Notes, true) != "• New option")
    throw new Exception("Nie wykryto nowszego wydania.");
if (ReleaseNotes.Current(false).Length < 100 ||
    ReleaseNotes.Current(true).Length < 100 ||
    ReleaseNotes.ForLanguage("## English\nOnly English", false) != "Opis zmian tej wersji nie jest dostępny.")
    throw new Exception("Opis zmian nie działa po polsku, angielsku lub bez internetu.");
if (TunerForm.PayPalUrl != "https://paypal.me/proszczok" ||
    TunerForm.RevolutUrl != "https://revolut.me/r_rosiejka" ||
    TunerForm.WebsiteUrl != "https://proszczok.pl/")
    throw new Exception("Linki wsparcia lub strony są błędne.");
if (Updater.ParseRelease(releaseJson, new Version(1, 1, 0, 0)) is not null)
    throw new Exception("Zaproponowano tę samą wersję jako aktualizację.");
try
{
    Updater.ParseRelease(releaseJson.Replace("https://github.com/", "https://example.com/"), new Version(1, 0, 0, 0));
    throw new Exception("Zaakceptowano pliki poza GitHubem projektu.");
}
catch (InvalidDataException) { }

using (var handler = new SequenceHandler(HttpStatusCode.ServiceUnavailable, HttpStatusCode.OK))
using (var testClient = new HttpClient(handler))
using (var recovered = await Updater.GetWithRetryAsync(testClient, new Uri("https://example.com/stroik")))
{
    if (recovered.StatusCode != HttpStatusCode.OK || handler.Calls != 2)
        throw new Exception("Aktualizator nie ponowił chwilowego błędu sieciowego.");
}
using (var handler = new SequenceHandler(HttpStatusCode.NotFound, HttpStatusCode.OK))
using (var testClient = new HttpClient(handler))
{
    try
    {
        using var unexpected = await Updater.GetWithRetryAsync(testClient, new Uri("https://example.com/stroik"));
        throw new Exception("Aktualizator zaakceptował brakujący plik.");
    }
    catch (HttpRequestException) when (handler.Calls == 1) { }
}
string currentExe = Path.Combine(Path.GetTempPath(), "Stroik.exe");
string ownedBackup = currentExe + ".old-" + Guid.NewGuid().ToString("N");
if (!Updater.IsOwnedBackup(currentExe, ownedBackup) ||
    Updater.IsOwnedBackup(currentExe, Path.Combine(Path.GetTempPath(), "Other.exe.old-" + Guid.NewGuid().ToString("N"))))
    throw new Exception("Błędna walidacja starej kopii EXE.");
foreach (double expected in new[] { 27.5, 41.203, 2093.005, 4186.009 })
{
    var estimate = PitchDetector.Estimate(Tone(expected, 48000, 8192), 48000);
    if (estimate is null || Math.Abs(estimate.Value.Frequency - expected) > Math.Max(0.7, expected * 0.006) ||
        estimate.Value.Confidence < 0.75)
        throw new Exception($"Błędny pomiar skrajnej oktawy {expected} Hz: {estimate}");
}
if (NoteCatalog.Label(67, false) != "g w oktawie razkreślnej" ||
    NoteCatalog.Label(67, true) != "G, one-line octave" ||
    NoteCatalog.Octave(71) != 4 || NoteCatalog.Octave(72) != 5 ||
    NoteCatalog.NextSharp(60) != 61 || NoteCatalog.NextSharp(61) != 63)
    throw new Exception("Błędna nawigacja lub tradycyjna nazwa dźwięku.");
string profile = Path.Combine(Path.GetTempPath(), "stroik-test-" + Guid.NewGuid().ToString("N") + ".json");
try
{
    var original = new Preferences { Method = TuningMethod.Electronic, ConcertA = 435,
        TargetMidi = 69, Instrument = InstrumentKind.Ukulele, UkuleleTuning = UkuleleTuning.SwappedAG,
        PianoOrder = PianoOrder.Custom, PlanAnchorMidi = 67, PianoKeys = 85, CustomPianoInterval = 9,
        CustomConsonanceNotes = "c4,g4,a4", CenteredConsonanceConfigured = true, SpeechVolume = 37,
        DoubleStrikeAdvance = false, DoubleStrikeWindowMilliseconds = 1900,
        MicrophoneCorrectionCents = 12.5M, VisualMode = false, VoiceInVisualMode = false,
        View = TunerView.Classic, DarkTheme = true, AutoStrike = true,
        AutomaticUpdates = false, UpdateMinutes = 37, Consonance = Consonance.Octave,
        ForkTapAdvance = true, SimultaneousInterval = true, MicrophoneMonitor = true };
    Preferences.SaveToFile(profile, original);
    var loaded = Preferences.ReadFile(profile);
    if (loaded.AutomaticUpdates || loaded.UpdateMinutes != 37 || loaded.Consonance != Consonance.Octave ||
        !loaded.ForkTapAdvance || !loaded.SimultaneousInterval || !loaded.MicrophoneMonitor)
        throw new Exception("Nowe ustawienia nie zostały zapisane w profilu.");
    if (loaded.Method != original.Method || loaded.ConcertA != 435 ||
        loaded.View != original.View || loaded.Instrument != InstrumentKind.Ukulele ||
        loaded.UkuleleTuning != UkuleleTuning.SwappedAG || loaded.PianoOrder != PianoOrder.Custom ||
        loaded.PianoKeys != 85 || loaded.CustomPianoInterval != 9 || loaded.CustomConsonanceNotes != "c4,g4,a4" ||
        !loaded.CenteredConsonanceConfigured || loaded.SpeechVolume != 37 ||
        loaded.PlanAnchorMidi != 67 || loaded.DoubleStrikeAdvance || loaded.DoubleStrikeWindowMilliseconds != 1900 ||
        loaded.MicrophoneCorrectionCents != 12.5M ||
        loaded.VisualMode != false || loaded.VoiceInVisualMode || !loaded.DarkTheme || !loaded.AutoStrike)
        throw new Exception("Profil nie zachował ustawień.");
    File.WriteAllText(profile, "{\"ConcertA\":999}");
    try { Preferences.ReadFile(profile); throw new Exception("Zaakceptowano niepoprawny profil."); }
    catch (InvalidDataException) { }
}
finally { File.Delete(profile); }
foreach ((InstrumentKind kind, int[] expected) in new (InstrumentKind, int[])[]
{
    (InstrumentKind.Guitar, [40, 45, 50, 55, 59, 64]),
    (InstrumentKind.Ukulele, [67, 60, 64, 69]),
    (InstrumentKind.Violin, [55, 62, 69, 76]),
    (InstrumentKind.Bass, [28, 33, 38, 43])
})
{
    int[] actual = InstrumentCatalog.Strings(kind).Select(s => s.Midi).ToArray();
    if (!actual.SequenceEqual(expected) || InstrumentCatalog.DefaultMidi(kind) != expected[0])
        throw new Exception($"Niepoprawna kolejność lub oktawy strun: {kind}.");
    foreach (int midi in expected)
    {
        double frequency = PitchDetector.NoteFromMidi(midi, 440).Frequency;
        if (InstrumentCatalog.NearestOpenString(kind, frequency, 440) != midi)
            throw new Exception($"Tryb automatyczny nie rozpoznał struny {kind}: {midi}.");
    }
}
if (InstrumentCatalog.HasStrings(InstrumentKind.Piano) || InstrumentCatalog.HasStrings(InstrumentKind.Chromatic))
    throw new Exception("Tryby pełnozakresowe nie powinny ograniczać dźwięków.");
var oldProfile = System.Text.Json.JsonSerializer.Deserialize<Preferences>("{\"ProfileVersion\":1,\"TargetMidi\":67}");
if (oldProfile?.Instrument != InstrumentKind.Piano || oldProfile.DoubleStrikeWindowMilliseconds != 1200)
    throw new Exception("Stary profil bez wyboru instrumentu nie zachował pianina.");
try
{
    new Preferences { Instrument = (InstrumentKind)99 }.Validate();
    throw new Exception("Zaakceptowano nieznany instrument.");
}
catch (InvalidDataException) { }

if (!InstrumentCatalog.Strings(InstrumentKind.Ukulele, UkuleleTuning.SwappedAG)
        .Select(s => s.Midi).SequenceEqual(new[] { 69, 60, 64, 67 }) ||
    InstrumentCatalog.NearestOpenString(InstrumentKind.Ukulele, 392, 440, UkuleleTuning.SwappedAG) != 67)
    throw new Exception("Zamiana G/A w ukulele ma błędne położenie lub wysokość.");
foreach (int keys in new[] { 85, 88 })
{
    int center = TuningPlan.Center(keys);
    var radial = TuningPlan.Build(center, PianoOrder.CenteredFifths, pianoKeys: keys);
    int[] first = [.. Enumerable.Range(center - 7, 8).Reverse(), .. Enumerable.Range(center + 1, 7)];
    if (center != (keys == 85 ? 67 : 69) || !radial.Take(15).SequenceEqual(first) ||
        !radial.Order().SequenceEqual(Enumerable.Range(21, keys)) ||
        TuningPlan.Move(center, center + 1, PianoOrder.CenteredFifths, -1, pianoKeys: keys) != center - 7)
        throw new Exception("Plan kwintowy ma błędny środek, kierunek, zakres albo nawigację wstecz.");
}
if (!TuningPlan.Build(67, PianoOrder.Custom, 2).Take(9).SequenceEqual(new[] { 67, 66, 65, 68, 69, 64, 63, 70, 71 }) ||
    !TuningPlan.Build(104, PianoOrder.Ascending, pianoKeys: 85).SequenceEqual(Enumerable.Range(104, 5)))
    throw new Exception("Plan własny lub rosnący ma błędną kolejność.");
if (Preferences.Parse("{\"PianoOrder\":1,\"Consonance\":3}").Consonance != Consonance.Fifth ||
    !IntervalAnalysis.TryParseNotes("c4, fis4, bb4", out int[] entered) ||
    !entered.SequenceEqual(new[] { 60, 66, 70 }) || IntervalAnalysis.TryParseNotes("c4,c4", out _) ||
    !double.IsNaN(IntervalAnalysis.Compare(440, 466.164, 1).Beats) ||
    Math.Abs(IntervalAnalysis.Compare(400, 500, 4).Beats) > 0.001)
    throw new Exception("Błędna migracja, zapis nut lub pomiar własnego interwału.");
if (!KeyboardGuide.Describe(67, false).Contains("między pierwszym a drugim czarnym", StringComparison.Ordinal) ||
    !KeyboardGuide.Describe(67, true).Contains("between the first and second black", StringComparison.Ordinal))
    throw new Exception("Opis położenia G na klawiaturze jest błędny.");
var navigator = new DoubleStrikeNavigator();
DateTime strikes = DateTime.UtcNow;
int? Attack(int at,double frequency,double volume=0.025,int gap=1200) {
    navigator.Observe(volume,0.008,null,strikes.AddMilliseconds(at),gap);
    return navigator.Observe(volume*.95,0.008,frequency,strikes.AddMilliseconds(at+200),gap);
}
foreach(int gap in new[]{500,1200,1800}) {
    navigator.Arm(69,440,strikes);
    if(Attack(100,440,gap:gap) is not null) throw new Exception("First strike advanced");
    navigator.Observe(0,0.008,null,strikes.AddMilliseconds(300),gap);
    int second=gap==500?900:gap==1200?1100:1600;
    int? result=Attack(second,440,0.009,gap);
    if((gap==500 && result is not null)||(gap!=500 && result!=69)) throw new Exception("Strike timing/volume regression");
}
foreach(double wrong in new[]{448.0,466.0}) {
    navigator.Arm(69,440,strikes,5);
    Attack(100,440);
    navigator.Observe(0,0.008,null,strikes.AddMilliseconds(300));
    if(Attack(600,wrong) is not null) throw new Exception("Detuned second strike advanced");
}
navigator.Arm(69,440,strikes);
Attack(100,440);
if(navigator.Observe(.018,.008,440,strikes.AddMilliseconds(400)) is not null || navigator.Observe(.015,.008,440,strikes.AddMilliseconds(700)) is not null) throw new Exception("Decay counted as second attack");
using (var wave = TuningFork.BuildWave(440))
{
    if (wave.Length != 44 + 44100 * 3 * 2)
        throw new Exception("Kamerton wygenerował niepoprawny plik WAV.");
    byte[] header = new byte[4];
    wave.ReadExactly(header);
    if (System.Text.Encoding.ASCII.GetString(header) != "RIFF")
        throw new Exception("Kamerton nie wygenerował pliku RIFF.");
}
foreach(int midi in new[]{36,48,60,72,84}) {
    double lower=PitchDetector.NoteFromMidi(midi,440).Frequency, upper=PitchDetector.NoteFromMidi(midi+7,440).Frequency;
    using var pair=TuningFork.BuildWave(lower,upper);
    var samples=new short[65536];Buffer.BlockCopy(pair.ToArray(),44,samples,0,samples.Length*2);
    double Projection(double f) {
        double re=0,im=0;
        for(int i=0;i<samples.Length;i++){double angle=2*Math.PI*f*i/44100;re+=samples[i]*Math.Cos(angle);im+=samples[i]*Math.Sin(angle);}
        return Math.Sqrt(re*re+im*im)/samples.Length;
    }
    double lowerAmplitude=Projection(lower),upperAmplitude=Projection(upper);
    if(lowerAmplitude<100 || upperAmplitude<100 || Projection(lower/2)>Math.Min(lowerAmplitude,upperAmplitude)*.05 || Projection(upper/2)>Math.Min(lowerAmplitude,upperAmplitude)*.05)
        throw new Exception("Fork fifth missing expected pitch or contains suboctave MIDI "+midi);
}
Console.WriteLine("Fifths C2/C3/C4/C5/C6: both expected components, no half-frequency component: OK");
PortablePreferencesChecks.Run();
await CalibratorChecks.CheckPolicyAndVerification();
CalibratorSessionChecks.Run();
Exception? uiError = null;
using var uiSettings = new PortablePreferencesChecks.Fixture();
var uiThread = new Thread(() =>
{
    try
    {
        const string legacyJson = "{\"ProfileVersion\":1,\"Language\":\"pl\",\"ForkVolume\":44}";
        Directory.CreateDirectory(Path.GetDirectoryName(uiSettings.LegacyFile)!);
        File.WriteAllText(uiSettings.LegacyFile, legacyJson);
        using var form = new TunerForm(uiSettings.Store());
        if (File.ReadAllText(uiSettings.PortableFile) != legacyJson)
            throw new Exception("Loading startup controls rewrote the migrated portable settings.");
        CalibratorChecks.CheckSettingsControls(form, uiSettings);
        var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var method = (System.Windows.Forms.ComboBox)typeof(TunerForm).GetField("_method", flags)!.GetValue(form)!;
        var instrument = (System.Windows.Forms.ComboBox)typeof(TunerForm).GetField("_instrument", flags)!.GetValue(form)!;
        var ukuleleTuning = (System.Windows.Forms.ComboBox)typeof(TunerForm).GetField("_ukuleleTuning", flags)!.GetValue(form)!;
        var pianoOrder = (System.Windows.Forms.ComboBox)typeof(TunerForm).GetField("_pianoOrder", flags)!.GetValue(form)!;
        var visualMode = (System.Windows.Forms.CheckBox)typeof(TunerForm).GetField("_visualMode", flags)!.GetValue(form)!;
        var showOctave = (System.Windows.Forms.CheckBox)typeof(TunerForm).GetField("_showOctave", flags)!.GetValue(form)!;
        var doubleStrike = (System.Windows.Forms.CheckBox)typeof(TunerForm).GetField("_doubleStrike", flags)!.GetValue(form)!;
        var calibration = (EditableNumber)typeof(TunerForm).GetField("_calibration", flags)!.GetValue(form)!;
        var doubleStrikeWindow = (EditableNumber)typeof(TunerForm).GetField("_doubleStrikeWindow", flags)!.GetValue(form)!;
        var target = (System.Windows.Forms.ComboBox)typeof(TunerForm).GetField("_target", flags)!.GetValue(form)!;
        var octave = (System.Windows.Forms.ComboBox)typeof(TunerForm).GetField("_octave", flags)!.GetValue(form)!;
        var view = (System.Windows.Forms.ComboBox)typeof(TunerForm).GetField("_view", flags)!.GetValue(form)!;
        var tabs = (System.Windows.Forms.TabControl)typeof(TunerForm).GetField("_tabs", flags)!.GetValue(form)!;
        var settingsTab = (System.Windows.Forms.TabPage)typeof(TunerForm).GetField("_settingsTab", flags)!.GetValue(form)!;
        var language = (System.Windows.Forms.ComboBox)typeof(TunerForm).GetField("_language", flags)!.GetValue(form)!;
        var dark = (System.Windows.Forms.CheckBox)typeof(TunerForm).GetField("_dark", flags)!.GetValue(form)!;
        var updates = (System.Windows.Forms.Button)typeof(TunerForm).GetField("_updates", flags)!.GetValue(form)!;
        var updateStatus = (System.Windows.Forms.Label)typeof(TunerForm).GetField("_updateStatus", flags)!.GetValue(form)!;
        string unchangedStatus = updateStatus.Text;
        form.CheckUpdatesAsync(true, () => Task.FromResult<ReleaseInfo?>(null)).GetAwaiter().GetResult();
        form.CheckUpdatesAsync(true, () => Task.FromException<ReleaseInfo?>(new HttpRequestException("offline"))).GetAwaiter().GetResult();
        if (updateStatus.Text != unchangedStatus || !updates.Enabled)
            throw new Exception("Sprawdzenie w tle zmieniło widoczny status lub pozostawiło zablokowany przycisk.");
        var updateTimer = (System.Windows.Forms.Timer)typeof(TunerForm).GetField("_updateTimer", flags)!.GetValue(form)!;
        if (updateTimer.Interval != 300000 || updateTimer.Enabled)
            throw new Exception("Timer ma zły odstęp lub uruchamia się przed pokazaniem okna.");
        var recentChanges = (System.Windows.Forms.Button)typeof(TunerForm).GetField("_recentChanges", flags)!.GetValue(form)!;
        var about = (System.Windows.Forms.Button)typeof(TunerForm).GetField("_about", flags)!.GetValue(form)!;
        var website = (System.Windows.Forms.Button)typeof(TunerForm).GetField("_website", flags)!.GetValue(form)!;
        var paypal = (System.Windows.Forms.Button)typeof(TunerForm).GetField("_paypal", flags)!.GetValue(form)!;
        var revolut = (System.Windows.Forms.Button)typeof(TunerForm).GetField("_revolut", flags)!.GetValue(form)!;
        if (method.Items.Count != 4 || instrument.Items.Count != 6 ||
            ukuleleTuning.Items.Count != 2 || pianoOrder.Items.Count != 3 ||
            visualMode.Parent != language.Parent || calibration.Parent != language.Parent ||
            doubleStrikeWindow.Minimum != 0.5M || doubleStrikeWindow.Maximum != 2.5M ||
            doubleStrikeWindow.Value < 0.5M || doubleStrikeWindow.Value > 2.5M ||
            string.IsNullOrWhiteSpace(doubleStrikeWindow.AccessibleName) ||
            target.Items.Count != (InstrumentCatalog.HasStrings((InstrumentKind)instrument.SelectedIndex)
                ? InstrumentCatalog.Strings((InstrumentKind)instrument.SelectedIndex).Count + 1
                : NoteCatalog.HighestMidi - NoteCatalog.LowestMidi + 2) ||
            octave.Items.Count != 9 || view.Items.Count != 2 || string.IsNullOrWhiteSpace(target.AccessibleName))
            throw new Exception("Interfejs nie udostępnia wszystkich metod, oktaw lub opisów dostępności.");
        if (tabs.TabPages.Count != 3 || tabs.SelectedIndex != 0 ||
            tabs.AccessibleName is not null ||
            tabs.AccessibilityObject.Role != System.Windows.Forms.AccessibleRole.PageTabList ||
            language.Parent is null || language.Parent.Parent != settingsTab ||
            dark.Parent != language.Parent || updates.Parent != language.Parent ||
            recentChanges.Parent != language.Parent || about.Parent != language.Parent ||
            website.Parent != language.Parent || paypal.Parent?.Parent != language.Parent ||
            revolut.Parent != paypal.Parent ||
            tabs.DrawMode != System.Windows.Forms.TabDrawMode.OwnerDrawFixed)
            throw new Exception($"Zakładki: count={tabs.TabPages.Count}, selected={tabs.SelectedIndex}, parent={language.Parent?.GetType().Name}, tabParent={language.Parent?.Parent?.GetType().Name}, lang={language.Parent?.Parent == settingsTab}, dark={dark.Parent == language.Parent}, updates={updates.Parent == language.Parent}, draw={tabs.DrawMode}");
        tabs.SelectedIndex = 1;
        if (tabs.SelectedTab != settingsTab || settingsTab.AccessibilityObject.Name != settingsTab.Text ||
            !string.IsNullOrEmpty(tabs.AccessibilityObject.Name))
            throw new Exception("Zmiana zakładki ma podać nazwę strony bez dodatkowej nazwy całej listy.");
        tabs.SelectedIndex = 0;
        var autoStrike = (System.Windows.Forms.CheckBox)typeof(TunerForm).GetField("_autoStrike", flags)!.GetValue(form)!;
        if (new[] { autoStrike, doubleStrike, showOctave, visualMode, dark }
            .Any(checkBox => string.IsNullOrWhiteSpace(checkBox.AccessibleName)))
            throw new Exception("Pole wyboru nie ma dostępnej nazwy.");
        var automaticStatus = (System.Windows.Forms.Label)typeof(TunerForm).GetField("_automaticStatus", flags)!.GetValue(form)!;
        var strikeTimer = (System.Windows.Forms.Timer)typeof(TunerForm).GetField("_strikeTimer", flags)!.GetValue(form)!;
        var processCmdKey = typeof(TunerForm).GetMethod("ProcessCmdKey", flags)!;
        instrument.SelectedIndex = 0;
        pianoOrder.SelectedIndex = 0;
        method.SelectedIndex = 0;
        ((System.Windows.Forms.ComboBox)typeof(TunerForm).GetField("_consonance", flags)!.GetValue(form)!).SelectedIndex = 0;
        typeof(TunerForm).GetMethod("SelectTarget", flags)!.Invoke(form, [67]);
        object?[] nextArgs = [System.Windows.Forms.Message.Create(IntPtr.Zero, 0, IntPtr.Zero, IntPtr.Zero), System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.N];
        if ((bool)processCmdKey.Invoke(form, nextArgs)! != true || (int)typeof(TunerForm).GetField("_targetMidi", flags)!.GetValue(form)! != 68)
            throw new Exception("Alt+N nie przechodzi do następnej nuty w kamertonie.");
        nextArgs = [System.Windows.Forms.Message.Create(IntPtr.Zero, 0, IntPtr.Zero, IntPtr.Zero), System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N];
        if ((bool)processCmdKey.Invoke(form, nextArgs)! != true || (int)typeof(TunerForm).GetField("_targetMidi", flags)!.GetValue(form)! != 69)
            throw new Exception("Ctrl+N nie kontynuuje rosnącej kolejności.");
        var offText = (System.Windows.Forms.ComboBox)typeof(TunerForm).GetField("_consonance", flags)!.GetValue(form)!;
        if (!offText.Items[0]!.ToString()!.Equals("Wyłączone", StringComparison.Ordinal) && !offText.Items[0]!.ToString()!.Equals("Off", StringComparison.Ordinal))
            throw new Exception("Uszkodzony napis Wyłączone.");
        int originalMethod = method.SelectedIndex;
        bool originalAutoStrike = autoStrike.Checked;
        method.SelectedIndex = 0;
        autoStrike.Checked = true;
        if (!strikeTimer.Enabled) throw new Exception("Zaznaczenie automatu nie uruchomiło timera.");
        var shortcutMessage = System.Windows.Forms.Message.Create(IntPtr.Zero, 0, IntPtr.Zero, IntPtr.Zero);
        object?[] shortcutArgs = [shortcutMessage, System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.U];
        if ((bool)processCmdKey.Invoke(form, shortcutArgs)! != true || !autoStrike.Checked || strikeTimer.Enabled)
            throw new Exception("Alt+U nie wstrzymał automatu bez odznaczenia pola.");
        shortcutArgs = [shortcutMessage, System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.U];
        if ((bool)processCmdKey.Invoke(form, shortcutArgs)! != true || !autoStrike.Checked || !strikeTimer.Enabled)
            throw new Exception("Alt+U nie wznowił automatu.");
        autoStrike.Checked = false;
        if (strikeTimer.Enabled || !automaticStatus.Text.Contains("Alt+U", StringComparison.Ordinal))
            throw new Exception("Tryb ręczny nie zatrzymał automatu lub nie opisuje skrótu Alt+U.");
        autoStrike.Checked = originalAutoStrike;
        method.SelectedIndex = originalMethod;
        var englishField = typeof(TunerForm).GetField("_english", flags)!;
        var applyLanguage = typeof(TunerForm).GetMethod("ApplyLanguage", flags)!;
        var populateChoices = typeof(TunerForm).GetMethod("PopulateChoices", flags)!;
        var readSettings = typeof(TunerForm).GetMethod("ReadSettings", flags)!;
        Preferences originalSettings = (Preferences)readSettings.Invoke(form, null)!;
        foreach (InstrumentKind kind in Enum.GetValues<InstrumentKind>())
        {
            var fixture = new Preferences { Instrument = kind, TargetMidi = InstrumentCatalog.DefaultMidi(kind),
                English = originalSettings.English };
            populateChoices.Invoke(form, [fixture]);
            applyLanguage.Invoke(form, null);
            int expectedCount = InstrumentCatalog.HasStrings(kind) ? InstrumentCatalog.Strings(kind).Count + 1
                : NoteCatalog.HighestMidi - NoteCatalog.LowestMidi + 2;
            if (instrument.SelectedIndex != (int)kind || target.Items.Count != expectedCount ||
                target.SelectedIndex != (InstrumentCatalog.HasStrings(kind) ? 1 : NoteCatalog.DefaultMidi - NoteCatalog.LowestMidi + 1))
                throw new Exception($"Lista dźwięków nie odpowiada instrumentowi {kind}.");
            if (kind == InstrumentKind.Guitar &&
                !target.Items[1]!.ToString()!.Contains("6", StringComparison.Ordinal))
                throw new Exception("Lista gitary nie wskazuje numeru struny.");
        }
        populateChoices.Invoke(form, [new Preferences { Instrument = InstrumentKind.Ukulele,
            UkuleleTuning = UkuleleTuning.SwappedAG, TargetMidi = 69 }]);
        if (ukuleleTuning.SelectedIndex != 1 || target.SelectedIndex != 1 ||
            !target.Items[1]!.ToString()!.Contains("69", StringComparison.Ordinal) &&
            !target.Items[1]!.ToString()!.Contains("a w oktawie", StringComparison.Ordinal) &&
            !target.Items[1]!.ToString()!.Contains("A, one-line", StringComparison.Ordinal))
            throw new Exception("Alternatywny układ ukulele nie pojawia się w interfejsie.");
        populateChoices.Invoke(form, [originalSettings]);
        applyLanguage.Invoke(form, null);
        bool originalEnglish = (bool)englishField.GetValue(form)!;
        foreach (bool english in new[] { false, true })
        {
            englishField.SetValue(form, english);
            populateChoices.Invoke(form, [new Preferences { Instrument = InstrumentKind.Guitar, TargetMidi = 40, English = english }]);
            applyLanguage.Invoke(form, null);
            if (instrument.Items[1]!.ToString() != (english ? "Guitar" : "Gitara") ||
                !target.Items[1]!.ToString()!.StartsWith(english ? "String 6" : "Struna 6", StringComparison.Ordinal) ||
                tabs.TabPages[0].Text != (english ? "Tuner" : "Stroik") ||
                settingsTab.Text != (english ? "Settings" : "Ustawienia") ||
                settingsTab.AccessibleName != settingsTab.Text ||
                string.IsNullOrWhiteSpace(language.AccessibleName) ||
                string.IsNullOrWhiteSpace(instrument.AccessibleName) ||
                string.IsNullOrWhiteSpace(updates.AccessibleName) ||
                recentChanges.AccessibleName != (english ? "Latest changes" : "Ostatnie zmiany") ||
                about.AccessibleName != (english ? "About Stroik" : "O programie") ||
                paypal.AccessibleName != (english ? "Support via PayPal" : "Wesprzyj przez PayPal") ||
                revolut.AccessibleName != (english ? "Support via Revolut" : "Wesprzyj przez Revolut") ||
                website.AccessibleName != (english ? "Proszczok website" : "Strona Proszczoka") ||
                !TunerForm.AboutText(english).Contains(english ? "Original idea: Witold" : "Pomysłodawca: Witold", StringComparison.Ordinal) ||
                automaticStatus.AccessibleName != (english ? "Tuning fork status" : "Stan kamertonu") ||
                !automaticStatus.Text.Contains("Alt+U", StringComparison.Ordinal))
                throw new Exception("Zakładki lub ich etykiety dostępności nie przełączają się PL/EN.");
            foreach (System.Windows.Forms.CheckBox checkBox in new[] { autoStrike, doubleStrike, showOctave, visualMode, dark })
            {
                string label = checkBox.AccessibleName!;
                if (TunerForm.CheckBoxAnnouncement(label, true, english) !=
                    $"{label}: {(english ? "checked" : "zaznaczone")}." ||
                    TunerForm.CheckBoxAnnouncement(label, false, english) !=
                    $"{label}: {(english ? "unchecked" : "odznaczone")}.")
                    throw new Exception("Komunikat pola wyboru nie podaje nowego stanu po polsku lub angielsku.");
            }
            using var changesDialog = new ReleaseNotesDialog(new Version(1, 0, 14), ReleaseNotes.Current(english), english, false, false);
            var changesLayout = (System.Windows.Forms.TableLayoutPanel)changesDialog.Controls[0];
            var changesText = changesLayout.Controls.OfType<System.Windows.Forms.TextBox>().Single();
            if (string.IsNullOrWhiteSpace(changesText.Text) ||
                changesText.AccessibleName != (english ? "Changes in version 1.0.14" : "Zmiany w wersji 1.0.14"))
                throw new Exception("Okno zmian nie udostępnia opisu czytnikowi ekranu.");
            using var updateDialog = new ReleaseNotesDialog(new Version(1, 1, 0), "Sample change", english, false, true);
            var updateLayout = (System.Windows.Forms.TableLayoutPanel)updateDialog.Controls[0];
            var updateText = updateLayout.Controls.OfType<System.Windows.Forms.TextBox>().Single();
            var updateActions = updateLayout.Controls.OfType<System.Windows.Forms.FlowLayoutPanel>().Single();
            if (updateText.Text != "Sample change" ||
                (updateDialog.AcceptButton as System.Windows.Forms.Button)?.DialogResult != System.Windows.Forms.DialogResult.No ||
                !updateActions.Controls.OfType<System.Windows.Forms.Button>().Any(button =>
                    button.DialogResult == System.Windows.Forms.DialogResult.Yes &&
                    button.Text == (english ? "Yes, download and install" : "Tak, pobierz i zainstaluj")))
                throw new Exception("Okno aktualizacji nie pokazuje zmian lub nie wybiera bezpiecznej opcji domyślnej.");
        }
        englishField.SetValue(form, originalEnglish);
        var applySettings = typeof(TunerForm).GetMethod("ApplySettings", flags)!;
        var applyView = typeof(TunerForm).GetMethod("ApplyViewUI", flags)!;
        var consonance = (System.Windows.Forms.ComboBox)typeof(TunerForm).GetField("_consonance", flags)!.GetValue(form)!;
        var automaticUpdates = (System.Windows.Forms.CheckBox)typeof(TunerForm).GetField("_automaticUpdates", flags)!.GetValue(form)!;
        var updateMinutes = (EditableNumber)typeof(TunerForm).GetField("_updateMinutes", flags)!.GetValue(form)!;
        var forkTap = (System.Windows.Forms.CheckBox)typeof(TunerForm).GetField("_forkTap", flags)!.GetValue(form)!;
        automaticUpdates.Checked = false;
        // A profile switch must end an existing capture/cycle before changing methods.
        // This capture object has no driver handle: this checks lifecycle, not hardware.
        var inactiveCapture = new Microphone();
        typeof(TunerForm).GetField("_microphone", flags)!.SetValue(form, inactiveCapture);
        var practiceTimer = (System.Windows.Forms.Timer)typeof(TunerForm).GetField("_practiceTimer", flags)!.GetValue(form)!;
        practiceTimer.Start();
        applySettings.Invoke(form, [new Preferences { Method = TuningMethod.HybridSpeakers, AutomaticUpdates = false,
            CheckCalibratorOnStartup = false }]);
        if (practiceTimer.Enabled || typeof(TunerForm).GetField("_microphone", flags)!.GetValue(form) is not null)
            throw new Exception("Profil pozostawił aktywny poprzedni cykl mikrofonu.");
        method.SelectedIndex = 1;
        autoStrike.Checked = false;
        form.Show();
        // Process the queued Shown event before other test profiles replace the startup options.
        Application.DoEvents();
        tabs.SelectedIndex = 0;
        instrument.SelectedIndex = 0;
        typeof(TunerForm).GetMethod("SelectTarget", flags)!.Invoke(form, [67]);
        target.Focus();
        foreach (var navigation in new[] { (System.Windows.Forms.Keys.Down, 69), (System.Windows.Forms.Keys.Up, 67), (System.Windows.Forms.Keys.Right, 68), (System.Windows.Forms.Keys.Left, 66) })
        {
            object?[] arrowArgs = [System.Windows.Forms.Message.Create(IntPtr.Zero, 0, IntPtr.Zero, IntPtr.Zero), navigation.Item1];
            if ((bool)processCmdKey.Invoke(form, arrowArgs)! != true || (int)typeof(TunerForm).GetField("_targetMidi", flags)!.GetValue(form)! != navigation.Item2)
                throw new Exception("Strzałki nie zachowują kroku ton/półton na zamkniętej liście.");
        }
        CurrentReleaseChecks.Run(form);
        ReleaseRegression.Navigation(form);
        ReleaseRegression.ForkConfiguration(form);
        foreach (TunerView mode in Enum.GetValues<TunerView>())
        {
            applySettings.Invoke(form, [new Preferences { Method = TuningMethod.Electronic, View = mode,
                AutomaticUpdates = false, UpdateMinutes = 17, Instrument = InstrumentKind.Piano, TargetMidi = 60 }]);
            if (octave.Visible != (mode == TunerView.Beginner) || octave.Items.Count != 9 || updateTimer.Enabled || updateMinutes.Value != 17 || updateMinutes.Enabled)
                throw new Exception("Widoczność listy oktaw lub wyłączenie aktualizacji nie działa.");
        }
        consonance.SelectedIndex = 1;
        var receivePair = typeof(TunerForm).GetMethod("ReceiveIntervalNote", flags)!;
        receivePair.Invoke(form, [261.625565]);
        receivePair.Invoke(form, [391.995436]);
        var resultBox = (System.Windows.Forms.TextBox)typeof(TunerForm).GetField("_result", flags)!.GetValue(form)!;
        if (!resultBox.Text.Contains("0.89", StringComparison.Ordinal) && !resultBox.Text.Contains("0,89", StringComparison.Ordinal))
            throw new Exception("Sekwencyjny pomiar C–G nie pokazuje szacowanych dudnień.");
        receivePair.Invoke(form, [261.625565]);
        target.SelectedIndex += 1;
        if (typeof(TunerForm).GetField("_lowerIntervalFrequency", flags)!.GetValue(form) is not null)
            throw new Exception("Zmiana celu zachowała dolny dźwięk starego współbrzmienia.");
        automaticUpdates.Checked = true;
        updateMinutes.Value = 23;
        if (updateTimer.Interval != 23 * 60000 || !updateTimer.Enabled)
            throw new Exception("Odstęp aktualizacji nie zmienia działającego timera.");
        automaticUpdates.Checked = false;
        foreach (TuningMethod mode in Enum.GetValues<TuningMethod>())
        {
            applySettings.Invoke(form, [new Preferences { Method = mode, AutomaticUpdates = false,
                Consonance = Consonance.Octave, ForkTapAdvance = true, Instrument = InstrumentKind.Piano }]);
            if (method.SelectedIndex != (int)mode || consonance.SelectedIndex != 2 || !octave.Visible ||
                forkTap.Visible != (mode != TuningMethod.Electronic))
                throw new Exception("Nowa metoda lub ustawienia współbrzmienia nie pojawiają się w interfejsie.");
        }
        bool disabledNetwork = false;
        form.CheckUpdatesAsync(true, () => { disabledNetwork = true; return Task.FromResult<ReleaseInfo?>(null); }).GetAwaiter().GetResult();
        if (disabledNetwork) throw new Exception("Wyłączone aktualizacje nadal odpytują sieć.");
        applySettings.Invoke(form, [originalSettings]);
        form.Hide();
        // Four audio buffers (~0.34 s) must suffice, even at low playing level.
        // Use electronic mode explicitly: the preceding real fork shortcut test now
        // correctly opens a reference-decay guard, which must not apply to this input test.
        applySettings.Invoke(form, [new Preferences { Method = TuningMethod.Electronic, AutomaticUpdates = false }]);
        var processFrame = typeof(TunerForm).GetMethod("ProcessFrameAt", flags)!;
        var resetResult = typeof(TunerForm).GetMethod("ResetResult", flags)!;
        var measuredSession = (NoteSession)typeof(TunerForm).GetField("_session", flags)!.GetValue(form)!;
        typeof(TunerForm).GetField("_doubleStrikeEnabled", flags)!.SetValue(form, false);
        typeof(TunerForm).GetField("_visualEnabled", flags)!.SetValue(form, false);
        typeof(TunerForm).GetField("_minimumRms", flags)!.SetValue(form, 0.008);
        resetResult.Invoke(form, null);
        short[] quietTone = Tone(440, 48000, 16384).Select(sample => (short)(sample * 0.04 + 2000)).ToArray();
        for (int i = 0; i < 4; i++)
            processFrame.Invoke(form, [quietTone.AsSpan(i * 4096, 4096).ToArray(), start.AddMilliseconds(i * 85)]);
        double? shortResult = measuredSession.Observe(false, null, start.AddMilliseconds(900));
        if (shortResult is null || Math.Abs(shortResult.Value - 440) > 1)
            throw new Exception("Krótki, cichy dźwięk nie uzyskał trzech pomiarów.");
        populateChoices.Invoke(form, [new Preferences { Instrument = InstrumentKind.Piano, TargetMidi = 67 }]);
        measuredSession.Reset();
        for (int i = 0; i < 3; i++) measuredSession.Observe(true, 440, start.AddMilliseconds(i * 85));
        typeof(TunerForm).GetField("_ignoreUntil", flags)!.SetValue(form, start.AddSeconds(10));
        target.SelectedIndex = target.SelectedIndex == 1 ? 2 : 1;
        processFrame.Invoke(form, [new short[4096], start.AddMilliseconds(900)]);
        if (measuredSession.Observe(false, null, start.AddSeconds(2)) is not null ||
            (DateTime)typeof(TunerForm).GetField("_ignoreUntil", flags)!.GetValue(form)! != DateTime.MinValue)
            throw new Exception("Zmiana celu pozostawiła poprzednią nutę lub blokadę mikrofonu.");
        populateChoices.Invoke(form, [originalSettings]);
        applyLanguage.Invoke(form, null);
        _ = form.Handle;
        updateTimer.Start();
        bool wasClosed = false;
        form.FormClosed += (_, _) => wasClosed = true;
        object?[] quitArgs = [System.Windows.Forms.Message.Create(IntPtr.Zero, 0, IntPtr.Zero, IntPtr.Zero),
            System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Q];
        if ((bool)processCmdKey.Invoke(form, quitArgs)! != true || !wasClosed || !form.IsDisposed)
            throw new Exception("Ctrl+Q nie zamknął programu normalną ścieżką.");
        bool networkCalledAfterClose = false;
        form.CheckUpdatesAsync(true, () => { networkCalledAfterClose = true; return Task.FromResult<ReleaseInfo?>(null); }).GetAwaiter().GetResult();
        if (networkCalledAfterClose) throw new Exception("Sprawdzanie ruszyło po zamknięciu programu.");
    }
    catch (Exception error) { uiError = error; }
});
uiThread.SetApartmentState(ApartmentState.STA);
uiThread.Start();
uiThread.Join();
if (uiError is not null) throw new Exception("Kontrola interfejsu nie powiodła się.", uiError);
await ReleaseRegression.UpdateFiles();
if (args.Contains("--github-probe", StringComparer.Ordinal))
{
    ReleaseInfo? release = await Updater.FindNewReleaseAsync();
    if (release is null) throw new Exception("Publiczne API GitHub nie wskazało nowszego wydania.");
    using var checksumResponse = await Updater.GetWithRetryAsync(new HttpClient(), release.Checksum);
    string publicHash = Updater.ParseChecksum(await checksumResponse.Content.ReadAsStringAsync());
    Console.WriteLine($"GitHub updater probe: {release.Version}; EXE SHA-256 {publicHash}");
    if (args.Contains("--download-probe", StringComparer.Ordinal))
    {
        string downloaded = await Updater.DownloadVerifiedAsync(release);
        string verifyDirectory = Path.Combine(Environment.CurrentDirectory, "dist", "verify-updater");
        Directory.CreateDirectory(verifyDirectory);
        string copy = Path.Combine(verifyDirectory, $"Stroik-{release.Version}.exe");
        File.Copy(downloaded, copy, true);
        Directory.Delete(Path.GetDirectoryName(downloaded)!, true);
        using var copiedFile = File.OpenRead(copy);
        Console.WriteLine($"Verified download: {new FileInfo(copy).Length} bytes; {Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(copiedFile))}");
    }
}Console.WriteLine("Wszystkie kontrole pomiaru zakończone poprawnie.");

static short[] Tone(double frequency, int sampleRate, int length)
{
    var samples = new short[length];
    for (int i = 0; i < length; i++)
    {
        double t = (double)i / sampleRate;
        double value = 0.45 * Math.Sin(2 * Math.PI * frequency * t)
                     + 0.15 * Math.Sin(4 * Math.PI * frequency * t);
        samples[i] = (short)Math.Round(value * short.MaxValue);
    }
    return samples;
}

sealed class SequenceHandler(params HttpStatusCode[] statuses) : HttpMessageHandler
{
    internal int Calls { get; private set; }
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        int index = Math.Min(Calls++, statuses.Length - 1);
        return Task.FromResult(new HttpResponseMessage(statuses[index])
        {
            Content = new StringContent("{}"),
            RequestMessage = request
        });
    }
}
