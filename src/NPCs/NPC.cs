public class NPC
{
    private NPCType _person;

    public NPC(
        NPCType person,
        int række,
        int søjle,
        Begivenhed? begivenhed = null,
        Genstand? genstand = null)
    {
        _person = person;
        Position = (række, søjle);
        Begivenhed = begivenhed;
        Genstand = genstand;
        OpgaveFuldført = false;

    }

    public Begivenhed? Begivenhed { get; }
    public Genstand? Genstand { get; private set; }
    public (int række, int søjle) Position { get; set; }
    public string Navn => _person.ToString();
    public bool OpgaveFuldført { get; set; }

    public void FuldførOpgave()
    {
        OpgaveFuldført = true;
    }
    public void FjerneGenstand()
    {
        Genstand = null;
    }
}
