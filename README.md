# IBAS Support System

En webapplikation til håndtering af kundehenvendelser for IBAS cykler, bygget med Blazor og Azure CosmosDB.

## Formål

Dette system gør det muligt for kunder at oprette support-henvendelser, som gemmes i en Azure CosmosDB NoSQL database. Systemet viser også en liste over alle eksisterende henvendelser.

## Teknologier

- **Frontend/Backend**: .NET 9 Blazor Web App (Interactive Server)
- **Database**: Azure CosmosDB (NoSQL med SQL API)
- **Datamodel**: JSON-baserede dokumenter med kategorier som partition key

## Funktioner

✅ Opret nye support-henvendelser med validering  
✅ Vis liste over alle henvendelser  
✅ Data gemmes i Azure CosmosDB  
✅ Kategorisering af henvendelser (teknisk, reservedele, forhandler, katalog, forslag)

## Sådan opretter du CosmosDB databasen

Følg disse trin for at oprette en tilsvarende CosmosDB database i Azure:

### 1. Opret ressource-gruppe
```bash
az group create --name IBasSupportRG --location uksouth
```

### 2. Opret CosmosDB konto
```bash
az cosmosdb create --name <DIT-UNIKKE-NAVN> --resource-group IBasSupportRG --enable-free-tier true
```

*Udskift `<DIT-UNIKKE-NAVN>` med et unikt navn (f.eks. ibascosmos-1234)*

### 3. Opret database
```bash
az cosmosdb sql database create --account-name <DIT-COSMOS-NAVN> --resource-group IBasSupportRG --name IBasSupportDB
```

### 4. Opret container
```bash
az cosmosdb sql container create --account-name <DIT-COSMOS-NAVN> --resource-group IBasSupportRG --database-name IBasSupportDB --name ibassupport --partition-key-path "/category"
```

### 5. Hent connection string
```bash
az cosmosdb keys list --name <DIT-COSMOS-NAVN> --resource-group IBasSupportRG --type connection-strings --query "connectionStrings[0].connectionString" -o tsv
```

Indsæt denne connection string i `appsettings.json`.

## Kør applikationen lokalt
```bash
dotnet restore
dotnet run
```

Åbn browser på: `http://localhost:5015`

## Datamodel

**SupportMessage:**
- `id` - Unik identifikator (GUID)
- `name` - Kundens navn
- `email` - Kundens email
- `phone` - Telefonnummer
- `category` - Kategori (partition key)
- `description` - Beskrivelse af henvendelsen
- `createdAt` - Tidspunkt for oprettelse

## Status

✅ Modelklasse oprettet  
✅ CosmosDB service implementeret  
✅ Formular til oprettelse af henvendelser  
✅ Liste-visning af henvendelser  
✅ Navigation mellem sider  
✅ Data gemmes korrekt i CosmosDB

## Næste skridt

- Tilføj mulighed for at redigere/slette henvendelser
- Implementer filtrering efter kategori
- Tilføj søgefunktionalitet

## Forfatter

Jakob Bakke Stephansen  
Cloud Computing - EAAA