namespace Stroik;

internal enum PianoOrder { Ascending, CenteredFifths, Custom }

internal static class TuningPlan
{
    internal static int Center(int pianoKeys) => pianoKeys == 85 ? 67 : 69;
    internal static int Highest(int pianoKeys) => NoteCatalog.LowestMidi + pianoKeys - 1;

    internal static IReadOnlyList<int> Build(int anchor, PianoOrder order, int customInterval = 10, int pianoKeys = 88)
    {
        int highest = order == PianoOrder.Ascending ? NoteCatalog.HighestMidi : Highest(pianoKeys);
        if (anchor < NoteCatalog.LowestMidi || anchor > highest)
            throw new ArgumentOutOfRangeException(nameof(anchor));
        if (order == PianoOrder.Ascending)
            return Enumerable.Range(anchor, NoteCatalog.HighestMidi - anchor + 1).ToArray();

        int width = order switch
        {
            PianoOrder.CenteredFifths => 7,
            PianoOrder.Custom when customInterval is >= 1 and <= 87 => customInterval,
            _ => throw new ArgumentOutOfRangeException(nameof(order))
        };
        var notes = new List<int> { anchor };
        int maxOffset = Math.Max(highest - anchor, anchor - NoteCatalog.LowestMidi);
        for (int first = 1; first <= maxOffset; first += width)
        {
            for (int offset = first; offset < first + width && anchor - offset >= NoteCatalog.LowestMidi; offset++)
                notes.Add(anchor - offset);
            for (int offset = first; offset < first + width && anchor + offset <= highest; offset++)
                notes.Add(anchor + offset);
        }
        return notes;
    }

    internal static int? Next(int anchor, int current, PianoOrder order, int highest = NoteCatalog.HighestMidi)
        => Move(anchor, current, order, 1, highest);
    internal static int? Move(int anchor, int current, PianoOrder order, int direction, int highest = NoteCatalog.HighestMidi,
        int customInterval = 10, int pianoKeys = 88)
    {
        if (direction is not (-1 or 1)) throw new ArgumentOutOfRangeException(nameof(direction));
        IReadOnlyList<int> notes = Build(anchor, order, customInterval, pianoKeys);
        int index = -1;
        for (int i = 0; i < notes.Count; i++) if (notes[i] == current) { index = i; break; }
        if (index >= 0)
            for (int next = index + direction; next >= 0 && next < notes.Count; next += direction)
                if (notes[next] <= highest) return notes[next];
        return null;
    }
}

internal static class KeyboardGuide
{
    private static readonly string[] Polish =
    [
        "biały klawisz bezpośrednio przed grupą dwóch czarnych",
        "pierwszy czarny klawisz w grupie dwóch",
        "biały klawisz między dwoma czarnymi w grupie dwóch",
        "drugi czarny klawisz w grupie dwóch",
        "biały klawisz bezpośrednio za grupą dwóch czarnych",
        "biały klawisz bezpośrednio przed grupą trzech czarnych",
        "pierwszy czarny klawisz w grupie trzech",
        "biały klawisz między pierwszym a drugim czarnym klawiszem w grupie trzech",
        "drugi czarny klawisz w grupie trzech",
        "biały klawisz między drugim a trzecim czarnym klawiszem w grupie trzech",
        "trzeci czarny klawisz w grupie trzech",
        "biały klawisz bezpośrednio za grupą trzech czarnych"
    ];
    private static readonly string[] English =
    [
        "white key immediately before a group of two black keys",
        "first black key in a group of two",
        "white key between the two black keys in a group of two",
        "second black key in a group of two",
        "white key immediately after a group of two black keys",
        "white key immediately before a group of three black keys",
        "first black key in a group of three",
        "white key between the first and second black keys in a group of three",
        "second black key in a group of three",
        "white key between the second and third black keys in a group of three",
        "third black key in a group of three",
        "white key immediately after a group of three black keys"
    ];
    internal static string Position(int midi, bool english) => (english ? English : Polish)[midi % 12];
    internal static string Position(int midi, string language) => UiLanguages.Get(language, Polish[midi % 12], English[midi % 12]);
    internal static string Describe(int midi, string language) => NoteCatalog.Label(midi, language) + ": " + Position(midi, language) + ".";
    internal static string Describe(int midi, bool english) =>
        english ? $"{NoteCatalog.Label(midi, true)}: {English[midi % 12]}." :
                  $"{NoteCatalog.Label(midi, false)}: {Polish[midi % 12]}.";
}
