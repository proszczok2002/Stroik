using Stroik;

internal static class CalibratorSessionChecks
{
    internal static void Run()
    {
        using var fixture = new PortablePreferencesChecks.Fixture();
        Directory.CreateDirectory(fixture.ProgramDirectory);
        const int selectedNote = 69;
        const int factoryNote = 108;
        var activeTone = new ForkTone(143, 78, 56);
        var editedTone = new ForkTone(85, 49, 37);
        var active = new ForkCalibration { Version = 2, Notes = new() { [selectedNote] = activeTone } };

        var session = CalibratorSession.Create(fixture.ProgramDirectory, active);
        var canceled = CalibratorSession.Create(fixture.ProgramDirectory, null);
        if (session.Id == canceled.Id) throw new Exception("Calibrator sessions must be independent.");

        string expectedExecutable = Path.Combine(fixture.ProgramDirectory, CalibratorUpdater.ExecutableName);
        File.WriteAllText(expectedExecutable, "Fixture for building the process arguments; never launched.");
        var start = session.LaunchInfo("fr", selectedNote);
        if (!string.Equals(start.FileName, expectedExecutable, StringComparison.OrdinalIgnoreCase) || start.UseShellExecute ||
            !string.Equals(start.WorkingDirectory, fixture.ProgramDirectory, StringComparison.OrdinalIgnoreCase) ||
            !start.ArgumentList.SequenceEqual(new[] { "--stroik-session", session.Id, "fr", "69" }))
            throw new Exception("Calibrator must launch the sibling EXE and pass the session, locale and selected note as separate arguments.");

        var editor = CalibratorSession.Open(fixture.ProgramDirectory, session.Id);
        var draft = editor.ReadInput();
        if (draft.Notes[selectedNote] != activeTone || session.ReadResult() is not null)
            throw new Exception("Opening the calibrator did not load a copy of the active preset without applying it.");
        if (ForkCalibration.Effective(draft, factoryNote) != ForkCalibration.Effective(null, factoryNote))
            throw new Exception("Unmodified notes must still use the factory preset.");
        draft.Notes[selectedNote] = editedTone;
        if (editor.ReadInput().Notes[selectedNote] != activeTone || active.Notes[selectedNote] != activeTone ||
            session.ReadResult() is not null)
            throw new Exception("Editing the draft changed the active calibration before Apply.");

        var defaultDraft = CalibratorSession.Open(fixture.ProgramDirectory, canceled.Id).ReadInput();
        var factoryTone = ForkCalibration.Effective(null, factoryNote);
        if (defaultDraft.Notes.Count != 0 || factoryTone == ForkTone.Default ||
            ForkCalibration.Effective(defaultDraft, factoryNote) != factoryTone)
            throw new Exception("A session without custom calibration must start from the factory preset.");
        defaultDraft.Notes[selectedNote] = editedTone;
        if (canceled.ReadResult() is not null)
            throw new Exception("Cancel must leave the session without a result even when a draft was edited.");

        editor.WriteResult(draft);
        if (session.ReadResult()?.Notes.GetValueOrDefault(selectedNote) != editedTone ||
            canceled.ReadResult() is not null || active.Notes[selectedNote] != activeTone)
            throw new Exception("Apply did not transfer only the selected session's result.");

        draft.Notes[selectedNote] = new ForkTone(85, 151, 37);
        try
        {
            editor.WriteResult(draft);
            throw new Exception("Invalid calibration was accepted as an Apply result.");
        }
        catch (InvalidDataException) { }
        if (session.ReadResult()?.Notes.GetValueOrDefault(selectedNote) != editedTone)
            throw new Exception("A rejected result replaced the previously verified result.");

        try
        {
            CalibratorSession.Open(fixture.ProgramDirectory, "not-a-session-id");
            throw new Exception("An invalid calibrator session ID was accepted.");
        }
        catch (InvalidDataException) { }

        string data = PortableData.DataDirectory(fixture.ProgramDirectory);
        string path = Directory.GetDirectories(data, session.Id, SearchOption.AllDirectories).Single();
        string canceledPath = Directory.GetDirectories(data, canceled.Id, SearchOption.AllDirectories).Single();
        TuningFiles.Write(Path.Combine(canceledPath, "result.json"), draft);
        try
        {
            canceled.ReadResult();
            throw new Exception("Stroik read an invalid calibration from the editor.");
        }
        catch (InvalidDataException) { }
        canceled.Cleanup();
        if (Directory.Exists(canceledPath) || session.ReadResult()?.Notes.GetValueOrDefault(selectedNote) != editedTone)
            throw new Exception("Cleaning up a canceled session affected another editor.");
        session.Cleanup();
        if (Directory.Exists(path))
            throw new Exception("Apply left its temporary session in the portable folder.");

        Console.WriteLine("Calibrator: portable launch arguments, active/factory presets, detached drafts, Apply, cancel and cleanup OK.");
    }
}
