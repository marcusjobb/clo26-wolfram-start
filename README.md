# MathBox: startrepo (soloversion)

En konsolapp som ställer matematiska frågor till Wolfram|Alpha. Du får anropet över https färdigt. Resten bygger du, med tester och mock.

Läs sedan `UPPGIFT.md`. Innan du lämnar in kör du `CODEREVIEW_PROMPT.md` och ser själv hur bra du gjort ifrån dig.

## Börja här

1. Skapa **ditt eget repo** på GitHub: `Use this template` om repot är en mall, annars skapa ett tomt repo `clo26-wolfram-<förnamn>` och pusha startkoden dit. Bjud in **`marcusjobb`** (Settings, Collaborators).
2. Klona, och kör:

```bash
dotnet build
dotnet test
dotnet run --project src/MathBox
```

Båda ska vara gröna, och appen startar med `FakeWolframClient` (inget nätverk, ingen nyckel).

3. Sätt upp kanban (Trello eller GitHub Projects), bjud in `marcusjobb`, och fyll i `BACKLOG.md` och `SCRUM.md` innan du kodar.

## Nyckeln

```bash
dotnet user-secrets set "WOLFRAM_APP_ID" "din-nyckel" --project src/MathBox
dotnet user-secrets set "WOLFRAM_PROVIDER" "wolfram" --project src/MathBox
```

(Eller miljövariablerna `WOLFRAM_APP_ID` och `WOLFRAM_PROVIDER=wolfram`.) Utan `WOLFRAM_PROVIDER=wolfram` används låtsasklienten.

## Så är koden uppdelad

```
src/MathBox/
  Models/    WolframResult, Pod, WolframException
  Wolfram/   IWolframClient (interfacet), WolframClient (färdigt anrop), FakeWolframClient, WolframResponseParser (slice 1)
  Program.cs
tests/MathBox.Tests/
  TestData/  sparade svar från Wolfram
```

Mönstret är **Adapter**: resten av appen känner bara till `IWolframClient`, så en mock kan ersätta det riktiga anropet i tester.

## Er README

> Byt ut allt under den här raden mot din egen README: hur man startar, klassdiagram (Mermaid), minst tre beslut, testning, Data och GDPR och AI-deklaration.
