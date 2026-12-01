public static class OpgaveMenu
{
    /// <summary>
    /// Viser detaljer om spillerens aktiv opgave
    /// </summary>
    public static void VisMenu(SpilStyrer spilStyrer)
    {
        Console.Clear();

        int maxLength = 49;

        string opgaveBeskrivelse = spilStyrer.NuværendeOpgave?.Beskrivelse ?? "Ingen aktuelle opgaver.";
        string formattedBeskrivelse = opgaveBeskrivelse.PadLeft((maxLength + opgaveBeskrivelse.Length) / 2).PadRight(maxLength);

        Console.WriteLine(
            $"""
            ┌──────────────────── [Opgave] ───────────────────┐
            │                                                 │
            │{formattedBeskrivelse}│
            │                                                 │
            ├─────────────────────────────────────────────────┤
            │ [Esc] Tilbage                                   │
            └─────────────────────────────────────────────────┘
            """
        );

        while (true)
        {
            ConsoleKey tast = Console.ReadKey(true).Key;
            if (tast == ConsoleKey.Escape || tast == ConsoleKey.O)
            {
                return;
            }
        }
    }
}
