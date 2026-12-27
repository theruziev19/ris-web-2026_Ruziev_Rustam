using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "repair_request_numbers",
                startValue: 1000L);

            migrationBuilder.CreateTable(
                name: "sites",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'8', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sites", x => x.id);
                    table.UniqueConstraint("AK_sites_name", x => x.name);
                    table.CheckConstraint("sites_name_check", "btrim(name) <> ''");
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'20', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                    table.CheckConstraint("users_name_check", "btrim(name) <> ''");
                    table.CheckConstraint("users_role_check", "role IN ('Dispatcher', 'Engineer', 'ChiefEngineer')");
                });

            migrationBuilder.CreateTable(
                name: "repair_requests",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    number = table.Column<string>(type: "text", nullable: false, defaultValueSql: "'НР-' || nextval('repair_request_numbers')::text"),
                    title = table.Column<string>(type: "text", maxLength: 80, nullable: false),
                    description = table.Column<string>(type: "text", maxLength: 500, nullable: false),
                    site_id = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false, defaultValue: "New"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    created_by_user_id = table.Column<int>(type: "integer", nullable: false),
                    assignee_user_id = table.Column<int>(type: "integer", nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    finished_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    cancellation_reason = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_repair_requests", x => x.id);
                    table.CheckConstraint("repair_requests_description_check", "char_length(btrim(description)) BETWEEN 10 AND 500");
                    table.CheckConstraint("repair_requests_number_check", "btrim(number) <> ''");
                    table.CheckConstraint("repair_requests_reason_check", "(status = 'Cancelled' AND cancellation_reason IS NOT NULL AND btrim(cancellation_reason) <> '')\nOR (status <> 'Cancelled' AND cancellation_reason IS NULL)");
                    table.CheckConstraint("repair_requests_status_check", "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                    table.CheckConstraint("repair_requests_time_check", "(started_at IS NULL OR started_at >= created_at)\nAND (finished_at IS NULL OR finished_at >= started_at)");
                    table.CheckConstraint("repair_requests_title_check", "char_length(btrim(title)) BETWEEN 5 AND 80");
                    table.CheckConstraint("repair_requests_work_check", "(status = 'New' AND started_at IS NULL AND finished_at IS NULL)\nOR (status = 'InProgress' AND assignee_user_id IS NOT NULL\n    AND started_at IS NOT NULL AND finished_at IS NULL)\nOR (status IN ('Closed', 'Cancelled') AND assignee_user_id IS NOT NULL\n    AND started_at IS NOT NULL AND finished_at IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_repair_requests_sites_site_id",
                        column: x => x.site_id,
                        principalTable: "sites",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_repair_requests_users_assignee_user_id",
                        column: x => x.assignee_user_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_repair_requests_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.InsertData(
                table: "sites",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 2, "Водозабор" },
                    { 4, "Охлаждение" },
                    { 7, "Машинный зал" }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "name", "role" },
                values: new object[,]
                {
                    { 3, "Ольга Соколова", "Dispatcher" },
                    { 5, "Иван Орлов", "Engineer" },
                    { 17, "Анна Белова", "Engineer" },
                    { 18, "Марат Сафин", "Engineer" },
                    { 19, "Лев Петров", "ChiefEngineer" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_repair_requests_assignee_user_id",
                table: "repair_requests",
                column: "assignee_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_repair_requests_created_by_user_id",
                table: "repair_requests",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "repair_requests_number_key",
                table: "repair_requests",
                column: "number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "repair_requests_site_id_idx",
                table: "repair_requests",
                column: "site_id");

            migrationBuilder.CreateIndex(
                name: "repair_requests_status_idx",
                table: "repair_requests",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "repair_requests");

            migrationBuilder.DropTable(
                name: "sites");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropSequence(
                name: "repair_request_numbers");
        }
    }
}
