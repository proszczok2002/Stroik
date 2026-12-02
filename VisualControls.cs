using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace Stroik;

internal static class ScreenReaderDetector
{
    // SPI_GETSCREENREADER is incomplete (Windows Narrator does not set it).
    // Known process names are a best-effort supplement, never a replacement for the manual option.
    internal static bool IsActive()
    {
        if (SystemParametersInfo(0x0046, 0, out bool active, 0) && active) return true;
        foreach (string name in new[] { "nvda", "Narrator", "jfw", "jfw64" })
        {
            try
            {
                Process[] processes = Process.GetProcessesByName(name);
                bool found = processes.Length > 0;
                foreach (Process process in processes) process.Dispose();
                if (found) return true;
            }
            catch (Exception error) when (error is System.ComponentModel.Win32Exception or InvalidOperationException) { }
        }
        return false;
    }

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SystemParametersInfo(uint action, uint param,
        [MarshalAs(UnmanagedType.Bool)] out bool result, uint flags);
}

internal sealed class PitchMeter : Control
{
    private double? _cents;
    private string _language = "pl";
    internal void SetLanguage(bool english) => SetLanguage(english ? "en" : "pl");
    internal void SetLanguage(string language) { _language = language; Invalidate(); }

    internal PitchMeter()
    {
        Height = 92;
        MinimumSize = new Size(220, 92);
        DoubleBuffered = true;
        TabStop = false;
    }

    internal void SetReading(double? cents)
    {
        _cents = cents;
        if (Visible) Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        float left = 25, right = Width - 25, center = (left + right) / 2;
        float y = Height * 0.55f;
        using var axis = new Pen(ForeColor, 2);
        using var good = new Pen(Color.ForestGreen, 6);
        using var marker = new Pen(_cents is >= -5 and <= 5 ? Color.LimeGreen : Color.OrangeRed, 5);
        e.Graphics.DrawLine(axis, left, y, right, y);
        e.Graphics.DrawLine(good, center - 8, y, center + 8, y);
        e.Graphics.DrawLine(axis, center, y - 17, center, y + 18);
        if (_cents is double cents)
        {
            float x = center + (float)Math.Clamp(cents / 50, -1, 1) * (right - left) / 2;
            e.Graphics.DrawLine(marker, x, y - 23, x, y + 23);
        }
        string caption = _cents is double value
            ? UiLanguages.Format(_language, $"Na żywo: {value:+0.0;-0.0;0.0} centów", $"Live: {value:+0.0;-0.0;0.0} cents")
            : UiLanguages.Get(_language, "Zagraj jeden dźwięk", "Play one note");
        TextRenderer.DrawText(e.Graphics, caption, Font, new Rectangle(5, 0, Width - 10, 30),
            ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(e.Graphics, "−50", Font, new Point((int)left - 10, Height - 22), ForeColor);
        TextRenderer.DrawText(e.Graphics, "+50", Font, new Point((int)right - 25, Height - 22), ForeColor);
    }
}

internal abstract class TuningDiagram : Control
{
    protected double? Cents { get; set; }
    protected double Tolerance { get; set; } = 5;
    internal Color Highlight => Cents is double value
        ? Math.Abs(value) <= Tolerance ? Color.ForestGreen : Color.Firebrick
        : Color.DeepSkyBlue;

    protected TuningDiagram()
    {
        DoubleBuffered = true;
        TabStop = false;
        AccessibleRole = AccessibleRole.Graphic;
    }
}

internal sealed class KeyboardDiagram : TuningDiagram
{
    private int _midi = NoteCatalog.DefaultMidi;
    internal void SetReading(double? cents, double tolerance) { Cents = cents; Tolerance = tolerance; Invalidate(); }
    internal KeyboardDiagram()
    {
        Height = 110;
        MinimumSize = new Size(220, 110);
    }

    internal void SelectNote(int midi)
    {
        if (midi is >= NoteCatalog.LowestMidi and <= NoteCatalog.HighestMidi) _midi = midi;
        if (Visible) Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        int firstC = Math.Clamp(_midi / 12 * 12 - 12, 12, 96);
        float whiteWidth = (Width - 12f) / 14f;
        float top = 5, bottom = Height - 8;
        int[] whitePitches = [0, 2, 4, 5, 7, 9, 11];
        using var whiteBrush = new SolidBrush(Color.White);
        using var blackBrush = new SolidBrush(Color.FromArgb(24, 24, 24));
        using var outline = new Pen(Color.Gray);
        using var dot = new SolidBrush(Highlight);
        for (int octave = 0; octave < 2; octave++)
            for (int i = 0; i < 7; i++)
            {
                int midi = firstC + octave * 12 + whitePitches[i];
                float x = 6 + (octave * 7 + i) * whiteWidth;
                var rect = new RectangleF(x, top, whiteWidth, bottom - top);
                e.Graphics.FillRectangle(midi == _midi ? dot : whiteBrush, rect);
                e.Graphics.DrawRectangle(outline, x, top, whiteWidth, bottom - top);
                if (midi == _midi)
                    e.Graphics.FillEllipse(dot, x + whiteWidth / 2 - 6, bottom - 27, 12, 12);
            }
        int[] blackPitches = [1, 3, 6, 8, 10];
        int[] afterWhite = [0, 1, 3, 4, 5];
        for (int octave = 0; octave < 2; octave++)
            for (int i = 0; i < 5; i++)
            {
                int midi = firstC + octave * 12 + blackPitches[i];
                float width = whiteWidth * 0.62f;
                float x = 6 + (octave * 7 + afterWhite[i] + 1) * whiteWidth - width / 2;
                var rect = new RectangleF(x, top, width, (bottom - top) * 0.62f);
                e.Graphics.FillRectangle(midi == _midi ? dot : blackBrush, rect);
                if (midi == _midi)
                    e.Graphics.FillEllipse(dot, x + width / 2 - 5, top + 21, 10, 10);
            }
    }
}

internal sealed class StringDiagram : TuningDiagram
{
    private const float CanvasWidth = 490, CanvasHeight = 178;
    private InstrumentKind _instrument;
    private UkuleleTuning _ukulele;
    private int _midi = -1;
    private string _language = "pl";

    internal StringDiagram()
    {
        Height = 178;
        MinimumSize = new Size(220, 178);
    }

    internal void Configure(InstrumentKind instrument, UkuleleTuning ukulele, int target, string language)
    {
        _instrument = instrument;
        _ukulele = ukulele;
        _language = language;
        _midi = target;
        Invalidate();
    }

    internal void SetReading(int target, double? cents, double tolerance)
    {
        _midi = target;
        Cents = cents;
        Tolerance = tolerance;
        Invalidate();
    }

    // Positions are indexed from ceiling to floor, like InstrumentCatalog.Strings.
    // Swapping G and A changes their pitches, not the physical string-to-peg connection.
    internal static PointF PegPosition(InstrumentKind instrument, int index, int count) => instrument switch
    {
        InstrumentKind.Ukulele or InstrumentKind.Violin =>
            new(index is 0 or 3 ? 136 : 74, index < 2 ? 43 : 109),
        InstrumentKind.Bass => new(151 - index * 36, 43),
        _ => new(150 - Math.Min(index, count - 1 - index) * 40, index < count / 2 ? 43 : 109)
    };

    internal static bool UkuleleTurnClockwise(int stringNumber, bool raisePitch) => (stringNumber <= 2) == raisePitch;

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        IReadOnlyList<OpenString> strings = InstrumentCatalog.Strings(_instrument, _ukulele);
        if (strings.Count == 0) return;
        Graphics g = e.Graphics;
        float scale = Math.Min(Width / CanvasWidth, Height / CanvasHeight);
        g.TranslateTransform((Width - CanvasWidth * scale) / 2, (Height - CanvasHeight * scale) / 2);
        g.ScaleTransform(scale, scale);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var surface = new SolidBrush(Color.FromArgb(224, 192, 154));
        using var edge = new Pen(Color.FromArgb(97, 72, 54), 1.5f);
        using var fret = new Pen(Color.FromArgb(166, 126, 91));
        using var label = new SolidBrush(ForeColor);
        using var centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var font = new Font(Font.FontFamily, 12, GraphicsUnit.Pixel);
        DrawInstrument(g, surface, edge, fret);

        int selected = -1;
        for (int i = 0; i < strings.Count; i++)
        {
            if (strings[i].Midi == _midi) selected = i;
            DrawStringAndPeg(i, false);
        }
        if (selected >= 0)
        {
            DrawStringAndPeg(selected, true);
            OpenString active = strings[selected];
            string note = NoteCatalog.Spoken(active.Midi, _language);
            string instruction;
            if (Cents is double cents && Math.Abs(cents) > Tolerance)
            {
                bool raise = cents < 0;
                instruction = raise ? T("Podwyższ dźwięk", "Raise the pitch") : T("Obniż dźwięk", "Lower the pitch");
                if (_instrument == InstrumentKind.Ukulele)
                {
                    bool clockwise = UkuleleTurnClockwise(active.Number, raise);
                    instruction += " · " + (clockwise
                        ? T("zgodnie z ruchem wskazówek zegara", "clockwise")
                        : T("przeciwnie do ruchu wskazówek zegara", "counterclockwise"));
                    PointF peg = PegPosition(_instrument, selected, strings.Count);
                    DrawTurnArrow(g, peg, clockwise);
                }
            }
            else if (Cents.HasValue) instruction = T("Dobrze", "In tune");
            else instruction = T("Zagraj tę strunę", "Play this string");

            g.DrawString(UiLanguages.Format(_language, $"Struna {active.Number}", $"String {active.Number}") +
                " · " + note + " · " + instruction, font, label, new RectangleF(0, 149, CanvasWidth, 28), centered);
        }
        else
            g.DrawString(T("Zagraj pustą strunę", "Play an open string"), font, label,
                new RectangleF(0, 149, CanvasWidth, 28), centered);

        void DrawStringAndPeg(int index, bool active)
        {
            OpenString open = strings[index];
            PointF peg = PegPosition(_instrument, index, strings.Count);
            bool upperPeg = peg.Y < 76;
            Color color = active ? Highlight : Color.FromArgb(80, 63, 53);
            using var line = new Pen(color, active ? 3f : 1f);
            using var pegBrush = new SolidBrush(active ? color : Color.FromArgb(155, 123, 94));
            float y = 76 + (index - (strings.Count - 1) / 2f) * 6;
            g.DrawLines(line, [peg, new PointF(182, y), new PointF(415, y)]);
            g.FillEllipse(pegBrush, peg.X - 7, peg.Y - 6, 14, 12);
            g.DrawEllipse(edge, peg.X - 7, peg.Y - 6, 14, 12);
            string pitch = NoteCatalog.Pitch(open.Midi % 12, _language);
            g.DrawString(open.Number + " " + pitch, font, label,
                new RectangleF(peg.X - 30, upperPeg ? 7 : 124, 60, 19), centered);
        }
    }

    private void DrawInstrument(Graphics g, Brush surface, Pen edge, Pen fret)
    {
        PointF[] neck = [new(30, 48), new(157, 50), new(185, 59), new(292, 55),
            new(292, 97), new(185, 93), new(157, 102), new(30, 104)];
        g.FillPolygon(surface, neck);
        g.DrawPolygon(edge, neck);
        using var detail = new SolidBrush(edge.Color);
        using var body = new GraphicsPath();
        bool violin = _instrument == InstrumentKind.Violin;
        float waist = violin ? 67 : _instrument == InstrumentKind.Bass ? 62 : 54;
        body.StartFigure();
        body.AddBezier(273, 76, 268, 28, 311, 16, 337, 38);
        body.AddBezier(337, 38, 365, waist, 366, 20, 408, 18);
        body.AddBezier(408, 18, 497, 10, 499, 142, 408, 134);
        body.AddBezier(408, 134, 366, 132, 365, 152 - waist, 337, 114);
        body.AddBezier(337, 114, 311, 136, 268, 124, 273, 76);
        body.CloseFigure();
        g.FillPath(surface, body);
        g.DrawPath(edge, body);
        if (!violin)
            foreach (int x in new[] {195, 215, 234, 252, 268, 282, 295, 308})
                g.DrawLine(fret, x, 59, x, 93);
        if (_instrument is InstrumentKind.Guitar or InstrumentKind.Ukulele)
        {
            g.FillEllipse(detail, 342, 56, 40, 40);
            g.DrawEllipse(fret, 338, 52, 48, 48);
        }
        else if (violin)
        {
            g.DrawArc(edge, 364, 37, 21, 14, 10, 205);
            g.DrawArc(edge, 364, 101, 21, 14, 190, 205);
        }
        else
        {
            g.FillRectangle(detail, 365, 56, 12, 40);
            g.FillRectangle(detail, 386, 56, 12, 40);
        }
        g.DrawLine(edge, 182, 59, 182, 93);
        g.FillRectangle(detail, 413, 56, 8, 40);
    }

    private void DrawTurnArrow(Graphics g, PointF peg, bool clockwise)
    {
        using var stroke = new Pen(ForeColor, 1.7f) { EndCap = LineCap.ArrowAnchor };
        g.DrawArc(stroke, peg.X - 13, peg.Y - 12, 26, 24, clockwise ? 202 : 518, clockwise ? 304 : -304);
    }

    private string T(string pl, string en) => UiLanguages.Get(_language, pl, en);
}
