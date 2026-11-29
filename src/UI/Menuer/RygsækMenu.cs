public static class RygsækMenu
{

    /// <summary>
    /// Viser spillerens inventory/rygsæks indhold ved at trykke på I-knappen.
    /// </summary>
    public static void VisMenu(Spiller spiller)
    {
        IReadOnlyList<Genstand> genstande = spiller.HentRygsækIndhold();

        if (genstande.Count == 0)
        {
            Console.Clear();
            Console.WriteLine(
                """
                ┌──────────────────── [Rygsæk] ────────────────────┐
                │                                                  │
                │                 Rygsækken er tom                 │
                │                                                  │
                ├──────────────────────────────────────────────────┤
                │ [Esc] Tilbage                                    │
                └──────────────────────────────────────────────────┘
                """
            );
            while (Console.ReadKey(true).Key != ConsoleKey.Escape) { }
            return;
        }

        int valgtGenstandIndex = 0;
        bool iHandlingsMenu = false;
        int valgtHandlingIndex = 0;
        string? feedbackTekst = null;

        while (true)
        {
            Console.Clear();
            Genstand valgtGenstand = genstande[valgtGenstandIndex];

            List<string> handlinger = new();
            if (valgtGenstand.KanAktiveres)
            {
                handlinger.Add(valgtGenstand.HandlingsTekst!);
            }
            handlinger.Add("Inspicer");
            handlinger.Add("Annuler");

            if (valgtHandlingIndex >= handlinger.Count)
            {
                valgtHandlingIndex = 0;
            }

            int højreBredde = iHandlingsMenu
                ? handlinger.Max(h => h.Length) + 6
                : 0;
            string højreTop = iHandlingsMenu ? $" ┌{new string('─', højreBredde)}┐" : "";
            string højreBund = iHandlingsMenu ? $" └{new string('─', højreBredde)}┘" : "";

            Console.WriteLine($"┌──────────────────── [Rygsæk] ────────────────────┐{højreTop}");

            int antalRækker = iHandlingsMenu
                ? Math.Max(genstande.Count, handlinger.Count)
                : genstande.Count;

            for (int række = 0; række < antalRækker; række++)
            {
                if (række < genstande.Count)
                {
                    Genstand genstand = genstande[række];
                    bool erValgt = række == valgtGenstandIndex;

                    Console.Write("│ ");
                    if (erValgt && iHandlingsMenu)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkGray;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write($"  {genstand.Navn}".PadRight(48));
                        Console.ResetColor();
                    }
                    else
                    {
                        string pil = erValgt ? ">" : " ";
                        Console.Write($"{pil} {genstand.Navn}".PadRight(48));
                    }
                    Console.Write(" │");
                }
                else if (række == genstande.Count)
                {
                    Console.Write("├──────────────────────────────────────────────────┤");
                }
                else if (række == genstande.Count + 1)
                {
                    Console.Write("│ [Esc] Tilbage   [Enter] Vælg                     │");
                }
                else if (række == genstande.Count + 2)
                {
                    Console.Write("└──────────────────────────────────────────────────┘");
                }
                else
                {
                    Console.Write(new string(' ', 52));
                }

                if (iHandlingsMenu)
                {
                    if (række < handlinger.Count)
                    {
                        string højrePil = række == valgtHandlingIndex ? ">" : " ";
                        string højreTekst = $" {højrePil} {handlinger[række]}".PadRight(højreBredde);
                        Console.Write($" │{højreTekst}│");
                    }
                    else if (række == handlinger.Count)
                    {
                        Console.Write(højreBund);
                    }
                }

                Console.WriteLine();
            }

            if (antalRækker <= genstande.Count)
            {
                string bundEfter = (iHandlingsMenu && antalRækker == handlinger.Count) ? højreBund : "";
                Console.WriteLine($"├──────────────────────────────────────────────────┤{bundEfter}");
                Console.WriteLine("│ [Esc] Tilbage   [Enter] Vælg                     │");
                Console.WriteLine("└──────────────────────────────────────────────────┘");
            }
            else if (antalRækker == genstande.Count + 1)
            {
                Console.WriteLine("│ [Esc] Tilbage   [Enter] Vælg                     │");
                Console.WriteLine("└──────────────────────────────────────────────────┘");
            }
            else if (antalRækker == genstande.Count + 2)
            {
                Console.WriteLine("└──────────────────────────────────────────────────┘");
            }

            if (feedbackTekst != null)
            {
                Console.WriteLine();
                TypeWriter.PrintLine(feedbackTekst);
                feedbackTekst = null;
            }

            ConsoleKey tast = Console.ReadKey(true).Key;
            if (!iHandlingsMenu)
            {
                switch (tast)
                {
                    case ConsoleKey.UpArrow:
                    case ConsoleKey.W:
                        valgtGenstandIndex = (valgtGenstandIndex - 1 + genstande.Count) % genstande.Count;
                        break;
                    case ConsoleKey.DownArrow:
                    case ConsoleKey.S:
                        valgtGenstandIndex = (valgtGenstandIndex + 1) % genstande.Count;
                        break;
                    case ConsoleKey.Enter:
                    case ConsoleKey.E:
                        iHandlingsMenu = true;
                        valgtHandlingIndex = 0;
                        break;
                    case ConsoleKey.Escape:
                    case ConsoleKey.I:
                        return;
                }
            }
            else
            {
                switch (tast)
                {
                    case ConsoleKey.UpArrow:
                    case ConsoleKey.W:
                        valgtHandlingIndex = (valgtHandlingIndex - 1 + handlinger.Count) % handlinger.Count;
                        break;
                    case ConsoleKey.DownArrow:
                    case ConsoleKey.S:
                        valgtHandlingIndex = (valgtHandlingIndex + 1) % handlinger.Count;
                        break;
                    case ConsoleKey.Escape:
                        iHandlingsMenu = false;
                        break;
                    case ConsoleKey.Enter:
                    case ConsoleKey.E:
                        string valgtHandling = handlinger[valgtHandlingIndex];
                        if (valgtHandling == "Annuler")
                        {
                            iHandlingsMenu = false;
                        }
                        else if (valgtHandling == "Inspicer")
                        {
                            feedbackTekst = valgtGenstand.Beskrivelse;
                        }
                        else if (valgtHandling == valgtGenstand.HandlingsTekst)
                        {
                            valgtGenstand.Aktiver();
                            feedbackTekst = valgtGenstand.AktiveretBesked ?? "Aktiveret!";
                            valgtHandlingIndex = 0;
                        }
                        break;
                }
            }
        }
    }

}
