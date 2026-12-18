using System.Runtime.InteropServices;

namespace Stroik;

// SAPI stays on the UI's STA. Speak is asynchronous; completion is polled without blocking it.
internal sealed class SpeechOutput : IDisposable
{
    private dynamic? _voice;
    private int _volume = 100;
    internal int Volume
    {
        get => _volume;
        set
        {
            _volume = Math.Clamp(value, 0, 100);
            if (_volume == 0) Stop();
        }
    }

    internal string? LastError { get; private set; }
    internal bool IsSpeaking
    {
        get { try { return _voice is not null && !(bool)_voice.WaitUntilDone(0); } catch { return false; } }
    }
    internal bool Speak(string text, bool english) => Speak(text, english ? "en" : "pl");
    internal bool Speak(string text, string language)
    {
        if (Volume == 0)
        {
            LastError = null;
            return true;
        }
        try
        {
            if (_voice is null)
            {
                Type type = Type.GetTypeFromProgID("SAPI.SpVoice") ?? throw new InvalidOperationException("SAPI voice unavailable");
                _voice = Activator.CreateInstance(type)!;
            }
            dynamic choices = _voice.GetVoices("Language=" + UiLanguages.Culture(language).LCID.ToString("x"), "");
            try { if (choices.Count > 0) _voice.Voice = choices.Item(0); }
            finally { Marshal.ReleaseComObject(choices); }
            _voice.Volume = Volume;
            _voice.Speak(text, 1 | 2 | 16); // asynchronous, purge previous, plain text
            LastError = null;
            return true;
        }
        catch (Exception error) { LastError = error.Message; return false; }
    }
    internal void Stop() { try { _voice?.Speak("", 1 | 2 | 16); } catch { } }
    public void Dispose()
    {
        Stop();
        if (_voice is not null) { Marshal.ReleaseComObject(_voice); _voice = null; }
    }
}
