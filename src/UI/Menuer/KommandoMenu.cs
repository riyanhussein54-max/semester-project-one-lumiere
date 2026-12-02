public static class KommandoMenu
{
    public static void VisMenu()
    {
        Console.Clear();
        Console.WriteLine(
            $"""
            ┌──────────────────── [Hjælp] ────────────────────┐  ┌─── [Symboler] ───┐
            │ WASD, Piletaster ______________ Bevæg spilleren │  │ & = Dig          │
            │ Enter _______________________________ Interager │  │ # = Indgang      │
            │ M ________________________________ Åben minimap │  │ ¤ = Genstand     │
            │ I _________________________________ Åben rygsæk │  │ % = Objekt       │
            │ O ________________________________ Åben opgaver │  │ @ = NPC          │
            │ H _____________________________ Åben hjælpemenu │  └──────────────────┘
            │ Esc, Q _________________________ Afslut spillet │
            ├─────────────────────────────────────────────────┤
            │ [Esc] Tilbage                                   │
            └─────────────────────────────────────────────────┘
            """
        );

        while (true)
        {
            ConsoleKey tast = Console.ReadKey(true).Key;
            if (tast == ConsoleKey.Escape || tast == ConsoleKey.H)
            {
                return;
            }
        }
    }
}
