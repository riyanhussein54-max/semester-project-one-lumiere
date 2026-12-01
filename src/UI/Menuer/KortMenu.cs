public static class KortMenu
{

    public static void VisMenu(SpilStyrer spilStyrer, Verden verden)
    {
        Console.Clear();

        LokationType?[,] kortLayout =
        {
            { null,   null,                      null,                        LokationType.Kontor,     null,                    null },
            { null,   null,                      LokationType.Elgiganten,     LokationType.NørreGade,  LokationType.ZehrasHjem, null },
            { null,   LokationType.LuciusHjem,   LokationType.VesterGade,     LokationType.Centrum,    LokationType.ØsterGade,  LokationType.HaraldNyborg },
            { null,   null,                      LokationType.ParkingsPlads,  LokationType.SønderGade, LokationType.IvanasHjem, null },
            { null,   null,                      null,                        LokationType.Park,       null,                    null },
        };

        int rækker = kortLayout.GetLength(0);
        int søjler = kortLayout.GetLength(1);
        const string tomBoks = "                 ";
        const ConsoleColor aktivFarve = ConsoleColor.Green;

        Console.Write("Du er her: ");
        Color.WriteLine($"■ {FormaterLokationsNavn(spilStyrer.NuværendeLokation.Type)}", aktivFarve);

        for (int i = 0; i < rækker; i++)
        {
            for (int j = 0; j < søjler; j++)
            {
                LokationType? type = kortLayout[i, j];
                if (type != null)
                {
                    bool erHer = type == spilStyrer.NuværendeLokation.Type;
                    bool erLåst = verden.HentLokation(type.Value).ErLåst;
                    ConsoleColor farve = erHer ? aktivFarve : erLåst ? ConsoleColor.DarkGray : ConsoleColor.White;
                    Color.Write("┌───────────────┐", farve);
                }
                else
                {
                    Console.Write(tomBoks);
                }

                if (j < søjler - 1)
                {
                    Console.Write("  ");
                }
            }
            Console.WriteLine();

            for (int j = 0; j < søjler; j++)
            {
                LokationType? type = kortLayout[i, j];

                if (type != null)
                {
                    Lokation lok = verden.HentLokation(type.Value);
                    string visningsNavn = FormaterLokationsNavn(type.Value);
                    bool erHer = type == spilStyrer.NuværendeLokation.Type;
                    bool erLåst = lok.ErLåst;
                    ConsoleColor farve = erHer ? aktivFarve : erLåst ? ConsoleColor.DarkGray : ConsoleColor.White;
                    Color.Write($"│ {visningsNavn.PadRight(13)} │", farve);

                    if (j < søjler - 1)
                    {
                        bool harØstUdgang = lok.HentUdgang(Retning.Øst) != null;
                        Console.Write(harØstUdgang ? "──" : "  ");
                    }
                }
                else
                {
                    Console.Write(tomBoks);
                    if (j < søjler - 1)
                    {
                        Console.Write("  ");
                    }
                }
            }
            Console.WriteLine();

            for (int j = 0; j < søjler; j++)
            {
                LokationType? type = kortLayout[i, j];
                if (type != null)
                {
                    bool erHer = type == spilStyrer.NuværendeLokation.Type;
                    bool erLåst = verden.HentLokation(type.Value).ErLåst;
                    ConsoleColor farve = erHer ? aktivFarve : erLåst ? ConsoleColor.DarkGray : ConsoleColor.White;
                    Color.Write("└───────────────┘", farve);
                }
                else
                {
                    Console.Write(tomBoks);
                }

                if (j < søjler - 1)
                {
                    Console.Write("  ");
                }
            }
            Console.WriteLine();

            if (i < rækker - 1)
            {
                for (int j = 0; j < søjler; j++)
                {
                    LokationType? type = kortLayout[i, j];
                    bool harSydUdgang = type != null && verden.HentLokation(type.Value).HentUdgang(Retning.Syd) != null;

                    Console.Write(harSydUdgang ? "        │        " : tomBoks);
                    if (j < søjler - 1)
                    {
                        Console.Write("  ");
                    }
                }
                Console.WriteLine();
            }
        }

        Console.WriteLine("\n[Esc] Tilbage   ");
        while (true)
        {
            ConsoleKey tast = Console.ReadKey(true).Key;
            if (tast == ConsoleKey.Escape || tast == ConsoleKey.M)
            {
                return;
            }
        }
    }

    private static string FormaterLokationsNavn(LokationType type) => type switch
    {
        LokationType.NørreGade => "Nørregade",
        LokationType.VesterGade => "Vestergade",
        LokationType.ØsterGade => "Østergade",
        LokationType.SønderGade => "Søndergade",
        LokationType.ZehrasHjem => "Zehras Hjem",
        LokationType.LuciusHjem => "Lucius Hjem",
        LokationType.IvanasHjem => "Ivanas Hjem",
        LokationType.ParkingsPlads => "P-plads",
        LokationType.HaraldNyborg => "Harald Nyborg",
        _ => type.ToString()
    };
}
