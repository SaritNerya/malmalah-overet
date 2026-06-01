# 👗 Malmalah Overet — מלמלה עוברת
### *שמלה לכל אחת*

> An evening-dress rental platform connecting dress owners with people looking for an affordable, beautiful gown for their special occasion.

---

## 📋 Table of Contents

- [About the Project](#about-the-project)
- [The Problem It Solves](#the-problem-it-solves)
- [Architecture Overview](#architecture-overview)
- [Tech Stack](#tech-stack)
- [Database Design](#database-design)
- [Project Structure](#project-structure)
- [Key Features](#key-features)
- [How It Works](#how-it-works)
- [Getting Started](#getting-started)
- [What I Learned](#what-i-learned)
- [Future Improvements](#future-improvements)

---

## About the Project

**Malmalah Overet** is a client–server desktop application built as a final-year project.
It is a peer-to-peer dress rental marketplace: people who own expensive evening gowns can list them for rent at a reduced price, while people searching for a dress for a single event can browse listings, filter by price or color, and contact the owner directly.

The idea came to me while searching for a dress for my sister's wedding — I saw the need for a platform that helps people both recover the cost of their gown and find beautiful dresses without paying thousands of shekels.

---

## The Problem It Solves

| Pain point | Solution |
|---|---|
| Bought an expensive gown that now sits in the closet | List it for rent and earn money back |
| Need a dress for one event, don't want to buy | Browse affordable rental listings |
| Hard to find dresses by size/color/price | Filter catalog by any combination |
| Don't know if a lessor is trustworthy | Star-rating system for both lessors and dresses |

---

## Architecture Overview

The application follows a classic **3-tier client–server architecture**:

```
┌─────────────────────────────────────────────────────────┐
│                     CLIENT (WPF)                        │
│   XAML pages • WCF proxy • navigation between pages     │
└──────────────────────────┬──────────────────────────────┘
                           │  WCF (async)
┌──────────────────────────▼──────────────────────────────┐
│                  SERVER (WCF + UWP)                     │
│   MalmalahService • image I/O • business validation     │
│                                                         │
│   ViewModel layer (BaseDB + entity-specific DB classes) │
└──────────────────────────┬──────────────────────────────┘
                           │  SQL
┌──────────────────────────▼──────────────────────────────┐
│              DATABASE (SQL Server LocalDB)              │
│   Cities • Colors • Mascir • Smalot • SmalotSet         │
└─────────────────────────────────────────────────────────┘
```

### Design Patterns Used

- **MVVM** — clear separation between Model, ViewModel (data-access), and View (XAML)
- **Template Method** — `BaseDB` defines the `Select` / `SaveChanges` skeleton; each entity DB class only overrides `NewEntity()` and `CreateModel()`
- **Service Facade** — the WCF `MalmalahService` is the single entry point from the client to all data operations

---

## Tech Stack

| Layer | Technology |
|---|---|
| Client UI | WPF (XAML / C#) |
| Communication | WCF — asynchronous |
| Server host | UWP |
| Data access | ADO.NET (SqlConnection / SqlCommand) |
| Database | SQL Server LocalDB |
| Language | C# (.NET Framework) |
| IDE | Visual Studio 2022 |

---

## Database Design

### Entity-Relationship Overview

```
Cities ◄──── Mascir ◄──── Smalot ────► Colors
                              │
                              └────────► SmalotSet
```

### Tables

#### `Cities`
Lookup table of Israeli cities and localities. Lessors pick their city when registering so renters can gauge distance.

| Column | Type | Notes |
|---|---|---|
| Id | INT (PK, identity) | Auto-increment |
| City | NVARCHAR(50) | City / locality name |

---

#### `Colors`
Lookup table of dress colors — 15 pre-seeded options (green, orange, black, red, rose, beige, ivory, white, silver, grey, sky-blue, blue, turquoise, brown, antique rose).

---

#### `Mascir` — Lessors
| Column | Type | Notes |
|---|---|---|
| Id | INT (PK, identity) | |
| Name | NVARCHAR(50) | |
| Telephone | NVARCHAR(50) | |
| Mail | NVARCHAR(50) | |
| Notes | NVARCHAR(50) | Contact preferences, e.g. "no calls 14–16" |
| Rating | INT | 1–5, updated by renters |
| City | INT (FK → Cities) | |

---

#### `Smalot` — Dresses
| Column | Type | Notes |
|---|---|---|
| Id | INT (PK, identity) | |
| Price | INT | Rental price in NIS |
| IdMascir | INT (FK → Mascir) | |
| IsSet | BIT | Whether it comes as a set |
| Color | INT (FK → Colors) | |
| Size | NVARCHAR(50) | Letters (S/M/L) or numeric |
| MisShimoosh | INT | Times rented — lessor must update after each use |
| Notes | NVARCHAR(50) | Notes about the dress |
| ImagePath | NVARCHAR(50) | Filename stored in server `/Pic` folder |
| DressRating | INT | 1–5, crowd-sourced by renters |
| MisSet | INT (FK → SmalotSet) | 0 if not a set |

---

#### `SmalotSet`
Stores the number of pieces in a dress set (e.g. gown + jacket = 2).

---

## Project Structure

```
Malmalah-Overet/
│
├── Server/
│   ├── Model/                  # Domain entities
│   │   ├── BaseEntity.cs       # Abstract base with Id property
│   │   ├── Cities.cs
│   │   ├── Zeva.cs             # Color entity
│   │   ├── Mascir.cs           # Lessor entity
│   │   ├── Smalot.cs           # Dress entity
│   │   ├── SmalotSet.cs
│   │   └── Collections.cs      # Typed List<T> wrappers for all entities
│   │
│   ├── ViewModel/              # Data-access layer (ADO.NET)
│   │   ├── BaseDB.cs           # Abstract DB base — connection, Select, SaveChanges
│   │   ├── CitiesDB.cs
│   │   ├── ZevaDB.cs
│   │   ├── MascirDB.cs
│   │   ├── SmalotSetDB.cs
│   │   └── SmalotDB.cs         # Most complex — resolves FK joins in CreateModel
│   │
│   └── WcfService/
│       └── MalmalahService.cs  # Service facade: exposes all operations to the client
│                               # also handles image file I/O
│
├── Client/
│   └── WpfApp1/                # WPF application (XAML pages + code-behind)
│       └── Assets/             # Icons and decorative images
│
├── Database/
│   └── schema.sql              # Full DDL — run once to create the DB
│
└── README.md
```

---

## Key Features

### For Lessors (dress owners)
- Register with name, phone, email, city, and contact preferences
- List up to **10 dresses** per account (prevents commercial misuse)
- Per-dress details: price, color, size, set info, image, notes
- Receive and view ratings from renters

### For Renters (dress seekers)
- Browse the full catalog
- **Filter by:** max price, color
- View full dress details including lessor contact info and city
- **Rate** both the dress (1–5) and the lessor (1–5) after renting

### System-wide
- Image upload and server-side storage of dress photos
- Async WCF communication between client and server
- Graceful error handling with connection cleanup in `finally` blocks

---

## How It Works

### User Flow

```
Main Menu
│
├── Enter as LESSOR
│   └── Enter email
│       ├── Existing lessor → My Dress Catalog
│       │   ├── View / Search / Update dresses
│       │   └── Add new dress (up to 10)
│       └── New lessor → Register form → Confirmation → Catalog
│
└── Search Dresses
    └── Browse all listings
        ├── Filter by price / color
        └── Click dress → view details + lessor contact info
            └── Rate dress & lessor (after renting)
```

---

## Getting Started

### Prerequisites
- Visual Studio 2022
- .NET Framework 4.7.2+
- SQL Server LocalDB (included with Visual Studio)

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/your-username/malmalah-overet.git
   cd malmalah-overet
   ```

2. **Create the database**  
   Open SQL Server Object Explorer in Visual Studio, create a new LocalDB database named `DressDB`, then run:
   ```sql
   -- From Database/schema.sql
   ```

3. **Update the connection string** in `Server/ViewModel/BaseDB.cs` if your LocalDB instance name differs from `(LocalDB)\MSSQLLocalDB`.

4. **Build and run the Server project** first (WCF host must be running).

5. **Build and run the Client project** (WpfApp1).

---

## What I Learned

This project was my first full end-to-end software system. Looking back, the key things I took away:

- **Architecture thinking** — understanding why separating Model, ViewModel, and View matters when the codebase grows
- **SQL and ADO.NET** — writing parameterized queries, handling identity columns, and managing connection lifecycles properly
- **WCF communication** — setting up async client–server communication and serializing custom objects
- **Debugging persistence** — learning to search for a column name across the entire solution when a schema change broke things downstream
- **Iterative development** — every time I advanced a stage and found bugs in the previous one, I learned to test incrementally rather than all at once

---

## Future Improvements

If I were to continue developing this project, I would:

- **Move to a web platform** (ASP.NET Core API + React) so users don't need to install anything
- **Add in-app messaging** — a "Send Email" button so renters can contact lessors without leaving the app
- **Implement authentication** — proper login with hashed passwords instead of email lookup
- **Add image CDN** — store dress photos in cloud storage (e.g. Azure Blob) rather than the server filesystem
- **Parameterized SQL** — replace string-concatenated queries with `SqlParameter` objects to prevent SQL injection
- **Use an ORM** — Entity Framework Core would make the ViewModel layer significantly cleaner

---

## Author

**יסכה נריה** · Yiska Nariya  
Beit Elisheva School · Final Year CS Project · 2024  
Mentor: Mrs. Tzipora Marmrosh

---

*Built with 💗 and a lot of SQL debugging*
