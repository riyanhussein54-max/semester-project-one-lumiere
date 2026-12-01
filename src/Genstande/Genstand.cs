/// <summary>
/// Genstand-klassen repræsenterer ting (items), som findes i spilverdenen.
/// </summary>
public class Genstand
{
    public Genstand(
        GenstandType type,
        int række,
        int søjle,
        string beskrivelse,
        string? handlingsTekst = null,
        string? aktiveretBesked = null)
    {
        Beskrivelse = beskrivelse;
        Position = (række, søjle);
        Type = type;
        HandlingsTekst = handlingsTekst;
        AktiveretBesked = aktiveretBesked;
    }

    public string Beskrivelse { get; private set; }
    public GenstandType Type { get; private set; }
    public (int række, int søjle) Position { get; set; }
    public string Navn => Type.ToString();

    public string? HandlingsTekst { get; }
    public string? AktiveretBesked { get; }
    public bool ErAktiveret { get; private set; }
    public bool KanAktiveres => HandlingsTekst != null && !ErAktiveret;

    public void Aktiver() => ErAktiveret = true;

    public Genstand Kopier() => new Genstand(
        type: Type,
        række: Position.række,
        søjle: Position.søjle,
        Beskrivelse
    );
}
