public static class OpgaveMenu
{
    /// <summary>
    /// Viser detaljer om spillerens aktiv opgave
    /// </summary>
    public static void VisMenu(SpilStyrer spilStyrer)
    {
        Console.Clear();

        int maxLength = 49;

        string opgaveTitel = spilStyrer.NuværendeOpgave?.Titel ?? "";
        string formattedTitle = opgaveTitel.PadLeft((maxLength + opgaveTitel.Length) / 2).PadRight(maxLength);

        string opgaveBeskrivelse = spilStyrer.NuværendeOpgave?.Beskrivelse ?? "Ingen aktuelle opgaver.";
        string formattedBeskrivelse = opgaveBeskrivelse.PadLeft((maxLength + opgaveBeskrivelse.Length) / 2).PadRight(maxLength);

        Console.WriteLine(
            $"""
            ┌──────────────────── [Opgave] ───────────────────┐
            │                                                 │
            │{formattedTitle}│
            │{formattedBeskrivelse}│
            │                                                 │
            ├─────────────────────────────────────────────────┤
            │ Tryk på en valgfri knap for at fortsætte...     │
            └─────────────────────────────────────────────────┘
            """
        );
    }
}
