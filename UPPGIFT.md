# Inlämning 1 (soloversion): MathBox med Wolfram|Alpha

> Läs `README.md` först. Den här filen är kravlistan. Du jobbar **ensam**, som ett team med en person. Marcus är Product Owner.

Samma kursmål som i grupputgåvan Tomtens chatbox (testning, mockning, Scrum, Kanban, Git, clean code), men med en mindre app.

## Tidsplan

⚠️ Datumen är samma som för grupperna och är inte bekräftade för soloversionen.

- **Sprint 1:** mån 14 dec till fre 18 dec. Review fre 18 dec 09-11 (handledning online).
- **Sprint 2:** mån 21 dec till sön 3 jan. Tenta ons 23 dec 09-11.
- **Inlämning:** söndag 3 jan 2027 23:59.
- **Presentation:** måndag 4 jan 2027, online, ungefär tio minuter (se längst ner).

## Vad du bygger

En konsolapp där användaren skriver en matematisk fråga (`solve x^2 - 4 = 0`, `integrate x^2`, `derivative of sin(x)`),
som skickas till Wolfram|Alpha, och svaret visas på ett vettigt sätt.

Du får ett startrepo med **färdigt anrop** över https (`WolframClient`), ett interface (`IWolframClient`), en `FakeWolframClient` och exempel på mock.
Du bygger allt runt omkring. **Det viktigaste i uppgiften är testerna.** Inga tester får anropa nätverket eller kräva en nyckel.

## Nyckeln

Skapa ett gratis utvecklarkonto hos Wolfram|Alpha (Developer Portal), skapa en app av typen Full Results API och kopiera din **AppID**.
Gratis för icke-kommersiellt bruk, upp till 2 000 anrop per månad (kolla villkoren på Wolframs egen sida).
Lägg den i user-secrets (`dotnet user-secrets set "WOLFRAM_APP_ID" "din-nyckel"`, utan `<` och `>`) eller som miljövariabel. Aldrig i koden, repot eller zippen.

## Slices (en i taget: test först, se rött, kod, se grönt, committa)

| Slice | Vad | Var |
|-------|-----|-----|
| 1 | Gör tolkningen av svaret robust: fyra former (se nedan) | `WolframResponseParser` |
| 2 | En egen tjänst som tar emot frågan, kontrollerar den (tom, för lång), anropar `IWolframClient` och ger tillbaka resultatet | egen klass, till exempel `MathQuestionService` |
| 3 | Presentation: välj ut de rutor som är intressanta (till exempel Input och Solution/Result) och formatera dem läsbart | egen klass, till exempel `ResultFormatter` |
| 4 | Fel blir begripliga meddelanden i appen, aldrig krasch eller tom rad | `Program.cs` och tjänsten |

### De fyra formerna av svar (slice 1)

Filerna ligger i `tests/MathBox.Tests/TestData/`. Alla fel ska bli en `WolframException` med ett begripligt meddelande.

| # | Form | Fil |
|---|------|-----|
| 1 | Lyckat svar med rutor (pods). Några rutor (grafer) har **tom text** | `wolfram_ok.json` |
| 2 | Frågan **förstods inte**: statuskod 200, men `success: false`, inga rutor och en lista `didyoumeans` | `wolfram_not_understood.json` |
| 3 | Fel nyckel: statuskod **401** och en JSON som **saknar `queryresult`** helt (`{"status":401,"message":...}`) | `wolfram_error_appid.json` |
| 4 | Lyckat svar, men **en ruta har fel** (`error` på rutan är ett objekt, inte `false`). Den här filen är handgjord efter Wolframs dokumentation | `wolfram_pod_error.json` |

Lägg också till två egna fall: svaret är **inte JSON** (till exempel en HTML-felsida eller ren text vid fel nyckel) och svaret har **tom text**. Skriv en egen testfil för minst ett av dem.
Notera att formen på svaret ändras: `error` är ibland `false` och ibland ett objekt, ett fel kan sakna `queryresult` helt, och statuskoden ensam räcker inte.

**Beslut att motivera i `RAPPORT.md`:** form 4. Visar du de rutor som gick bra och säger att en saknas, eller avbryter du helt? Vad är bäst för användaren?

## Krav (G)

1. **Slice 1 till 4 fungerar** med `FakeWolframClient` och med en riktig nyckel. *(F: unit-tester, C: TDD)*
2. **Mock.** Dina tester använder en mock av `IWolframClient` (NSubstitute). Inga tester anropar nätverket, kräver en nyckel eller kontrollerar vad Wolfram svarar. Minst ett test per slice 2 till 4. *(K: testverktyg, F: unit-tester)*
3. **Testdata från sparade svar.** Parsern testas mot JSON-filerna, och du lägger till minst en egen fil. *(F)*
4. **Fel blir meddelanden:** fel nyckel, fråga som inte förstods, svar som inte är JSON, tomt svar, ingen uppkoppling. *(C: kvalitetssäkra)*
5. **Backlog och user stories.** `BACKLOG.md` med minst fyra user stories med Gherkin, estimat och status. **Kanban** (Trello eller GitHub Projects) med kolumnerna `Backlog`, `Sprint`, `Pågår`, `Granskning`, `Klart`, och `marcusjobb` inbjuden till tavlan. *(F: User Stories, Gherkin, backlog, estimera)*
6. **Sprintar.** Två sprintar enligt tidsplanen. Planera varje sprint i `SCRUM.md` (mål, stories, estimat), skriv en rad per arbetsdag i loggen, och gör review och retrospektiv. *(K: Scrum)*
7. **Ren kod och kodgranskning.** Ingen oanvänd kod (metoder, fält, `using`, `TODO`, auskommenterat). Tydliga namn, kommentarer som säger *varför*. Inga byggvarningar. Du kör **`CODEREVIEW_PROMPT.md`** innan du lämnar in, sparar svaret som `CODEREVIEW.md` och åtgärdar punkterna märkta **Bör** (eller motiverar). Marcus kör samma prompt, och det den visar att du missat måste kompletteras. *(F: Clean Code, kodkvalitetsverktyg)*
8. **Hemligheter.** Nyckeln finns aldrig i koden, repot, historiken eller zippen.
9. **Git.** Eget repo `clo26-wolfram-<förnamn>` (se README), `marcusjobb` inbjuden som medarbetare. Egna feature-brancher och pull requests (du läser din egen diff i PR:en och skriver vad du kontrollerat innan du mergar). Ingen pushar direkt på `main`, ingen omskriven historik, mergade brancher raderas, och feature-brancher lever högst två dagar. Minst tolv commits fördelade över hela perioden, med meddelanden som säger vad som gjordes.
10. **Språk i koden:** namn på engelska, utskrifter på svenska.
11. **PROBLEMLOGG-delen i `RAPPORT.md`:** fel och krångel du stötte på, hur du löste dem och vilket test som skyddar.
12. **README och RAPPORT.md** ifyllda utan platshållare: hur man startar, beslut, testrapport, **Data och GDPR** (vad som skickas till Wolfram, att du skapat ett konto, varför det är okej) och AI-deklaration.

## Krav (VG)

Kräver att allt i G är uppfyllt.

1. **Historik (slice 5).** Appen minns de senaste N frågorna och svaren under sessionen och kan visa dem (`historik`). Begränsa listan (till exempel 20), och testa att den begränsas, att en misslyckad fråga **inte** hamnar i historiken, och att ordningen stämmer. Bestäm om historiken sparas till fil. Gör du det: motivera vad, var och hur man raderar den, och testa med en temporär mapp. *(F VG: avancerade testscenarier)*
2. **Automatisering.** Testerna körs vid varje push med GitHub Actions och bygget faller om ett test faller. *(F VG)*
3. **Testtäckning.** `dotnet test --collect:"XPlat Code Coverage"`: tolka resultatet och förbättra något. Skriv vad du såg och ändrade. *(F VG: analysera)*
4. **Refaktorera.** Minst två ställen, med före/efter och varför. *(C VG)*
5. **Utvärdera.** I reflektionen: vad hade kunnat göras effektivare i testning, arbetssätt och planering? *(C VG)*

## Lämna in

| Vad | Namn | Var |
|-----|------|-----|
| Repot | `clo26-wolfram-<förnamn>` | GitHub |
| Zippen (Code, Download ZIP, från `main`) | `<förnamn>-clo26-wolfram.zip` | Classroom |
| `README.md`, `RAPPORT.md`, `BACKLOG.md`, `SCRUM.md`, `GATES.md`, `CODEREVIEW.md` | exakt så | repots rot, ingår i zippen |
| Reflektion (några egna meningar per fråga) | `<förnamn>-reflektion.md` | Classroom, privat, inte i repot |

`<förnamn>` är ditt, gemener, utan å, ä, ö (Åsa blir `asa`). Tecknen `< >` ska bort. Ingen `bin`, `obj`, nyckel eller annan zip i zippen.

## Presentation (mån 4 jan, cirka tio minuter)

1. **Demo:** ställ en fråga, visa ett fel som blir ett meddelande.
2. **Testerna:** kör `dotnet test`, visa ett test med mock och vad det bevisar.
3. **Så jobbade du:** kanbantavlan, en PR, sprintarna.
4. **Retrospektiv:** vad funkade, vad ändrar du nästa gång.

## Bedömning

Betyget sätts på dig som person. **G** kräver alla G-krav. **VG** kräver G och alla VG-krav. Marcus kontrollerar mot `GATES.md` och kör `CODEREVIEW_PROMPT.md`. Det som saknas får du komplettera, och kör du prompten själv först behöver du normalt inte komplettera något.
