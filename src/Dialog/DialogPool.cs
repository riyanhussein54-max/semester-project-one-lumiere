public static class DialogPool
{
    public static Begivenhed OpretBegivenhedIvana()
    {
        Opgave opgave = new Opgave(
            titel: "Introduktion",
            beskrivelse: "Få redegørende information fra Ivana",
            lysforureningReduktion: 0,
            låsOpLokationer: [LokationType.NørreGade, LokationType.ZehrasHjem],
            løsesVedSamtale: true,
            fagbeskrivelse: "d."
        );

        Dictionary<DialogTilstand, Replik[]> dialog = new()
        {
            [DialogTilstand.FørOpgave] =
            [
                new Replik("*tager cigaretten ud af munden*", Følelse.ØjneLukket),
                new Replik("Godmorgen, mit navn er Ivana.", Følelse.Glad),
                new Replik("Jeg er her for at hjælpe dig i gang med dit eventyr.", Følelse.Neutral),
                new Replik("Som du ved er vores by præget af lysforurening.", Følelse.Overrasket),
                new Replik("Jeg beder dig nu om at hjælpe 5 personer, som er mest udsat for lysforurening.", Følelse.Neutral),
                new Replik("Tryk [M] for at åbne minimappet. Det kan hjælpe dig med at finde rundt i byen.", Følelse.Frygt),
                new Replik("Tryk [Enter] for at interagere med NPC og store objekter på jorden. Det kommer du til at gøre meget brug af på dit eventyr.", Følelse.Overrasket),
                new Replik("Finder du en lille genstand på jorden, er det bedst at samle den op. Genstande kan bruges til at løse specifikke opgaver.", Følelse.Træt),
                new Replik("Nogle rum kan være låste. For at tilgå disse, skal du løse en specifik opgave.", Følelse.Neutral),
                new Replik("Hvis du bliver i tvivl om noget, kan du altid komme tilbage til mig. Så skal jeg nok gentage mig selv.", Følelse.Frygt),
                new Replik("Ellers kan du trykke [H] for at tilgå din hjælpemenu.", Følelse.Overrasket),
                new Replik("Byen har desperat brug for din hjælp.", Følelse.Frygt),
                new Replik("Du er den skarpeste ingeniør.", Følelse.Smirk),
                new Replik("Held og lykke.", Følelse.Glad),
            ],
            [DialogTilstand.OpgaveFuldført] =
            [
                new Replik("Tryk [M] for at åbne minimappet. Det kan hjælpe dig med at finde rundt i byen.", Følelse.Frygt),
                new Replik("Tryk [Enter] for at interagere med NPC og objekter. Det kommer du til at gøre meget brug af på dit eventyr.", Følelse.Overrasket),
                new Replik("Finder du en genstand på jorden, er det bedst at samle den op. Genstande kan bruges til at løse specifikke opgaver.", Følelse.Træt),
                new Replik("Nogle rum kan være låste. For at tilgå disse, skal du løse en specifik opgave.", Følelse.Neutral),
                new Replik("Hvis du bliver i tvivl om noget, kan du altid komme tilbage til mig. Så skal jeg nok gentage mig selv.", Følelse.Frygt),
                new Replik("Ellers kan du trykke [H] for at tilgå din hjælpemenu.", Følelse.Overrasket),
                new Replik("Held og lykke.", Følelse.Glad),
            ],
            [DialogTilstand.EnAndenPersonsOpgaveErAktiv] =
            [
                new Replik("Farvel", Følelse.Neutral)
            ]
        };

        return new Begivenhed(dialog, opgave);
    }

    public static Begivenhed OpretBegivenhedZehra()
    {
        Opgave opgave = new(
            titel: "Vidunderbarnet",
            beskrivelse: "Skru ned for lyset inde på Zehras værelse",
            lysforureningReduktion: 20,
            påkrævetObjekt: ObjektType.LysdæmperKontakt,
            låsOpLokationer: [LokationType.Kontor, LokationType.Elgiganten],
            fagbeskrivelse: "Belysningsstyrke måles i lux. Jo højere lux, jo kraftigere lys. Skarp kunstig belysning kan give ubehag, sanseoverstimulering og koncentrationsbesvær hos følsomme børn, mens dæmpet belysning skaber roligere omgivelser."
        );

        Dictionary<DialogTilstand, Replik[]> dialog = new()
        {
            [DialogTilstand.FørOpgave] =
            [
                new Replik("Mit navn er Zehra.", Følelse.Neutral),
                new Replik("Jeg er et 2-årigt vidunderbarn, der er kognitivt begavet.", Følelse.Tåre),
                new Replik("Lysstyrken på mit værelse er alt for høj, når både loftlyset og dagslyset er her.", Følelse.Frygt),
                new Replik("Skarpt kunstigt lys overstimulerer min hjerne, så jeg ikke kan tænke klart.", Følelse.KedAfDet),
                new Replik("Dæmpet belysning giver ro til nervesystemet, især for børn på min alder.", Følelse.Tåre),
                new Replik("Vil du være sød at skrue ned for lysstyrken?", Følelse.Græder)
            ],
            [DialogTilstand.OpgaveAktiv] =
            [
                new Replik("Vil du være sød at skrue ned for lysstyrken?", Følelse.Tåre),
                new Replik("Lysstyrken på mit værelse er alt for høj, når både loftlyset og dagslyset er her.", Følelse.KedAfDet),
                new Replik("Skarpt kunstigt lys overstimulerer min hjerne, så jeg ikke kan tænke klart.", Følelse.Tåre),
                new Replik("Dæmpet lys beroliger mig, især for børn på min alder, der hurtigt kan blive overvældet af for høj lysstyrke.", Følelse.Græder),
            ],
            [DialogTilstand.OpgaveFuldført] =
            [
                new Replik("TUSIND TAK! Det var lige præcis det, jeg havde brug for!", Følelse.Glad),
                new Replik("Ej periodddd.", Følelse.Overrasket),
                new Replik("Nu er der kun det rolige, naturlige dagslys fra vinduet tilbage.", Følelse.Glad),
            ],
            [DialogTilstand.EnAndenPersonsOpgaveErAktiv] =
            [
                new Replik("Du ser ud til at have travlt. Kom tilbage, når du har tid!", Følelse.Neutral)
            ]
        };

        return new Begivenhed(dialog, opgave);
    }

    public static Begivenhed OpretBegivenhedMuhsin()
    {
        Opgave opgave = new Opgave(
            titel: "Lorte lys",
            beskrivelse: "Hjælp Muhsin med at skifte sin elpære",
            lysforureningReduktion: 20,
            påkrævetGenstand: GenstandType.Elpære,
            låsOpLokationer: [LokationType.VesterGade, LokationType.LuciusHjem, LokationType.ParkingsPlads],
            fagbeskrivelse: "For svagt lys og dårlig farvegengivelse (CRI) på kontoret sænker energien og arbejdsglæden. Forskning viser, at lav belysningskvalitet øger stress og udmattelse, mens dagslyslignende lys styrker trivsel, døgnrytme og hjernens signalstoffer."
        );

        Dictionary<DialogTilstand, Replik[]> dialog = new()
        {
            [DialogTilstand.FørOpgave] =
            [
                new Replik("Mit navn er Muhsin.", Følelse.Neutral),
                new Replik("Jeg er en stresset kontorarbejder.", Følelse.Frygt),
                new Replik("Det her fucking lortelokale er så elendigt belyst!", Følelse.MegetSur),
                new Replik("Jeg bliver helt deprimeret af at sidde herinde hele dagen.", Følelse.KedAfDet),
                new Replik("Farvegengivelsen på min nuværende elpære er helt elendig.", Følelse.Neutral),
                new Replik("Jeg ku' virkelig godt trænge til en ny elpære...", Følelse.Træt),
                new Replik("Gad vide hvor man kan skaffe en ny elpære?", Følelse.Frygt),
            ],
            [DialogTilstand.OpgaveAktiv] =
            [
                new Replik("Jeg har stadig brug for en ny elpære...", Følelse.Træt),
                new Replik("Måske har de en i Elgiganten?", Følelse.Frygt),
            ],
            [DialogTilstand.OpgaveFuldført] =
            [
                new Replik("Damn tak bro, den her elpære er meget bedre!", Følelse.Glad),
                new Replik("Du får en scone som belønning.", Følelse.Glad),
            ],
            [DialogTilstand.EnAndenPersonsOpgaveErAktiv] =
            [
                new Replik("Farvel", Følelse.Neutral)
            ]
        };

        return new Begivenhed(dialog, opgave);
    }

    public static Begivenhed OpretBegivenhedLucius()
    {
        Opgave opgave = new Opgave(
            titel: "Lektielæsning",
            beskrivelse: "Tænd lampen inde på Lucius værelse",
            lysforureningReduktion: 20,
            påkrævetObjekt: ObjektType.LuciusLampe,
            låsOpLokationer: [LokationType.ØsterGade, LokationType.IvanasHjem],
            fagbeskrivelse: "Synssansen bruger øjens nervesystem til at danne billeder og registrere lys, som styrer kroppens døgnrytme, hvilket er en biologisk proces for søvn, hormoner og appetit. Dagslys regulerer søvnhormonet melatonin, mens skærmlyset kan forstyrre processen, hvilket kan nedsætte helbredet og sindet."
        );

        Dictionary<DialogTilstand, Replik[]> dialog = new()
        {
            [DialogTilstand.FørOpgave] =
            [
                new Replik("Hey mit navn er Lucius.", Følelse.Neutral),
                new Replik("De fleste kalder mig bare Lord Never-Ending-Name-Ton.", Følelse.Smirk),
                new Replik("Men fuck det, back to businesses.", Følelse.Neutral),
                new Replik("Jeg prøver at lave mine lektier, men jeg kan virkelig ikke koncentrere mig.", Følelse.Svimmel),
                new Replik("Jeg tror at det har noget med lyset at gøre.", Følelse.Frygt),
                new Replik("Kan du hjælpe mig?", Følelse.Forvirret),
            ],
            [DialogTilstand.OpgaveAktiv] =
            [
                new Replik("Jeg tror at det har noget med lyset at gøre.", Følelse.Svimmel),
                new Replik("Kan du hjælpe mig?", Følelse.Forvirret),
            ],
            [DialogTilstand.OpgaveFuldført] =
            [
                new Replik("Tak bro, det var det jeg havde brug for!", Følelse.Glad),
            ],
            [DialogTilstand.EnAndenPersonsOpgaveErAktiv] =
            [
                new Replik("Farvel", Følelse.Neutral)
            ]
        };

        return new Begivenhed(dialog, opgave);
    }

    public static Begivenhed OpretBegivenhedRiyan()
    {
        Opgave testOpgave = new Opgave(
            titel: "Telefonen",
            beskrivelse: "Aktiver blålysfilter på Riyans telefon",
            lysforureningReduktion: 20,
            låsOpLokationer: [LokationType.SønderGade, LokationType.HaraldNyborg, LokationType.Park],
            påkrævetGenstand: GenstandType.Telefon,
            kræverAktiveretGenstand: true,
            opgavePremie: GenstandPool.Telefon,
            fagbeskrivelse: "Skærme udsender kortbølget blåt lys, som hjernen forveksler med dagslys. Om aftenen bremser det søvnhormonet melatonin og gør det sværere at falde i søvn. Et blålysfilter dæmper det blå spektrum og skåner både døgnrytmen og øjnene."
        );

        Dictionary<DialogTilstand, Replik[]> test = new()
        {
            [DialogTilstand.FørOpgave] =
            [
                new Replik("Hvad laver du inde på mit værelse?!", Følelse.Overrasket),
                new Replik("Ahh... du er ingeniøren, som min mormor Ivana har sendt.", Følelse.Neutral),
                new Replik("Hun tror, jeg er afhængig af min telefon, og at du skal 'fikse' det.", Følelse.Træt),
                new Replik("Glem det, jeg gider ikke at aflevere min telefon!", Følelse.Irriteret),
                new Replik("Mormor påstår, at skærmen ødelægger min søvn og min koncentration, men jeg har fuldstændig styr på det!", Følelse.Sur),
                new Replik("Jeg har IKKE BRUG FOR HJÆLP!!!", Følelse.MegetSur),
            ],
            [DialogTilstand.OpgaveAktiv] =
            [
                new Replik("Argh, skal du stadig pille ved min telefon?!", Følelse.Sur),
                new Replik("Bare lad mig VÆRE!!!", Følelse.MegetSur),
            ],
            [DialogTilstand.OpgaveFuldført] =
            [
                new Replik("Okay, vent... det er faktisk ret behageligt for øjnene det her.", Følelse.Glad),
            ],
            [DialogTilstand.EnAndenPersonsOpgaveErAktiv] =
            [
                new Replik("Farvel", Følelse.Neutral)
            ]
        };

        return new Begivenhed(test, testOpgave);
    }

    public static Begivenhed OpretBegivenhedAdam()
    {
        Opgave opgave = new Opgave(
            titel: "Stjernehimlen",
            beskrivelse: "Ødelæg lygtepælen, så Adam kan se stjernerne igen",
            lysforureningReduktion: 20,
            påkrævetObjekt: ObjektType.Lygtepæl,
            fagbeskrivelse: "Udsyn til stjernehimlen skaber ærefrygt, der dæmper fokus på egne bekymringer. Forskning viser, at kontakt med nattehimlen styrker mental trivsel og sænker kroppens stress- og inflammationsmarkører."
        );

        Dictionary<DialogTilstand, Replik[]> dialog = new()
        {
            [DialogTilstand.FørOpgave] =
            [
                new Replik("Hey, jeg hedder Adam.", Følelse.Neutral),
                new Replik("Jeg døjer med stress og søvnløshed, jeg kan simpelthen ikke finde ro om natten...", Følelse.Frygt),
                new Replik("Normalt beroliger det mig at kigge op på stjernehimlen, men den fucking gadelampe blænder alt ud!", Følelse.Irriteret),
                new Replik("Jeg kan slet ikke se stjernerne! Det gør mig helt overstimuleret.", Følelse.Sur),
                new Replik("Kan du ikke hjælpe mig med at få slukket det lys?", Følelse.Frygt),
            ],
            [DialogTilstand.OpgaveAktiv] =
            [
                new Replik("Den gadelampe ødelægger hele nattehimlen for mig...", Følelse.KedAfDet),
                new Replik("Få den smadret, så jeg kan få ro i hovedet!", Følelse.Neutral),
            ],
            [DialogTilstand.OpgaveFuldført] =
            [
                new Replik("Hold da op, se stjernerne nu... det giver en helt anden ro. Tak!", Følelse.Glad),
                new Replik("Vi ses bro!", Følelse.Glad)
            ],
            [DialogTilstand.EnAndenPersonsOpgaveErAktiv] =
            [
                new Replik("Farvel", Følelse.Neutral)
            ]
        };

        return new Begivenhed(dialog, opgave);
    }
}
