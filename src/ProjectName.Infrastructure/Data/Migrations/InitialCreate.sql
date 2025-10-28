CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;
CREATE EXTENSION IF NOT EXISTS vector;

CREATE TABLE "Contexts" (
    "Id" uuid NOT NULL,
    "Background" character varying(2000) NOT NULL,
    "Constraints" character varying(2000) NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_Contexts" PRIMARY KEY ("Id")
);

CREATE TABLE "Formats" (
    "Id" uuid NOT NULL,
    "OutputStructure" character varying(2000) NOT NULL,
    "Rules" character varying(2000) NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_Formats" PRIMARY KEY ("Id")
);

CREATE TABLE "Intents" (
    "Id" uuid NOT NULL,
    "Goal" character varying(500) NOT NULL,
    "Description" character varying(2000) NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_Intents" PRIMARY KEY ("Id")
);

CREATE TABLE "Personas" (
    "Id" uuid NOT NULL,
    "Role" character varying(200) NOT NULL,
    "Expertise" character varying(1000) NOT NULL,
    "Voice" character varying(1000) NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_Personas" PRIMARY KEY ("Id")
);

CREATE TABLE "Thoughts" (
    "Id" uuid NOT NULL,
    "ReasoningProcess" character varying(2000) NOT NULL,
    "Steps" character varying(2000) NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_Thoughts" PRIMARY KEY ("Id")
);

CREATE TABLE "Prompts" (
    "Id" uuid NOT NULL,
    "Name" character varying(200) NOT NULL,
    "Version" character varying(50) NOT NULL,
    "State" character varying(50) NOT NULL,
    "PersonaId" uuid,
    "IntentId" uuid,
    "ContextId" uuid,
    "FormatId" uuid,
    "ThoughtId" uuid,
    "Tags" text[] NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_Prompts" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Prompts_Contexts_ContextId" FOREIGN KEY ("ContextId") REFERENCES "Contexts" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_Prompts_Formats_FormatId" FOREIGN KEY ("FormatId") REFERENCES "Formats" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_Prompts_Intents_IntentId" FOREIGN KEY ("IntentId") REFERENCES "Intents" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_Prompts_Personas_PersonaId" FOREIGN KEY ("PersonaId") REFERENCES "Personas" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_Prompts_Thoughts_ThoughtId" FOREIGN KEY ("ThoughtId") REFERENCES "Thoughts" ("Id") ON DELETE SET NULL
);

CREATE TABLE "Constraints" (
    "Id" uuid NOT NULL,
    "Boundary" character varying(500) NOT NULL,
    "Requirements" character varying(2000) NOT NULL,
    "PromptId" uuid NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone NOT NULL,
    "IsDeleted" boolean NOT NULL,
    CONSTRAINT "PK_Constraints" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Constraints_Prompts_PromptId" FOREIGN KEY ("PromptId") REFERENCES "Prompts" ("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_Constraints_PromptId" ON "Constraints" ("PromptId");

CREATE INDEX "IX_Prompts_ContextId" ON "Prompts" ("ContextId");

CREATE INDEX "IX_Prompts_FormatId" ON "Prompts" ("FormatId");

CREATE INDEX "IX_Prompts_IntentId" ON "Prompts" ("IntentId");

CREATE INDEX "IX_Prompts_PersonaId" ON "Prompts" ("PersonaId");

CREATE INDEX "IX_Prompts_ThoughtId" ON "Prompts" ("ThoughtId");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20251028011301_InitialCreate', '9.0.10');

COMMIT;

