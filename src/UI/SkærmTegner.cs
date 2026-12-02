/// <summary>
/// Håndterer tegning af spillets brugerflade, herunder informationer og koordinatsystem.
/// </summary>
public class SkærmTegner
{
    /// <summary>
    /// Opdaterer og tegner hele spilskærmen baseret på spillets aktuelle tilstand
    /// </summary>
    public static void TegnSkærm(SpilStyrer spilStyrer)
    {
        Console.Clear();
        string opgaveNavn = spilStyrer.NuværendeOpgave?.Titel ?? "Ingen";
        TegnTopPanel(spilStyrer, opgaveNavn);
        Console.WriteLine();
        TegnKoordinatSystem(spilStyrer.NuværendeLokation.Gitter, spilStyrer);
        NPC? npc = spilStyrer.HentNærliggendeNPC();

        if (spilStyrer.SenestOpsamletGenstand != null)
        {
            Console.WriteLine();
            TegnBeskedBoks($"Du lagde {spilStyrer.SenestOpsamletGenstand.Navn.ToLower()} i rygsækken");
            return;
        }

        if (spilStyrer.SenestModtagetGenstand != null)
        {
            Console.WriteLine();
            TegnBeskedBoks($"Du har modtaget {spilStyrer.SenestModtagetGenstand.Navn.ToLower()} fra {npc?.Navn}");
            return;
        }

        if (spilStyrer.SenesteInteraktionsBesked != null)
        {
            Console.WriteLine();
            TegnBeskedBoks(spilStyrer.SenesteInteraktionsBesked);
            return;
        }

        if (spilStyrer.LåstDørLokation != null)
        {
            Console.WriteLine();
            TegnBeskedBoks($"Indgangen til {spilStyrer.LåstDørLokation.Navn} er låst");
            return;
        }

        if (spilStyrer.SenestOplåsteLokationer.Count > 0)
        {
            Console.WriteLine();
            string navne = string.Join(", ", spilStyrer.SenestOplåsteLokationer.Select(lokation => lokation.Navn));
            TegnBeskedBoks($"Du låste op for: {navne}!");
            return; // Lappe løsning for at undgå at fejlen med at flere besked bokse spawner på en gang
        }

        if (npc?.Begivenhed != null)
        {
            Console.WriteLine();
            TegnBeskedBoks("Tryk på [Enter] for at interagere");
            return;
        }
    }

    private static void TegnTopPanel(SpilStyrer spilStyrer, string opgaveNavn)
    {
        string lys = $"{spilStyrer.Lysforurening}%";
        string lokation = spilStyrer.NuværendeLokation.Navn;
        string tid = spilStyrer.NuværendeTid.ToString();

        string fagTekst = spilStyrer.NuværendeOpgave?.Fagbeskrivelse ?? "";

        bool aktivOpgave = spilStyrer.NuværendeOpgave != null && !string.IsNullOrWhiteSpace(fagTekst);

        const int fagTekstBredde = 46; // Indre tekstbredde i fagboksen
        const int fagIndreBredde = fagTekstBredde + 2; // 48 tegn (1 mellemrum i hver side)
        List<string> fagLinjer = OpdelTekstILinjer(fagTekst, fagTekstBredde);
        string FåFagLinje(int i) => (i >= 0 && i < fagLinjer.Count) ? fagLinjer[i] : "";

        string fagBund = aktivOpgave
            ? $"  └{new string('─', fagIndreBredde)}┘"
            : "";

        List<string> venstreLinjer =
        [
            FormaterStatusLinje("Tidspunkt", tid),
                    FormaterStatusLinje("Lysforurening", lys),
                    FormaterStatusLinje("Lokation", lokation),
                    FormaterStatusLinje("Opgave", opgaveNavn),
                ];

        venstreLinjer.Add("├──────────────────────────────────────────────────┤");
        venstreLinjer.Add("│ [WASD] Bevæg   [M] Minimap   [H] Hjælp           │");
        venstreLinjer.Add("└──────────────────────────────────────────────────┘");

        TegnStatusTop();
        if (aktivOpgave)
        {
            TegnFagTop(fagIndreBredde);
        }
        Console.WriteLine();

        const int antalFagTekstLinjer = 9;
        int totalRækker = aktivOpgave
            ? Math.Max(venstreLinjer.Count, antalFagTekstLinjer + 1)
            : venstreLinjer.Count;

        string tomVenstre = new string(' ', 52);

        for (int i = 0; i < totalRækker; i++)
        {
            string venstre = i < venstreLinjer.Count ? venstreLinjer[i] : tomVenstre;
            Console.Write(venstre);

            if (aktivOpgave)
            {
                if (i < antalFagTekstLinjer)
                {
                    Console.Write($"  │ {FåFagLinje(i),-fagTekstBredde} │");
                }
                else if (i == antalFagTekstLinjer)
                {
                    Console.Write(fagBund);
                }
            }

            Console.WriteLine();
        }
    }

    private static List<string> OpdelTekstILinjer(string tekst, int maxBredde)
    {
        List<string> linjer = new();
        if (string.IsNullOrWhiteSpace(tekst))
        {
            return linjer;
        }

        string[] ord = tekst.Split(' ');
        string nuværendeLinje = "";

        for (int i = 0; i < ord.Length; i++)
        {
            string etOrd = ord[i];
            if ((nuværendeLinje + etOrd).Length > maxBredde)
            {
                linjer.Add(nuværendeLinje.TrimEnd());
                nuværendeLinje = "";
            }
            nuværendeLinje += etOrd + " ";
        }

        if (!string.IsNullOrWhiteSpace(nuværendeLinje))
        {
            linjer.Add(nuværendeLinje.TrimEnd());
        }

        return linjer;
    }

    /// <summary>
    /// Her udregner vi automatisk antallet af punktummer, så linjen altid er præcis 52 tegn bred
    ///
    /// Math.Max bruges i tilfældet af at opgave-stringen bliver for lang, som kan crashe spillet
    /// </summary>
    private static string FormaterStatusLinje(string label, string værdi)
    {
        int indreBredde = 48; // 50 minus 1 mellemrum i hver side
        int antalPrikker = Math.Max(2, indreBredde - label.Length - værdi.Length - 2);
        string prikker = new string('.', antalPrikker);
        return $"│ {label} {prikker} {værdi} │";
    }

    private static void TegnStatusTop()
    {
        Console.Write("┌──────────────────── [");
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Status");
        Console.ResetColor();
        Console.Write("] ────────────────────┐");
    }

    private static void TegnFagTop(int fagIndreBredde)
    {
        string titel = "Fagligt Info";
        string rammeTitel = $" [{titel}] ";
        int venstreStreg = (fagIndreBredde - rammeTitel.Length) / 2;
        int højreStreg = fagIndreBredde - rammeTitel.Length - venstreStreg;

        Console.Write($"  ┌{new string('─', venstreStreg)} [");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write(titel);
        Console.ResetColor();
        Console.Write($"] {new string('─', højreStreg)}┐");
    }

    private static void TegnKoordinatSystem(FeltType[,] gitterRamme, SpilStyrer spilStyrer)
    {
        int rækker = gitterRamme.GetLength(0);
        int søjler = gitterRamme.GetLength(1);

        // Centrerer gitteret automatisk under Status-boksen (52 tegn bred)
        int gitterVisuelBredde = søjler * 2;
        int venstreMargin = Math.Max(2, (52 - gitterVisuelBredde) / 2);
        string indrykning = new string(' ', venstreMargin);

        for (int række = 0; række < rækker; række++)
        {
            Console.Write(indrykning);
            for (int søjle = 0; søjle < søjler; søjle++)
            {
                if (spilStyrer.ErSpillerPå(række, søjle))
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write(" &");
                    Console.ResetColor();
                    continue;
                }

                switch (gitterRamme[række, søjle])
                {
                    case FeltType.Dør:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write(" #");
                        Console.ResetColor();
                        break;
                    case FeltType.Genstand:
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(" ¤");
                        Console.ResetColor();
                        break;
                    case FeltType.Objekt:
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write(" %");
                        Console.ResetColor();
                        break;
                    case FeltType.NPC:
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.Write(" @");
                        Console.ResetColor();
                        break;
                    case FeltType.Væg:
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write(" #");
                        Console.ResetColor();
                        break;
                    case FeltType.Gulv:
                    default:
                        Console.Write(" ·");
                        break;
                }
            }
            Console.WriteLine();
        }
    }

    private static void TegnBeskedBoks(string besked)
    {
        Console.WriteLine("┌──────────────────────────────────────────────────┐");
        // FIX: Er det nødvendigt med char array?
        foreach (char[] linje in besked.Chunk(48))
        {
            Console.WriteLine($"│ {new string(linje),-48} │");
        }
        Console.WriteLine("└──────────────────────────────────────────────────┘");
    }

    public static bool TegnObjektInteraktionBoks(Objekt objekt)
    {
        // 0 = Handling og 1 = Annuller
        int valgtIndex = 0;
        int venstreBredde = Math.Max(19, objekt.Navn.Length + 4);
        int højreBredde = Math.Max(21, objekt.HandlingsTekst.Length + 7);

        string venstreStreg = new string('─', venstreBredde);
        string højreStreg = new string('─', højreBredde);
        string venstreMellemrum = new string(' ', venstreBredde + 1);

        int startY = Console.CursorTop + 1;

        while (true)
        {
            Console.SetCursorPosition(0, startY);

            string markør0 = valgtIndex == 0 ? ">" : " ";
            string markør1 = valgtIndex == 1 ? ">" : " ";

            string linje0 = $" {markør0} {objekt.HandlingsTekst}".PadRight(højreBredde);
            string linje1 = $" {markør1} Annuller".PadRight(højreBredde);

            Console.WriteLine($"┌{venstreStreg}┬{højreStreg}┐");
            Console.WriteLine($"│ {objekt.Navn.PadRight(venstreBredde - 1)}│{linje0}│");
            Console.WriteLine($"└{venstreStreg}┤{linje1}│");
            Console.WriteLine($"{venstreMellemrum}└{højreStreg}┘");

            ConsoleKey tast = Console.ReadKey(true).Key;
            switch (tast)
            {
                case ConsoleKey.UpArrow:
                case ConsoleKey.W:
                    valgtIndex = 0;
                    break;
                case ConsoleKey.DownArrow:
                case ConsoleKey.S:
                    valgtIndex = 1;
                    break;
                case ConsoleKey.Enter:
                    return valgtIndex == 0;
                case ConsoleKey.Escape:
                    return false;
            }
        }
    }
}
