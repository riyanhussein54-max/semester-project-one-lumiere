public class NPC
{
    private NPCType _person;
    private Genstand? _genstand;
    public NPC(NPCType person, int række, int søjle, Begivenhed? begivenhed = null, Genstand? genstand = null)
    {
        _person = person;
        _genstand = genstand;
        Position = (række, søjle);
        Begivenhed = begivenhed;
        OpgaveFuldført = false;
        GenstandErGivet = false;
    }

    public Begivenhed Begivenhed { get; }
    public (int række, int søjle) Position { get; set; }
    public string Navn => _person.ToString();
    public Genstand? SpillerFåGenstandFraNpc => _genstand;
    public bool OpgaveFuldført { get; set; }

    public void FuldførOpgave()
    {
        OpgaveFuldført = true;
    }
    public bool GenstandErGivet { get; set; }
    public void GenstandenErGivet()
    {
        GenstandErGivet = true;
    }
}
