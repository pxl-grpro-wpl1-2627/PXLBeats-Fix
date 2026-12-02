# Oefening: PXL Beats Foodtruck Plaza

In deze oefening los je de fouten en bugs op in een bestaande console-applicatie met klassen en verzamelingen (`Array` en `List<T>`).

## Intro

Tijdens het jaarlijkse muziekfestival **PXL Beats** kunnen bezoekers op de **Foodtruck Plaza** terecht voor burgers, snacks, drankjes en desserts. Elke bezoeker laadt aan de ingang een digitaal polsbandje op met **Festival Coins** (en eventueel een promocode), wandelt vervolgens langs de verschillende foodtrucks en plaatst bestellingen.

Er werd al een eerste Proof of Concept (POC) van het bestelsysteem geprogrammeerd met meerdere klassen (`MenuItem`, `FoodTruck` en `Visitor`) en verzamelingen, maar helaas zitten er nog **15 bugs** in de code. Het is aan jou om deze fouten met behulp van de debugger op te sporen en op te lossen!

## Opdracht

1. Los alle 15 bugs uit het **Bug Report** hieronder stap voor stap op.
2. Maak een **aparte commit voor elke bugfix** met de **BUG-ID** (bv. `BUG-01`, `BUG-02`, ...) in je commit-message.
3. Push je werk naar je GitHub-repository.

## Vereisten

Om een duidelijk beeld te schetsen van hoe de applicatie hoort te werken, vind je hieronder de originele functionele vereisten:

- **Registratie van het polsbandje (`RegisterVisitor`)**:
  - De bezoeker vult een naam in (mag niet leeg zijn).
  - De bezoeker geeft een **polsbandcode** in. Een geldige code is altijd exact **8 tekens** lang, start met `"PXL-"` of `"VIP-"` en eindigt op **4 cijfers** (bijvoorbeeld `PXL-1234` of `VIP-9876`). Wie een code heeft die start met `"VIP-"`, krijgt automatisch de VIP-status.
  - De bezoeker kiest een startbedrag tussen `5` en `100` Coins om op het bandje te zetten.
  - Optioneel kan de bezoeker een **promocode** ingeven (`BEATS5` = +5 Coins, `PXL10` = +10 Coins, `HEADLINER20` = +20 Coins). Bij een onbekende promocode crasht de applicatie niet, maar verschijnt er een foutmelding en krijgt de bezoeker `0` bonus Coins.
- **Foodtrucks en gerechten (`FoodTruck` & `MenuItem`)**:
  - Op de Foodtruck Plaza staan verschillende foodtrucks (`List<FoodTruck>`), genummerd vanaf `1`.
  - Elk `MenuItem` heeft een `Name`, een `Category` en een `PriceCoins`. De categorie wordt gevalideerd tegen de array `_allowedCategories` (`"Burger"`, `"Snack"`, `"Drink"`, `"Dessert"`). Indien een onbekende categorie wordt doorgegeven, krijgt `Category` de waarde `"Overig"`.
  - Wanneer een `MenuItem` in de console wordt afgedrukt, toont het object zijn gegevens in het formaat: `<Name> [<Category>] - <PriceCoins:F2> Coins`.
- **Bestellen en VIP-korting (`Visitor`)**:
  - De bezoeker kiest een foodtruck uit het overzicht en kiest daarna een gerecht (of `0` om terug te keren).
  - Bezoekers met een **VIP-polsbandje** krijgen **20% korting** op elk gerecht.
  - Enkel als het saldo (`BalanceCoins`) groot genoeg is om het gerecht te betalen, wordt het bedrag van het bandje afgetrokken en wordt het gerecht toegevoegd aan de lijst `OrderedItems`.
  - Na een bestelling keert de bezoeker terug naar het overzicht van de Foodtruck Plaza om verder te bestellen, tot de bezoeker zelf kiest voor `0` (*Verlaat de Foodtruck Plaza*).
- **Eindoverzicht (`PrintFinalReceipt`)**:
  - Op het einde toont de applicatie een overzicht van alle bestelde gerechten, een telling van het aantal bestelde items per categorie (`int[]` gekoppeld aan `_receiptCategories`) en het resterende saldo op het polsbandje.

---

## Bug Report

> [!IMPORTANT]
> Los eerst alle syntaxisfouten op (`BUG-01`) zodat je het project kan compileren en starten in de debugger!

### Problemen bij het opstarten en registreren van de bezoeker

| ID | Onderdeel | Omschrijving |
| :--- | :--- | :--- |
| **BUG-01** | Syntaxisfouten | **Fout**: De applicatie kan niet worden gestart.<br>**Doel**: Los alle syntaxisfouten op zodat de applicatie zonder build errors compileert. |
| **BUG-02** | Polsbandcode | **Fout**: De polsbandcode van een nieuwe bezoeker wordt niet gevalideerd.<br>**Doel**: Zorg ervoor dat enkel geldige polsbandcodes (`PXL-` of `VIP-` gevolgd door 4 cijfers) aanvaard worden. Toon bij een ongeldige code een foutmelding en vraag de invoer opnieuw zolang de validatie mislukt. |
| **BUG-03** | Promocodes | **Fout**: Wanneer de bezoeker een onbekende promocode ingeeft, crasht de applicatie.<br>**Doel**: Zorg ervoor dat een onbekende promocode niet tot een crash leidt, maar een duidelijke foutmelding toont en `0` bonus Coins oplevert. |
| **BUG-04** | Bezoeker aanmaken | **Fout**: Bij het aanmaken van de bezoeker na het invoeren van het startbedrag crasht de applicatie met een `StackOverflowException`.<br>**Doel**: Zorg ervoor dat het startbedrag correct op het polsbandje wordt ingesteld zonder dat de applicatie crasht. |
| **BUG-05** | Gegevens bezoeker | **Fout**: Na de registratie zijn de naam en de polsbandcode van de bezoeker omgewisseld en krijgen VIP-bezoekers geen VIP-status.<br>**Doel**: Zorg ervoor dat de naam, de polsbandcode en de VIP-status van de bezoeker correct worden geregistreerd en weergegeven. |

### Problemen in het overzicht en selecteren van Foodtrucks

| ID | Onderdeel | Omschrijving |
| :--- | :--- | :--- |
| **BUG-06** | Foodtruck-overzicht | **Fout**: De foodtrucks worden foutief getoond in het overzicht en het opbouwen van de lijst eindigt met een crash.<br>**Doel**: Toon alle beschikbare foodtrucks in het overzicht, telkens voorafgegaan door een volgnummer dat start bij `1`. |
| **BUG-07** | Foodtruck selectie | **Fout**: Bij een ongeldige menukeuze crasht de applicatie, en bij een geldige keuze wordt de verkeerde foodtruck geopend.<br>**Doel**: Zorg ervoor dat enkel geldige volgnummers aanvaard worden en dat de gekozen foodtruck overeenkomt met het geselecteerde nummer op het scherm. |

### Problemen bij het weergeven van het menu

| ID | Onderdeel | Omschrijving |
| :--- | :--- | :--- |
| **BUG-08** | Weergave van gerechten | **Fout**: De lijst van gerechten bij een foodtruck wordt foutief weergegeven (`PXLBeats.Models.MenuItem`) en de naam van het gerecht ontbreekt.<br>**Doel**: Zorg ervoor dat voor elk gerecht de naam, categorie en prijs in Coins netjes worden weergegeven (bv. `Classic Smashburger [Burger] - 4,50 Coins`). |
| **BUG-09** | Categorie van gerechten | **Fout**: Elk gerecht krijgt als categorie `"Overig"`, ook wanneer het om een geldige categorie (`Burger`, `Snack`, `Drink` of `Dessert`) gaat.<br>**Doel**: Zorg ervoor dat geldige categorieën behouden blijven en dat enkel onbekende categorieën worden ingesteld op `"Overig"`. |

### Problemen bij het plaatsen van een bestelling

| ID | Onderdeel | Omschrijving |
| :--- | :--- | :--- |
| **BUG-10** | Saldo-controle | **Fout**: Wanneer een bezoeker met voldoende Coins een bestelling plaatst, wordt deze geweigerd met de melding dat er onvoldoende Coins zijn.<br>**Doel**: Zorg ervoor dat een bezoeker elk gerecht kan bestellen zolang het huidige saldo op het polsbandje toereikend is. |
| **BUG-11** | VIP-korting | **Fout**: Het te betalen bedrag voor een VIP-bezoeker wordt niet correct berekend: er wordt geen korting toegekend.<br>**Doel**: Zorg ervoor dat bezoekers met een VIP-polsbandje altijd 20% korting krijgen op de prijs van een gerecht. |
| **BUG-12** | Bestelling opslaan | **Fout**: Bij het bevestigen van een geldige bestelling crasht de applicatie met een `NullReferenceException`.<br>**Doel**: Zorg ervoor dat bestelde gerechten zonder fouten aan de bestellijst van de bezoeker worden toegevoegd. |
| **BUG-13** | Verder winkelen op de Plaza | **Fout**: Na één bezoek aan een foodtruck sluit de Foodtruck Plaza meteen af en wordt direct het eindoverzicht getoond.<br>**Doel**: Zorg ervoor dat de bezoeker na een bestelling terugkeert naar het hoofdmenu en meerdere foodtrucks kan bezoeken tot optie `0` gekozen wordt. |

### Problemen bij het eindoverzicht

| ID | Onderdeel | Omschrijving |
| :--- | :--- | :--- |
| **BUG-14** | Lijst van bestelde items | **Fout**: Op het eindoverzicht wordt de bestellijst foutief weergegeven als ``System.Collections.Generic.List`1[PXLBeats.Models.MenuItem]``.<br>**Doel**: Toon op de eindbon onder elkaar alle bestelde gerechten en dranken, of toon `"Geen bestellingen geplaatst."` indien de bezoeker niets besteld heeft. |
| **BUG-15** | Aantal per categorie | **Fout**: In het overzicht per categorie op de eindbon blijft het aantal stuks voor elke categorie op `1` staan, ook wanneer er meerdere items uit dezelfde categorie besteld werden.<br>**Doel**: Toon voor elke bestelde categorie het exacte totaal aantal bestelde stuks. |

---

## Verwachte werking (Voorbeeld)

Wanneer **Emma** zich registreert met een VIP-bandje (`VIP-9876`), `20` Coins oplaadt, promocode `BEATS5` gebruikt (+5 Coins = `25,00 Coins`), en vervolgens drie gerechten bestelt:

- `Classic Smashburger` (normaal `4,50 Coins`, met 20% VIP-korting = `3,60 Coins`)
- `Loaded Truffle Fries` (normaal `3,50 Coins`, met 20% VIP-korting = `2,80 Coins`)
- `Pulled Chicken Tacos` (normaal `4,00 Coins`, met 20% VIP-korting = `3,20 Coins`)

Dan ziet het eindoverzicht bij het verlaten van de Foodtruck Plaza er als volgt uit:

```text
=================================================
        EINDOVERZICHT VOOR EMMA
=================================================
Polsbandje: VIP-9876 (VIP)
-------------------------------------------------
Bestelde gerechten & dranken:
- Classic Smashburger [Burger] - 4,50 Coins
- Loaded Truffle Fries [Snack] - 3,50 Coins
- Pulled Chicken Tacos [Snack] - 4,00 Coins

Overzicht per categorie:
- Burger: 1 stuk(s)
- Snack: 2 stuk(s)
-------------------------------------------------
Resterend saldo op bandje: 15,40 Coins
=================================================
```

## Debugging Tips

- Plaats een **breakpoint (`F9`)** en gebruik **Step Into (`F11`)** en **Step Over (`F10`)** om stap voor stap te volgen wat er tijdens de registratie en het bestellen met de gegevens van de bezoeker gebeurt.
- Let bij het werken met verzamelingen goed op de grenzen van lussen en de indexen die gebruikt worden.
- Gebruik het **Locals- of Watch-venster** om de eigenschappen van objecten en de berekende prijzen tijdens het uitvoeren te controleren.
