Bloggens Pseudokod och Aktivitetsdiagram:

START

Skapa <bloggInlägg> lista med strängvektorer
SÅ LÄNGE användaren inte avslutar programmet
    Rensa skärmen
    Presentera meny
        ”BLOGG MENY”
	”1. Skriv ut alla inlägg”
	”2. Skriv ett nytt inlägg”
	”3. Sök inlägg i bloggen”
	”4. Hantera inägg”
	”5. Sortera inlägg efter titel”
	”6. Binär söknings algoritm”
	”7. Avsluta programmet”
	”Gör ett menyval (1-8): ”
    Spara användarens [menyval]
    VÄLJ fall ur [menyval]
Fall 1:
                Anropa metoden SkrivUtAllaInlägg
    	Fall 2:
        		Anropa metoden SkapaNyttInlägg
    	Fall 3:
       		Anropa metoden SökaInlägg
    	Fall 4:
        		Anropa metoden HanteraInlägg
    	Fall 5:
        		Anropa metoden SorteraEfterTitel
    	Fall 6:
        		Anropa metoden BinärSökningsAlgoritm
    	Fall 7:
        		Avsluta programmet
    	Övriga fall:
        		Skriv ut: ”Ogiltigt val. Försök igen.”

Skriv ut "Tryck på en tangent för att fortsätta"
Invänta på tangenttryck

STOP


Metod: SkrivUtAllaInlägg
Rensa skärmen
OM listan <bloggInlägg> är tom
    Skriv ut: ”Det finns inga inlägg i bloggen.”
FÖR varje vektor i listan <bloggInlägg>
     Skriv ut (strängvektorsindex + 1)
     Skriv ut alla element

Metod: SkapaNyttInlägg
Rensa skärmen
Skriv ut: ”Skriv titel: ”
Spara användarens [titel]
Skriv ut: ”Skriv innehåll: ”
Spara användarens [innehåll]
Spara nuvarande [datum och tid] 
Skapa strängvektor [post] med [titel], [innehåll] och [datum]
Lägg till vektorn [post] till <bloggInlägg>
Skriv ut: ”Inlägget har sparats”

Metod: SökaInlägg
Rensa skärmen
Skriv ut: ”Ange sökord för titel: ”
Spara användarens [sökord]
Skapa en falsk bool [hittad]
FÖR VARJE vektor [post] i listan <bloggInlägg>
        OM [sökord] (kovertera till veraler) samma som titel (konvertera till veraler) 
            Skriv ut inlägget
            Sätt [hittad] till sann
OM [hittad] är falsk
   Skriv ut: ”Inlägg med angeven titel [sökord] hittades inte.”

Metod: HanteraInlägg
Rensa skärmen
Anropa metoden SkrivUtAllaInlägg
Skriv ut: ”Ange numret på inlägget du vill hantera: ”
Användaren väljer inläggsnummer [index]
OM inläggsnummer [index] är giltigt
        Visa meny:
           ”1. Redigera”
           ”2. Radera”
        Användaren gör menyval [val]
        OM [val] är lika med "1"
Skriv ut: ”Skriv in ny titel: ”
Spara användarens [nyTitel]
Skriv ut: ”Skriv in nytt innehåll: ”
Spara användarens [nyInnehåll]
Spara nya strängar i rätt element på rätt index i list [bloggInlägg]
Skriv ut: ”Inlägget har uupdaterats.”
        ANNARS OM [val] är lika med "2"
                 Radera inlägget från listan
                 Skriv ut: ”Inlägget har tagits bort.”
        ANNARS
            Skriv ut: ”Ogiltig val.”
ANNARS
        Skriv ut: ”Inlägg med numer [index] existerar inte”



Metod: SorteraEfterTitel
Rensa skärmen
Skapa en list [kopia] av list <bloggInlägg>
FÖR VARJE vektor [post] i list <bloggInlägg>
   Skapa en ny vektor som heter [nyttPost] med samma längd som [post]
     FÖR varje vektor [post]
        Skapa [nyttPost] lika med post
        Lägg till [nyttPost] i list <kopia>
Sortera kopian med bubblesort efter titel
Skapa variabel [antal] med värdet av list <kopia> längd
FÖR (Loop A) en gång per inlägg i list <kopia – 1>
    FÖR (Loop B) en gång per inlägg i list <kopia – 1 – A>
     OM titel på plats (B) är större än titel på plats (B) + 1
          Byt plats på element (B) och (B) + 1
Skriv ut: ”Alla inlägg sorterade efter titel:”
Skriv ut inläggen i sorterad ordning
FÖR varje vektor i listan <kopia>
     Skriv ut alla element

Metod: BinärSökningsAlgoritm
Rensa skärmen
Skapa en list <kopia> av list <bloggInlägg>
FÖR VARJE vektor [post] i list <bloggInlägg>
    Skapa en ny vektor som heter [nyttPost] likadan som vektor [post]
     FÖR varje vektor [post]
         Skapa [nyttPost] lika med [post]
         Lägg till [nyttPost] i list <kopia>
Sortera kopian med bubblesort efter titel
Skapa variabel [antal] med värdet av list <kopia> längd
FÖR (Loop A) en gång per inlägg i list <kopia – 1>
    FÖR (Loop B) en gång per inlägg i list <kopia – 1 – A>
     OM titel på plats (B) är större än titel på plats (B) + 1
          Byt plats på element (B) och (B) + 1
Skriv ut: "Ange exakt titel för att söka med binär sökning:"
Spara och konvertera till versaler i [sökord]
Skapa variabel [min] med värdet 0
Skapa variabel [max] med värdet [antal – 1]
Skapa bool variabel [hittad] med värdet falskt
SÅ LÄNGE [min] är mindre än eller lika med [max]
 Skapa variabel [mid] genom [min] + [max] delat med 2
 Skapa variabel [midTitel] som innehåller titel från varje vektor från list <kopia> och        
    konvertera till versaler
 OM [midTitel] är större än [sökord]
  Sätt [max] till [mid – 1]
 ANNARS OM [midTitel] är mindre än [sökord]
   Sätt [max] till [mid + 1]
 ANNARS
  Skriv ut inlägget
  Sätt [hittad] till sant
OM [hittad] är falskt
 Skriv ut: ”Inlägg hittades inte.”


 
