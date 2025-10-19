# Herkansing - Machine Learning

Bij deze herkansing is het de bedoeling om een toepassing te maken waarbij je een Convolutioneel Neuraal Netwerk onwikkelt om een **Computervisie** probleem aan te pakken.
Het moment van de herkansing omvat een mondelinge bespreking over de uitgewerkte toepassing en leerstof.
Het uitwerken van deze opgave staat op 70% van de punten en de mondelinge bespreking op 30%.
Welke toepassing dit is is vrij te kiezen (maar geen dat we in de les of type A/B evaluaties uitgewerkt hebben) maar enkele voorbeelden zijn:

* Herkennen van hondenrassen op basis van een foto
* Detecteer het verkeersbord op een foto
* Classificeren van een foto om type voetpad te detecteren
* Putten in de weg detecteren
* Andere mogelijkheden vind je bijvoorbeeld [bij de competities op Kaggle](https://www.kaggle.com/competitions?participationFilter=open&searchQuery=vision)

Na het trainen van het convolutioneel neuraal netwerk dien je het ook te gebruiken in een applicatie waarbij je het model dient in te laden uit een bestand. Een uitgebreidere beschrijving van de te trainen modellen en wat er moet ingediend worden vind je hieronder.

**Deze taak maak je individueel.**

## Opgave

Zoals hierboven reeds aangehaald wordt er verwacht dat je een toepassing maakt waarin je een convolutioneel neuraal netwerk gebruikt.
In deze sectie ga ik de opgave verduidelijken en in meer detail uitleggen.

1. In de eerste stap stel je zelf een convolutioneel neuraal netwerk op.
    * Train dit netwerk met de gekozen dataset
    * Evalueer het netwerk op basis van de behaalde accuraatheid en benodigde trainingstijd en tijd voor voorspellingen. Bespreek op welk punt overfitting begon plaats te vinden. Indien dit niet het geval is, geef ook aan waaraan het kan liggen. Hoe zou je de resultaten kunnen verbeteren? Refereer hierbij ook naar de gekozen loss-functie.
2. In de tweede stap ontwikkel je een tweede CNN. Let er hierbij op dat de mogelijke verbeteringen die je aangehaald had bij het vorige model zeker hebt toegevoegd.
    * Evalueer ook dit netwerk op dezelfde manier als het eerste netwerk.
    * Zorg ook voor een vergelijking van beide netwerken. Let hierbij op onder andere de behaalde accuraatheid, aantal te trainen parameters, aantal lagen, trainingstijd, ....
    * Vergelijk de netwerken en bespreek of je aanpassingen het gewenste resultaat hadden en verklaar je besluit.
3. In een derde stap maak je gebruik van transfer learning om een reeds getrained netwerk aan te passen aan jouw applicatie.
    * Bespreek het gekozen netwerk en je keuze hiervoor. Denk hierbij aan het toestel waarop je uiteindelijke applicatie moet werken.
    * Vergelijk de resultaten van dit netwerk met de twee zelf-getrainde netwerken.
4. Ontwikkel een applicatie (niet een notebook maar een volwaardige standalone applicatie met een GUI, bvb een website of c# applicatie) die gebruik maakt van 1 van de drie neurale netwerken
    * Log de voorspellingen die je netwerk maakt. Geef hiervoor minstens 10 voldoende verschillende beelden aan het netwerk en vergelijk het voorspelde resultaat met de echte werkelijkheid (zelf geannoteerd).
    * Presteert het netwerk zoals theoretisch voorspeld bij het trainen van het model? Zie je nog ruimte voor verbetering?

Let bij het uitwerken van deze opdracht op de volgende zaken:

* Gebruik enkel de technieken gezien in de les
* Gebruik de best-practices gezien in de les

## In te dienen

De volgende documenten dien je in door ze **als 1 zip-bestand op te laden in Toledo**:

* Je code voor het model te trainen/aan te passen en te deployen door middel van een notebook of python script toe te voegen
* De code van een applicatie (niet in een notebook maar mag een desktop/smartphone applicatie zijn) waarin het netwerk gebruikt wordt. Plaats dit in een folder met de naam applicatie
* Een verslag van de verschillende opgestelde modellen en de behaalde resultaten. Ingediend als pdf via github. In dit verslag beschrijf je:
  * De gebruikte architectuur van de verschillende modellen
  * De functie van elke laag
  * De behaalde resultaten van elk model
  * Welke aanpassingen je gedaan hebt en om welke redenen.
  * Of je gebruik maakt van transfer learning en/of finetuning en waaraan je dat kan zien in je code.

## Deadline

Alle in te dienen documenten  moeten ingediend zijn via Toledo ten laatste op **18 augustus om 8u30**. 

## Mondelinge bespreking

Tijdens de mondeling bespreking kunnen de volgende topics aan bod komen:

* Vragen over de getrainde modellen
* Vragen over het uitwerken van de applicatie
* Vragen over het evalueren van de modellen
* Vragen over de leerstof (zonder code, theoretische vragen)
