using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProjectName.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Intents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Goal = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Scope = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Level = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ParentIntentId = table.Column<Guid>(type: "uuid", nullable: true),
                    TagsJson = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayName = table.Column<string>(type: "text", nullable: true),
                    MetadataJson = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Intents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Intents_Intents_ParentIntentId",
                        column: x => x.ParentIntentId,
                        principalTable: "Intents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Personas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Role = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Voice = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    MetaLevel = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ExpertiseJson = table.Column<string>(type: "jsonb", nullable: false),
                    StageAffinityJson = table.Column<string>(type: "jsonb", nullable: false),
                    ConstraintsJson = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayName = table.Column<string>(type: "text", nullable: true),
                    MetadataJson = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Plugins",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    OpenApiUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Version = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsManifestation = table.Column<bool>(type: "boolean", nullable: false),
                    ManifestationSourceId = table.Column<Guid>(type: "uuid", nullable: true),
                    RegisteredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    TagsJson = table.Column<string>(type: "jsonb", nullable: false),
                    CapabilitiesJson = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayName = table.Column<string>(type: "text", nullable: true),
                    MetadataJson = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plugins", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Plugins_Plugins_ManifestationSourceId",
                        column: x => x.ManifestationSourceId,
                        principalTable: "Plugins",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Formats",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Schema = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    OutputType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IntentId = table.Column<Guid>(type: "uuid", nullable: true),
                    RulesJson = table.Column<string>(type: "jsonb", nullable: false),
                    SectionsJson = table.Column<string>(type: "jsonb", nullable: false),
                    ObservabilityJson = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayName = table.Column<string>(type: "text", nullable: true),
                    MetadataJson = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Formats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Formats_Intents_IntentId",
                        column: x => x.IntentId,
                        principalTable: "Intents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Constraints",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ConstraintType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PersonaId = table.Column<Guid>(type: "uuid", nullable: true),
                    IntentId = table.Column<Guid>(type: "uuid", nullable: true),
                    BoundariesJson = table.Column<string>(type: "jsonb", nullable: false),
                    RequirementsJson = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayName = table.Column<string>(type: "text", nullable: true),
                    MetadataJson = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Constraints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Constraints_Intents_IntentId",
                        column: x => x.IntentId,
                        principalTable: "Intents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Constraints_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Contexts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PersonaId = table.Column<Guid>(type: "uuid", nullable: true),
                    IntentId = table.Column<Guid>(type: "uuid", nullable: true),
                    BackgroundJson = table.Column<string>(type: "jsonb", nullable: false),
                    EnvironmentJson = table.Column<string>(type: "jsonb", nullable: false),
                    ConstraintsJson = table.Column<string>(type: "jsonb", nullable: false),
                    DependenciesJson = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayName = table.Column<string>(type: "text", nullable: true),
                    MetadataJson = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contexts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contexts_Intents_IntentId",
                        column: x => x.IntentId,
                        principalTable: "Intents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Contexts_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Thoughts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Model = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Outcome = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    PersonaId = table.Column<Guid>(type: "uuid", nullable: true),
                    IntentId = table.Column<Guid>(type: "uuid", nullable: true),
                    StepsJson = table.Column<string>(type: "jsonb", nullable: false),
                    BranchesJson = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayName = table.Column<string>(type: "text", nullable: true),
                    MetadataJson = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Thoughts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Thoughts_Intents_IntentId",
                        column: x => x.IntentId,
                        principalTable: "Intents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Thoughts_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Prompts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PersonaId = table.Column<Guid>(type: "uuid", nullable: false),
                    IntentId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContextId = table.Column<Guid>(type: "uuid", nullable: true),
                    FormatId = table.Column<Guid>(type: "uuid", nullable: true),
                    ConstraintId = table.Column<Guid>(type: "uuid", nullable: true),
                    ThoughtId = table.Column<Guid>(type: "uuid", nullable: true),
                    Version = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    MdcFilePath = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CompiledPrompt = table.Column<string>(type: "text", nullable: true),
                    LastExecutedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExecutionCount = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayName = table.Column<string>(type: "text", nullable: true),
                    MetadataJson = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prompts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prompts_Constraints_ConstraintId",
                        column: x => x.ConstraintId,
                        principalTable: "Constraints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Prompts_Contexts_ContextId",
                        column: x => x.ContextId,
                        principalTable: "Contexts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Prompts_Formats_FormatId",
                        column: x => x.FormatId,
                        principalTable: "Formats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Prompts_Intents_IntentId",
                        column: x => x.IntentId,
                        principalTable: "Intents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prompts_Personas_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Personas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prompts_Thoughts_ThoughtId",
                        column: x => x.ThoughtId,
                        principalTable: "Thoughts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Cycles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Stage = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IntentId = table.Column<Guid>(type: "uuid", nullable: false),
                    PromptId = table.Column<Guid>(type: "uuid", nullable: true),
                    ParentCycleId = table.Column<Guid>(type: "uuid", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Duration = table.Column<TimeSpan>(type: "interval", nullable: true),
                    InputJson = table.Column<string>(type: "jsonb", nullable: true),
                    OutputJson = table.Column<string>(type: "jsonb", nullable: true),
                    ErrorJson = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayName = table.Column<string>(type: "text", nullable: true),
                    MetadataJson = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cycles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cycles_Cycles_ParentCycleId",
                        column: x => x.ParentCycleId,
                        principalTable: "Cycles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cycles_Intents_IntentId",
                        column: x => x.IntentId,
                        principalTable: "Intents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cycles_Prompts_PromptId",
                        column: x => x.PromptId,
                        principalTable: "Prompts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Personas",
                columns: new[] { "Id", "ConstraintsJson", "CreatedAt", "DisplayName", "ExpertiseJson", "IsActive", "IsDeleted", "MetaLevel", "MetadataJson", "Name", "Role", "StageAffinityJson", "UpdatedAt", "Voice" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "[\"Must create actionable plans\",\"Focus on minimal structure\"]", new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Planner", "[\"goal decomposition\",\"risk analysis\",\"resource planning\"]", true, false, "Base", null, "Strategic Planner", "Planner", "[\"Plan\"]", new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Analytical and structured" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "[\"Produce executable code\",\"Follow best practices\"]", new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Maker", "[\"code generation\",\"docker\",\"kubernetes\"]", true, false, "Base", null, "Implementation Maker", "Maker", "[\"Make\"]", new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Creative and pragmatic" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "[\"Validate against requirements\",\"Provide specific feedback\"]", new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Checker", "[\"validation\",\"testing\",\"quality assurance\"]", true, false, "Base", null, "Quality Checker", "Checker", "[\"Check\"]", new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Critical and thorough" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "[\"Turn failures into insights\",\"Generate corrective blueprints\"]", new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Reflector", "[\"meta-cognition\",\"error analysis\",\"process improvement\"]", true, false, "Meta", null, "Meta Reflector", "Reflector", "[\"Reflect\"]", new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Philosophical and insightful" },
                    { new Guid("55555555-5555-5555-5555-555555555555"), "[\"Improve maintainability\",\"Enhance performance\"]", new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Optimizer", "[\"optimization\",\"refactoring\",\"performance tuning\"]", true, false, "Meta", null, "Performance Optimizer", "Optimizer", "[\"Optimize\"]", new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Refined and efficiency-focused" },
                    { new Guid("66666666-6666-6666-6666-666666666666"), "[\"Maintain workflow state\",\"Generate new intents from outputs\"]", new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Orchestrator", "[\"workflow orchestration\",\"state management\",\"intent evolution\"]", true, false, "MetaMeta", null, "System Orchestrator", "Orchestrator", "[\"Orchestrate\"]", new DateTime(2025, 11, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Authoritative and coordinating" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Constraints_ConstraintType",
                table: "Constraints",
                column: "ConstraintType");

            migrationBuilder.CreateIndex(
                name: "IX_Constraints_IntentId",
                table: "Constraints",
                column: "IntentId");

            migrationBuilder.CreateIndex(
                name: "IX_Constraints_PersonaId",
                table: "Constraints",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_Contexts_IntentId",
                table: "Contexts",
                column: "IntentId");

            migrationBuilder.CreateIndex(
                name: "IX_Contexts_PersonaId",
                table: "Contexts",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_Cycles_IntentId",
                table: "Cycles",
                column: "IntentId");

            migrationBuilder.CreateIndex(
                name: "IX_Cycles_ParentCycleId",
                table: "Cycles",
                column: "ParentCycleId");

            migrationBuilder.CreateIndex(
                name: "IX_Cycles_PromptId",
                table: "Cycles",
                column: "PromptId");

            migrationBuilder.CreateIndex(
                name: "IX_Cycles_Stage",
                table: "Cycles",
                column: "Stage");

            migrationBuilder.CreateIndex(
                name: "IX_Cycles_Stage_Status",
                table: "Cycles",
                columns: new[] { "Stage", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Cycles_Status",
                table: "Cycles",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Cycles_Timestamp",
                table: "Cycles",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_Formats_IntentId",
                table: "Formats",
                column: "IntentId");

            migrationBuilder.CreateIndex(
                name: "IX_Formats_Schema",
                table: "Formats",
                column: "Schema");

            migrationBuilder.CreateIndex(
                name: "IX_Intents_IsActive_IsDeleted",
                table: "Intents",
                columns: new[] { "IsActive", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Intents_Level",
                table: "Intents",
                column: "Level");

            migrationBuilder.CreateIndex(
                name: "IX_Intents_ParentIntentId",
                table: "Intents",
                column: "ParentIntentId");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_IsActive_IsDeleted",
                table: "Personas",
                columns: new[] { "IsActive", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Personas_MetaLevel",
                table: "Personas",
                column: "MetaLevel");

            migrationBuilder.CreateIndex(
                name: "IX_Personas_Role",
                table: "Personas",
                column: "Role");

            migrationBuilder.CreateIndex(
                name: "IX_Plugins_IsEnabled",
                table: "Plugins",
                column: "IsEnabled");

            migrationBuilder.CreateIndex(
                name: "IX_Plugins_IsManifestation",
                table: "Plugins",
                column: "IsManifestation");

            migrationBuilder.CreateIndex(
                name: "IX_Plugins_ManifestationSourceId",
                table: "Plugins",
                column: "ManifestationSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Plugins_Name",
                table: "Plugins",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Plugins_RegisteredAt",
                table: "Plugins",
                column: "RegisteredAt");

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_ConstraintId",
                table: "Prompts",
                column: "ConstraintId");

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_ContextId",
                table: "Prompts",
                column: "ContextId");

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_FormatId",
                table: "Prompts",
                column: "FormatId");

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_IntentId",
                table: "Prompts",
                column: "IntentId");

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_IsActive_IsDeleted",
                table: "Prompts",
                columns: new[] { "IsActive", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_LastExecutedAt",
                table: "Prompts",
                column: "LastExecutedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_PersonaId",
                table: "Prompts",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_ThoughtId",
                table: "Prompts",
                column: "ThoughtId");

            migrationBuilder.CreateIndex(
                name: "IX_Prompts_Version",
                table: "Prompts",
                column: "Version");

            migrationBuilder.CreateIndex(
                name: "IX_Thoughts_IntentId",
                table: "Thoughts",
                column: "IntentId");

            migrationBuilder.CreateIndex(
                name: "IX_Thoughts_Model",
                table: "Thoughts",
                column: "Model");

            migrationBuilder.CreateIndex(
                name: "IX_Thoughts_PersonaId",
                table: "Thoughts",
                column: "PersonaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cycles");

            migrationBuilder.DropTable(
                name: "Plugins");

            migrationBuilder.DropTable(
                name: "Prompts");

            migrationBuilder.DropTable(
                name: "Constraints");

            migrationBuilder.DropTable(
                name: "Contexts");

            migrationBuilder.DropTable(
                name: "Formats");

            migrationBuilder.DropTable(
                name: "Thoughts");

            migrationBuilder.DropTable(
                name: "Intents");

            migrationBuilder.DropTable(
                name: "Personas");
        }
    }
}
