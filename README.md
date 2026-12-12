<div align="center">

# 🎮 FamilyQuest

### Mindre pligt. Mere motivation. Stærkere fællesskab.

En moderne dansk SaaS-platform, der kombinerer familiens hverdag med gamification, opgavestyring og belønninger.

![Status](https://img.shields.io/badge/Status-Under_udvikling-orange?style=flat-square)
![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/Language-C%23-239120?style=flat-square)
![Blazor](https://img.shields.io/badge/Frontend-Blazor-512BD4?style=flat-square&logo=blazor&logoColor=white)
![SQL Server](https://img.shields.io/badge/Database-SQL_Server-CC2927?style=flat-square)
![Tests](https://img.shields.io/badge/Testing-xUnit-blue?style=flat-square)

**[Om projektet](#-om-familyquest) · [Om mig](#-udvikleren-bag) · [Teknologier](#-teknologier) · [Kodeeksempler](#-kodeeksempler) · [Roadmap](#-roadmap)**

</div>

---

> [!NOTE]
> FamilyQuest er under aktiv udvikling og er endnu ikke tilgængelig som en produktionsklar tjeneste.
>
> Denne side er skrevet på dansk, mens størstedelen af projektets tekniske dokumentation og kildekode er skrevet på engelsk, så projektet er tilgængeligt for både danske og internationale udviklere.

## 🏡 Om FamilyQuest

Hvad nu, hvis hverdagens pligter kunne føles lidt mindre som pligter?

FamilyQuest er et selvstændigt udviklet SaaS-projekt, der har til formål at gøre familiens hverdag mere overskuelig for forældrene og mere motiverende for børnene.

Idéen er at kombinere almindelige hverdagsopgaver med elementer fra spiluniverset, hvor børn kan opleve progression, optjene point og arbejde hen imod belønninger.

### Visionen for platformen

| 👨‍👩‍👧 For forældrene | 🚀 For børnene |
|---|---|
| Overblik over familiens hverdag | Et personligt og motiverende univers |
| Oprettelse af daglige opgaver | Optjening af XP og virtuelle mønter |
| Planlægning af tilbagevendende pligter | Udvikling af egen spilkarakter |
| Godkendelse af udførte opgaver | Belønninger og små sejre |
| Administration af familiemedlemmer | Synlig progression og udvikling |

Ovenstående beskriver visionen for det færdige produkt. Flere af funktionerne er fortsat under udvikling eller planlagt.

FamilyQuest handler dog ikke kun om selve produktet. Projektet er også min måde at arbejde med de tekniske udfordringer, der opstår, når man bygger en større softwareløsning fra bunden.

---

## 👨‍💻 Udvikleren bag

Hej! Mit navn er Benjamin Hansen, og jeg er nyuddannet datamatiker med en særlig interesse for C#, .NET og softwareudvikling.

Jeg har startet FamilyQuest, fordi jeg gerne vil udfordre mig selv med noget, der rækker ud over et almindeligt skoleprojekt.

Jeg vil gerne prøve kræfter med hele processen bag et softwareprodukt – fra den første idé og databasestruktur til arkitektur, sikkerhed, brugeroplevelse, automatiserede tests og på sigt drift og vedligeholdelse.

Det, jeg især finder spændende ved softwareudvikling, er at forstå, hvordan de forskellige dele af et system hænger sammen, og hvordan de beslutninger, man træffer tidligt i udviklingen, påvirker mulighederne senere.

FamilyQuest er derfor både et produkt, jeg ønsker at udvikle, og et projekt, hvor jeg løbende kan udfordre og udvikle mine egne kompetencer.

### Mine tekniske interesseområder

- Backend- og full stack-udvikling
- C# og .NET
- Blazor
- Softwarearkitektur
- Databasedesign og SQL
- Integrationer og forretningslogik
- Sikkerhed og adgangskontrol
- Automatiseret test og kvalitetssikring
- Umbraco
- HTML
- Hjemmesider
---

## 🛠️ Teknologier

FamilyQuest er bygget med udgangspunkt i .NET-økosystemet og en relationel databasestruktur.

| Teknologi | Anvendelse |
|---|---|
| C# | Primært programmeringssprog |
| .NET 10 | Applikationsframework |
| Blazor Interactive Server | Webapplikation og brugergrænseflade |
| Microsoft SQL Server | Relationel database |
| Entity Framework Core | Databaseadgang, relationer og migrations |
| ASP.NET Core Identity | Autentifikation og brugeradministration |
| LINQ | Databehandling og databaseforespørgsler |
| xUnit | Automatiserede tests |
| Git & GitHub | Versionsstyring |
| CSS | Responsivt design og designsystem |

---

## 🏗️ Softwarearkitektur

FamilyQuest er opbygget som en lagdelt monolit med en tydelig adskillelse af ansvar.

Formålet er at skabe en kodebase, der er overskuelig at arbejde med i dag, men som samtidig kan udvides, efterhånden som platformen vokser.

```mermaid
flowchart TD
    Web["FamilyQuest.Web"]
    Application["FamilyQuest.Application"]
    Domain["FamilyQuest.Domain"]
    Infrastructure["FamilyQuest.Infrastructure"]
    Database[("SQL Server")]

    Web --> Application
    Web --> Infrastructure
    Infrastructure --> Application
    Infrastructure --> Domain
    Application --> Domain
    Infrastructure --> Database

    style Web fill:#7655ce,color:#fff,stroke:#6343b8
    style Application fill:#337ac0,color:#fff,stroke:#2866a3
    style Domain fill:#24956b,color:#fff,stroke:#1d7957
    style Infrastructure fill:#d49b32,color:#fff,stroke:#b38228
    style Database fill:#64748b,color:#fff,stroke:#475569
```

### Projektstruktur

```text
FamilyQuest/
│
├── FamilyQuest.Domain
├── FamilyQuest.Application
├── FamilyQuest.Infrastructure
├── FamilyQuest.Web
│
├── FamilyQuest.Domain.Tests
└── FamilyQuest.IntegrationTests
```

| Projekt | Ansvar |
|---|---|
| Domain | Domæneentiteter, enums og centrale forretningsbegreber |
| Application | Interfaces, DTO'er, servicekontrakter og abstraktioner |
| Infrastructure | Databaseadgang, Identity og serviceimplementeringer |
| Web | Blazor, brugergrænseflade, komponenter og konfiguration |
| Domain.Tests | Tests af isolerede domæneregler |
| IntegrationTests | Integrationstests, database og adgangskontrol |

---

## 💻 Kodeeksempler

For at give et indblik i, hvordan jeg arbejder med softwareudvikling, har jeg gjort udvalgte dele af FamilyQuest-kodebasen offentligt tilgængelige.

Kodeeksemplerne stammer fra den faktiske applikation.

| Kodeeksempel | Demonstrerede kompetencer |
|---|---|
| [Transactional Audit Logging](code-examples/TransactionalAuditLogging.cs) | EF Core, transaktioner og dataintegritet |
| [Family Authorization](code-examples/FamilyAuthorization.cs) | LINQ, adgangskontrol og tenant isolation |
| [Family Authorization Tests](code-examples/FamilyAuthorizationTests.cs) | xUnit, integrationstests og sikkerhed |
| [Test Database Infrastructure](code-examples/TestDatabase.cs) | SQL Server, migrations og resource management |

**[Se alle kodeeksempler →](code-examples/README.md)**

> [!NOTE]
> Kodeeksemplerne er udvalgte uddrag og kan have afhængigheder til andre dele af applikationen. Den komplette kildekode vedligeholdes i et separat, privat repository.

---

## 📚 Teknisk dokumentation

Jeg dokumenterer løbende projektets arkitektur, tekniske beslutninger og implementeringer.

Dokumentationen beskriver ikke kun, hvordan systemet fungerer, men også hvorfor bestemte teknologier og løsninger er valgt, samt hvilke alternativer og begrænsninger der findes.

| Dokumentation | Indhold |
|---|---|
| [System Architecture](architecture/system-architecture.md) | Softwarearkitektur, afhængigheder og applikationsflows |
| [Database Design](architecture/database-design.md) | Databasemodel, relationer, constraints og multi-tenancy |
| [Security Architecture](architecture/security.md) | Autentifikation, adgangskontrol og audit logging |
| [Testing Strategy](architecture/testing-strategy.md) | Automatiserede tests og isolerede testdatabaser |
| [Architectural Decisions](architecture/technical-decisions.md) | Tekniske beslutninger, alternativer og trade-offs |

Dokumentationen er primært skrevet på engelsk og opdateres i takt med udviklingen.

---

## 🔐 Sikkerhed og databeskyttelse

Da FamilyQuest på sigt skal håndtere oplysninger om både forældre og børn, er sikkerhed en central del af udviklingen.

Sikkerhed betragtes ikke som en funktion, der først skal tilføjes, når resten af systemet er færdigt.

### Nuværende sikkerhedsfundament

- Autentifikation gennem ASP.NET Core Identity.
- Policy-baseret adgangskontrol.
- Adskillelse af platformadministratorer og forældre.
- Logisk isolering af familiernes data.
- Server-side validering af brugerrettigheder.
- Databaseconstraints til beskyttelse af dataintegritet.
- Automatiserede tests af adgangskontrol.
- Struktureret audit logging.

### Multi-tenancy

FamilyQuest anvender en delt database, hvor hver familie fungerer som en selvstændig tenant.

Adgang til en families oplysninger kræver et gyldigt og autoriseret medlemskab af den pågældende familie.

```mermaid
flowchart TD
    A["Bruger anmoder om familiedata"]
    B{"Autoriseret bruger?"}
    C{"Gyldigt familiemedlemskab?"}
    D["Adgang godkendt"]
    E["Adgang afvist"]

    A --> B
    B -->|Ja| C
    B -->|Nej| E
    C -->|Ja| D
    C -->|Nej| E

    style D fill:#24956b,color:#fff
    style E fill:#dc5252,color:#fff
```

Yderligere sikkerhedsforanstaltninger og en egentlig sikkerhedsgennemgang er planlagt inden produktionslancering.

**[Læs mere om sikkerhedsarkitekturen →](architecture/security.md)**

---

## 📋 Audit logging

FamilyQuest har et struktureret audit logging-fundament, der skal gøre det muligt at følge vigtige hændelser i systemet.

Auditmodellen understøtter blandt andet:

- Identifikation af aktøren.
- Hændelseskategorier og handlinger.
- Resultatet af en handling.
- Tidsstempler i UTC.
- Referencer til relevante ressourcer.
- Correlation IDs.

Ved oprettelse af en familie gemmes familien, ejermedlemskabet og den tilhørende auditlog gennem samme databaseoperation.

Det betyder, at ændringerne er designet til at blive gemt samlet i én transaktion.

```mermaid
flowchart LR
    A["Opret familie"] --> D["Database transaction"]
    B["Opret ejer"] --> D
    C["Opret auditlog"] --> D
    D --> E{"SaveChangesAsync"}
    E -->|Success| F["Commit"]
    E -->|Failure| G["Rollback"]

    style F fill:#24956b,color:#fff
    style G fill:#dc5252,color:#fff
```

Succesfuld lagring af auditloggen er verificeret manuelt. Dedikerede rollback-tests og yderligere auditfunktionalitet er fortsat planlagt.

**[Se implementeringen →](code-examples/TransactionalAuditLogging.cs)**

---

## 🧪 Test og kvalitetssikring

Jeg arbejder med automatiserede tests som en integreret del af udviklingen.

Integrationstestene anvender rigtige, isolerede SQL Server-databaser frem for udelukkende at benytte en InMemory-database.

Det gør det muligt at teste applikationen mod den faktiske relationelle databaseplatform.

### Testprocessen

```mermaid
flowchart LR
    A["Opret testdatabase"]
    B["Kør migrations"]
    C["Opret testdata"]
    D["Udfør test"]
    E["Kontrollér resultat"]
    F["Slet testdatabase"]

    A --> B --> C --> D --> E --> F
```

### Eksempler på eksisterende testscenarier

| Testscenarie | Forventet resultat |
|---|---|
| Ejer tilgår egen familie | Adgang godkendt |
| Forælder tilgår en anden familie | Ingen familiedata returneres |
| Bruger henter familier | Kun autoriserede familier returneres |
| Administrator tilgår forældreområdet | Adgang afvist |
| Ikke-autentificeret bruger | Adgang afvist |
| Bruger får ændret administratorrolle | Aktuel databaserolle respekteres |
| Familie oprettes | Familie og ejermedlemskab gemmes |

Teststrategien udvides løbende, efterhånden som nye funktioner implementeres.

**[Læs mere om teststrategien →](architecture/testing-strategy.md)**

---

## 🎨 Brugeroplevelse og design

FamilyQuest udvikles med et responsivt designsystem, der skal skabe en sammenhængende brugeroplevelse på både computer, tablet og mobil.

Det nuværende fundament omfatter:

- Forældredashboard.
- Familieoprettelse og onboarding.
- Valg mellem flere familier.
- Responsiv navigation.
- Mobilvenlig bundnavigation.
- Genanvendelige UI-komponenter.
- Fælles farver, typografi og design tokens.
- Loading states og empty states.

### Visuel præsentation

Screenshots og en interaktiv demonstration tilføjes, når platformen er længere i udviklingsprocessen.

På sigt er målet, at FamilyQuest kan installeres direkte på mobilens hjemmeskærm som en Progressive Web App (PWA).

---

## 🗺️ Roadmap

FamilyQuest udvikles gennem mindre, strukturerede milepæle, hvor hver fase skal danne et solidt fundament for den næste.

### 🟢 Implementeret

- [x] Lagdelt softwarearkitektur
- [x] SQL Server-integration
- [x] Entity Framework Core migrations
- [x] Autentifikation og brugeradministration
- [x] Familieoprettelse
- [x] Fundament for familiemedlemskaber
- [x] Familieorienteret adgangskontrol
- [x] Responsivt designsystem
- [x] Forældredashboard
- [x] Automatiserede sikkerhedstests
- [x] Audit logging-fundament

### 🟠 Under udvikling

- [ ] Udvidet audit logging
- [ ] Automatiserede audit logging-tests
- [ ] Logning af sikkerhedshændelser
- [ ] Retention og sletning af auditdata
- [ ] Administrationsdashboard

### 🔵 Planlagt funktionalitet

<details>
<summary><b>👨‍👩‍👧 Familie- og børneadministration</b></summary>

- [ ] Administration af børneprofiler
- [ ] Begrænset autentifikation for børn
- [ ] Børnespecifikke sessioner
- [ ] Administration af familiemedlemmer

</details>

<details>
<summary><b>🎮 Opgaver, belønninger og gamification</b></summary>

- [ ] Opgavestyring
- [ ] Tilbagevendende opgaver
- [ ] Godkendelse af udførte opgaver
- [ ] XP og progression
- [ ] Virtuelle mønter
- [ ] Belønningssystem
- [ ] Gamification og spilkarakterer

</details>

<details>
<summary><b>💳 SaaS og administration</b></summary>

- [ ] Stripe-integration
- [ ] Abonnementshåndtering
- [ ] Udvidet platformadministration
- [ ] Kontrolleret kundesupport
- [ ] Supportsessioner og adgangsgodkendelse

</details>

<details>
<summary><b>🚀 Infrastruktur og produktionsklargøring</b></summary>

- [ ] Progressive Web App
- [ ] CI/CD pipelines
- [ ] Staging-miljø
- [ ] Produktionsmiljø
- [ ] Obligatorisk MFA for administratorer
- [ ] Produktionssikkerhed
- [ ] Databeskyttelse og slettepolitikker
- [ ] Offentligt demonstrationsmiljø

</details>

---

## 📈 Udviklingshistorik

Projektets udvikling dokumenteres løbende gennem en changelog, der beskriver nye funktioner, arkitekturændringer, sikkerhedsforbedringer og tekniske milepæle.

**[Se den fulde udviklingshistorik →](CHANGELOG.md)**

FamilyQuest befinder sig på nuværende tidspunkt i pre-release-udvikling.

---

## 💡 Min tilgang til udvikling

Jeg forsøger at udvikle FamilyQuest med fokus på langsigtet kvalitet frem for blot at få funktionerne implementeret hurtigst muligt.

Mine centrale principper er:

- **Maintainability** – Koden skal være til at forstå og vedligeholde.
- **Separation of concerns** – De enkelte dele af systemet skal have tydelige ansvarsområder.
- **Security by design** – Sikkerhed skal tænkes ind fra begyndelsen.
- **Data integrity** – Systemet skal beskytte konsistensen af sine data.
- **Automated testing** – Funktionalitet skal kunne verificeres løbende.
- **Reusability** – Komponenter og løsninger skal kunne genbruges.
- **Extensibility** – Nye funktioner skal kunne tilføjes uden unødvendige omskrivninger.

Jeg forsøger samtidig at undgå at gøre arkitekturen mere kompleks, end projektets aktuelle behov kræver.

---

## 📂 Om dette repository

Dette repository fungerer som et offentligt teknisk showcase af FamilyQuest.

Formålet er at give interesserede udviklere, virksomheder og potentielle arbejdsgivere et indblik i:

- Hvordan jeg arbejder med softwareudvikling.
- Hvordan jeg strukturerer en større .NET-applikation.
- Hvordan jeg træffer tekniske og arkitektoniske beslutninger.
- Hvordan jeg arbejder med sikkerhed og kvalitetssikring.
- Hvordan projektet udvikler sig fra idé til produkt.

Den komplette applikation og dens kildekode vedligeholdes i et separat, privat repository.

---

<div align="center">

### Et projekt i konstant udvikling

FamilyQuest er mit personlige softwareprojekt, hvor jeg kombinerer min interesse for teknologi, problemløsning og udvikling af digitale produkter.

**Udviklet af Benjamin Hansen**

Bygget med C#, .NET og en nysgerrighed på, hvordan god software bliver til.

![Made with C#](https://img.shields.io/badge/Made_with-C%23-239120?style=for-the-badge)
![Built with .NET](https://img.shields.io/badge/Built_with-.NET-512BD4?style=for-the-badge)

</div>
