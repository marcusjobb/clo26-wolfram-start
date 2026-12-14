# Backlog

Marcus är Product Owner. Du skriver user stories, estimerar och tar dem i prioritetsordning. En story i taget.

## Så skriver du en story

```
### US-1: Jag får svar på en ekvation
Som användare vill jag skriva en ekvation och få lösningen, så att jag slipper räkna själv.
Estimat: 3 timmar     Status: Att göra     Sprint: 1

  Scenario: Ett vanligt svar
    Given en klient som svarar med lösningen "x = 2"
    When jag frågar "solve x - 2 = 0"
    Then visas "x = 2"

  Scenario: Fel nyckel
    Given en klient som kastar ett fel om fel nyckel
    When jag frågar "solve x - 2 = 0"
    Then visas ett felmeddelande och appen kraschar inte
```

Skriv scenarierna **innan** testerna. Varje scenario blir minst ett test.

## Stories

| ID | Story | Estimat | Status | Sprint |
|----|-------|---------|--------|--------|
| US-1 | | | | |
| US-2 | | | | |
| US-3 | | | | |
| US-4 | | | | |

(Status: Att göra, Pågår, Klar.)

## Sprintar

| Sprint | Datum | Vad blev klart | Vad lärde jag mig | Estimerat mot faktiskt |
|--------|-------|----------------|-------------------|------------------------|
| 1 | 14-18 dec | | | |
| 2 | 21 dec-3 jan | | | |
