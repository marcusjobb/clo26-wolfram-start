# Gates

Bocka `[x]` när du **kontrollerat**, inte när du tror. Det som saknas får du komplettera.

## Repo och dokument
- [ ] Repot heter `clo26-wolfram-<förnamn>` och `marcusjobb` är inbjuden (repot och kanbantavlan).
- [ ] `README.md`, `RAPPORT.md`, `BACKLOG.md`, `SCRUM.md` är ifyllda, utan platshållare eller tomma mallrader.
- [ ] Minst fyra user stories med Gherkin, estimat och status. Två sprintar planerade, loggade och retrospektiv gjorda.
- [ ] Kanban har aktivitet under hela perioden.
- [ ] Ingen nyckel i repot eller historiken. Ingen `bin`, `obj` eller zip i repot.
- [ ] Egna feature-brancher och PR:er, ingen push direkt på `main`, inga gamla brancher kvar (utom `main`, `dev`, `test`), minst tolv commits över hela perioden.

## Bygge och test
- [ ] `dotnet build` ger 0 fel och 0 varningar i en färsk klon. `dotnet test` är grönt, inget `Skip`.
- [ ] Parsern har tester för alla fyra formerna plus egna fall (inte JSON, tom text).
- [ ] Tjänsten (slice 2) och presentationen (slice 3) har tester, och tjänstens tester använder en mock av `IWolframClient`.
- [ ] Inget test anropar nätverket eller kräver en nyckel.
- [ ] Testerna följer Arrange / Act / Assert och heter efter vad de bevisar.
- [ ] Fel nyckel, fråga som inte förstods och ingen uppkoppling ger ett meddelande, inte en krasch.

## Kodkvalitet
- [ ] `CODEREVIEW_PROMPT.md` är körd **innan inlämning** (en sista gång när allt annat var klart), svaret ligger i `CODEREVIEW.md` med datum, och punkterna märkta **Bör** är åtgärdade eller motiverade.
- [ ] Ingen död kod: oanvända metoder, fält, `using`, `TODO`, auskommenterat.
- [ ] Namn på engelska, utskrifter på svenska, kommentarer förklarar varför.
- [ ] Ingen kopierad logik, och varje klass har ett tydligt ansvar.

## Inlämning
- [ ] Zippen heter `<förnamn>-clo26-wolfram.zip` (riktigt förnamn, utan `< >`), är gjord från `main` och har inget skräp.
- [ ] `<förnamn>-reflektion.md` är inlämnad privat på Classroom.

## Extra för VG
- [ ] Historik (senaste N, felaktiga frågor sparas inte) med tester. Om den sparas: vad, var, radering och GDPR.
- [ ] GitHub Actions kör testerna vid push.
- [ ] Testtäckning mätt, tolkad och något förbättrat.
- [ ] Minst två refaktoreringar med före/efter och motivering.
- [ ] Utvärdering i reflektionen.
