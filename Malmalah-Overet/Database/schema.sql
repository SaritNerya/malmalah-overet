-- =============================================================
--  Malmalah Overet – Database Schema
--  Evening Dress Rental Platform
-- =============================================================

-- ── Cities ────────────────────────────────────────────────────
CREATE TABLE [dbo].[Cities] (
    [Id]   INT           IDENTITY (1, 1) NOT NULL,
    [City] NVARCHAR (50) NULL,
    CONSTRAINT [PK_Cities] PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- ── Colors ────────────────────────────────────────────────────
CREATE TABLE [dbo].[Colors] (
    [Id]        INT           IDENTITY (1, 1) NOT NULL,
    [ColorName] NVARCHAR (50) NULL,
    CONSTRAINT [PK_Colors] PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- Seed color data
INSERT INTO [dbo].[Colors] (ColorName) VALUES
    (N'ירוק'), (N'כתום'), (N'שחור'), (N'אדום'), (N'וורד'),
    (N'בז'), (N'שמנת'), (N'לבן'), (N'כסף'), (N'אפור'),
    (N'תכלת'), (N'כחול'), (N'טורקיז'), (N'חום'), (N'וורד עתיק');

-- ── SmalotSet ─────────────────────────────────────────────────
CREATE TABLE [dbo].[SmalotSet] (
    [Id]         INT IDENTITY (1, 1) NOT NULL,
    [PieceCount] INT NULL,
    CONSTRAINT [PK_SmalotSet] PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- ── Mascir (Lessors) ──────────────────────────────────────────
CREATE TABLE [dbo].[Mascir] (
    [Id]        INT           IDENTITY (1, 1) NOT NULL,
    [Name]      NVARCHAR (50) NULL,
    [Telephone] NVARCHAR (50) NULL,
    [Mail]      NVARCHAR (50) NULL,
    [Notes]     NVARCHAR (50) NULL,  -- Earot: e.g. preferred contact hours
    [Rating]    INT           DEFAULT ((0)) NULL,
    [City]      INT           NULL,
    CONSTRAINT [PK_Mascir] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Mascir_Cities] FOREIGN KEY ([City]) REFERENCES [dbo].[Cities] ([Id])
);

-- ── Smalot (Dresses) ──────────────────────────────────────────
CREATE TABLE [dbo].[Smalot] (
    [Id]          INT           IDENTITY (1, 1) NOT NULL,
    [Price]       INT           NULL,
    [IdMascir]    INT           NULL,
    [IsSet]       BIT           NULL,
    [Color]       INT           NULL,
    [Size]        NVARCHAR (50) NULL,
    [MisShimoosh] INT           NULL,   -- Times rented
    [Notes]       NVARCHAR (50) NULL,   -- Earot
    [ImagePath]   NVARCHAR (50) NULL,   -- Pic: stored filename
    [DressRating] INT           DEFAULT ((0)) NULL,
    [MisSet]      INT           DEFAULT ((0)) NULL,
    CONSTRAINT [PK_Smalot]         PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Smalot_Mascir]  FOREIGN KEY ([IdMascir]) REFERENCES [dbo].[Mascir]    ([Id]),
    CONSTRAINT [FK_Smalot_Color]   FOREIGN KEY ([Color])    REFERENCES [dbo].[Colors]    ([Id]),
    CONSTRAINT [FK_Smalot_Set]     FOREIGN KEY ([MisSet])   REFERENCES [dbo].[SmalotSet] ([Id])
);
