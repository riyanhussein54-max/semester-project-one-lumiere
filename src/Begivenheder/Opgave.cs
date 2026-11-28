public class Opgave
{
    public Opgave(
        string titel,
        string beskrivelse,
        int lysforureningReduktion = 15,
        bool kræverAktiveretGenstand = false,
        GenstandType? påkrævetGenstand = null,
        ObjektType? påkrævetObjekt = null,
        LokationType[]? låsOpLokationer = null,
        bool løsesVedSamtale = false,
        Genstand? opgavePremie = null,
        string fagbeskrivelse = "")
    {
        Titel = titel;
        Beskrivelse = beskrivelse;
        LysforureningReduktion = lysforureningReduktion;
        KræverAktiveretGenstand = kræverAktiveretGenstand;
        PåkrævetGenstand = påkrævetGenstand;
        PåkrævetObjekt = påkrævetObjekt;
        LåsOpLokationer = låsOpLokationer ?? [];
        LøsesVedSamtale = løsesVedSamtale;
        OpgavePremie = opgavePremie;
        Fagbeskrivelse = fagbeskrivelse;
    }

    public string Titel { get; }
    public string Beskrivelse { get; }
    public string Fagbeskrivelse { get; }
    public int LysforureningReduktion { get; }
    public bool KræverAktiveretGenstand { get; }
    public bool ErFuldført { get; private set; }
    public bool LøsesVedSamtale { get; }
    public LokationType[] LåsOpLokationer { get; }
    public ObjektType? PåkrævetObjekt { get; }
    public GenstandType? PåkrævetGenstand { get; }
    public Genstand? OpgavePremie { get; }

    public void MarkerSomFuldført() => ErFuldført = true;

    public bool HarGenstandTilOpgave(Spiller spiller)
    {
        if (PåkrævetGenstand == null)
        {
            return false;
        }

        //
        Genstand? genstand = spiller.HentRygsækIndhold()
                .FirstOrDefault(g => g.Type == PåkrævetGenstand.Value);

        if (genstand == null)
        {
            return false;
        }

        return !KræverAktiveretGenstand || genstand.ErAktiveret;
    }
}
