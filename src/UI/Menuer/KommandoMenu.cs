public static class KommandoMenu
{
    public static void VisMenu()
    {
        Console.Clear();
        Console.WriteLine(
            $"""
            ┌──────────────────── [Hjælp] ────────────────────┐ ┌─── [Symboler] ───┐
            │ WASD, Piletaster ______________ Bevæg spilleren │ │ & = Dig          │
            │ E, Enter ____________________ Interager med NPC │ │ # = Indgang      │
            │ M ________________________________ Åben minimap │ │ ¤ = Genstand     │
            │ I _________________________________ Åben rygsæk │ │ % = Objekt       │
            │ O ________________________________ Åben opgaver │ │ @ = NPC          │
            │ H _____________________________ Åben hjælpemenu │ └──────────────────┘
            │ R _____________________________ Skjul hjælpebar │
            │ Q, Esc _________________________ Forlad spillet │
            ├─────────────────────────────────────────────────┤
            │ Tryk på en valgfri knap for at fortsætte...     │
            └─────────────────────────────────────────────────┘
            """
        );
    }
}
