using System.Diagnostics;

namespace Stroik;

// Each editor window receives its own snapshot and can return a result only by applying it.
internal sealed class CalibratorSession
{
    internal const string ExecutableName = "Stroik-Kalibrator.exe";
    internal const string LaunchArgument = "--stroik-session";
    private const string Format = "stroik-fork-calibration";
    private readonly string _programDirectory;
    private readonly string _directory;
    internal string Id { get; }
    private string InputPath => Path.Combine(_directory, "input.json");
    internal string ResultPath => Path.Combine(_directory, "result.json");

    private CalibratorSession(string programDirectory, string id)
    {
        _programDirectory = programDirectory;
        Id = id;
        _directory = Path.Combine(SessionRoot(programDirectory), id);
    }

    private static string SessionRoot(string directory) =>
        Path.Combine(PortableData.DataDirectory(directory), "calibrator-sessions");

    internal static CalibratorSession Create(string programDirectory, ForkCalibration? input)
    {
        PortableData.EnsureDataDirectory(PortableData.DataDirectory(programDirectory));
        PortableData.EnsureDataDirectory(SessionRoot(programDirectory));
        var session = new CalibratorSession(programDirectory, Guid.NewGuid().ToString("N"));
        PortableData.EnsureDataDirectory(session._directory);
        try
        {
            var snapshot = input ?? new ForkCalibration();
            snapshot.Validate();
            TuningFiles.Write(session.InputPath, snapshot);
            return session;
        }
        catch
        {
            session.Cleanup();
            throw;
        }
    }

    internal static CalibratorSession Open(string programDirectory, string id)
    {
        if (!Guid.TryParseExact(id, "N", out Guid sessionId))
            throw new InvalidDataException("Invalid calibrator session ID.");
        var session = new CalibratorSession(programDirectory, sessionId.ToString("N"));
        session.CheckDirectory();
        return session;
    }

    internal ProcessStartInfo LaunchInfo(string locale, int midi)
    {
        string path = Path.Combine(_programDirectory, ExecutableName);
        PortableData.RejectLinksUnder(_programDirectory, path);
        var info = new ProcessStartInfo(path) { UseShellExecute = false, WorkingDirectory = _programDirectory };
        info.ArgumentList.Add(LaunchArgument);
        info.ArgumentList.Add(Id);
        info.ArgumentList.Add(locale);
        info.ArgumentList.Add(midi.ToString(System.Globalization.CultureInfo.InvariantCulture));
        return info;
    }

    internal ForkCalibration ReadInput() => ReadSnapshot(InputPath);

    internal ForkCalibration? ReadResult()
    {
        CheckDirectory();
        try { return ReadSnapshot(ResultPath); }
        catch (FileNotFoundException) { return null; }
    }

    internal void WriteResult(ForkCalibration result)
    {
        CheckDirectory();
        result.Validate();
        TuningFiles.Write(ResultPath, result);
    }

    internal void Cleanup()
    {
        try
        {
            CheckDirectory();
            File.Delete(InputPath);
            File.Delete(ResultPath);
            Directory.Delete(_directory);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
    }

    private void CheckDirectory() => PortableData.RejectLinksUnder(_programDirectory, _directory);

    private ForkCalibration ReadSnapshot(string path)
    {
        PortableData.RejectLinksUnder(_programDirectory, path);
        var calibration = TuningFiles.Read<ForkCalibration>(path, Format);
        calibration.Validate();
        return calibration;
    }
}
