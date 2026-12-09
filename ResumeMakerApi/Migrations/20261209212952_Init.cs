using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResumeMakerApi.Migrations;

/// <inheritdoc />
public partial class _20261209212952_Init : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "rma");

        migrationBuilder.CreateTable(
            name: "users",
            schema: "rma",
            columns: table => new
            {
                user_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                first_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                last_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                phone_number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                city = table.Column<string>(type: "nvarchar(max)", nullable: false),
                country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                is_selected = table.Column<bool>(type: "bit", nullable: false),
                position = table.Column<int>(type: "int", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.user_id);
            });

        migrationBuilder.CreateTable(
            name: "companies",
            schema: "rma",
            columns: table => new
            {
                company_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                job_title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                city = table.Column<string>(type: "nvarchar(max)", nullable: false),
                country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                website = table.Column<string>(type: "nvarchar(max)", nullable: false),
                work_mode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                applied_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                application_status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                gdpr_clause = table.Column<string>(type: "nvarchar(max)", nullable: false),
                show_gdpr_clause = table.Column<bool>(type: "bit", nullable: false),
                is_selected = table.Column<bool>(type: "bit", nullable: false),
                order = table.Column<int>(type: "int", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                user_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_companies", x => x.company_id);
                table.ForeignKey(
                    name: "FK_companies_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "rma",
                    principalTable: "users",
                    principalColumn: "user_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "links",
            schema: "rma",
            columns: table => new
            {
                link_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                is_active = table.Column<bool>(type: "bit", nullable: false),
                order = table.Column<int>(type: "int", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                user_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_links", x => x.link_id);
                table.ForeignKey(
                    name: "FK_links_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "rma",
                    principalTable: "users",
                    principalColumn: "user_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "resumes",
            schema: "rma",
            columns: table => new
            {
                resume_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                job_title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                summary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                is_selected = table.Column<bool>(type: "bit", nullable: false),
                order = table.Column<int>(type: "int", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                user_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_resumes", x => x.resume_id);
                table.ForeignKey(
                    name: "FK_resumes_users_user_id",
                    column: x => x.user_id,
                    principalSchema: "rma",
                    principalTable: "users",
                    principalColumn: "user_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "educatiions",
            schema: "rma",
            columns: table => new
            {
                education_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                institution_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                field_of_study = table.Column<string>(type: "nvarchar(max)", nullable: false),
                degree = table.Column<string>(type: "nvarchar(max)", nullable: false),
                start_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                end_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                order = table.Column<int>(type: "int", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                resume_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_educatiions", x => x.education_id);
                table.ForeignKey(
                    name: "FK_educatiions_resumes_resume_id",
                    column: x => x.resume_id,
                    principalSchema: "rma",
                    principalTable: "resumes",
                    principalColumn: "resume_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "experiences",
            schema: "rma",
            columns: table => new
            {
                experience_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                company_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                job_title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                start_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                end_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                order = table.Column<int>(type: "int", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                resume_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_experiences", x => x.experience_id);
                table.ForeignKey(
                    name: "FK_experiences_resumes_resume_id",
                    column: x => x.resume_id,
                    principalSchema: "rma",
                    principalTable: "resumes",
                    principalColumn: "resume_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "skill_categories",
            schema: "rma",
            columns: table => new
            {
                skill_category_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                order = table.Column<int>(type: "int", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                resume_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_skill_categories", x => x.skill_category_id);
                table.ForeignKey(
                    name: "FK_skill_categories_resumes_resume_id",
                    column: x => x.resume_id,
                    principalSchema: "rma",
                    principalTable: "resumes",
                    principalColumn: "resume_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "experience_descriptions",
            schema: "rma",
            columns: table => new
            {
                experience_description_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                order = table.Column<int>(type: "int", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                experience_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_experience_descriptions", x => x.experience_description_id);
                table.ForeignKey(
                    name: "FK_experience_descriptions_experiences_experience_id",
                    column: x => x.experience_id,
                    principalSchema: "rma",
                    principalTable: "experiences",
                    principalColumn: "experience_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "skills",
            schema: "rma",
            columns: table => new
            {
                skill_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                order = table.Column<int>(type: "int", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                skill_category_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_skills", x => x.skill_id);
                table.ForeignKey(
                    name: "FK_skills_skill_categories_skill_category_id",
                    column: x => x.skill_category_id,
                    principalSchema: "rma",
                    principalTable: "skill_categories",
                    principalColumn: "skill_category_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_companies_user_id",
            schema: "rma",
            table: "companies",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_educatiions_resume_id",
            schema: "rma",
            table: "educatiions",
            column: "resume_id");

        migrationBuilder.CreateIndex(
            name: "IX_experience_descriptions_experience_id",
            schema: "rma",
            table: "experience_descriptions",
            column: "experience_id");

        migrationBuilder.CreateIndex(
            name: "IX_experiences_resume_id",
            schema: "rma",
            table: "experiences",
            column: "resume_id");

        migrationBuilder.CreateIndex(
            name: "IX_links_user_id",
            schema: "rma",
            table: "links",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_resumes_user_id",
            schema: "rma",
            table: "resumes",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_skill_categories_resume_id",
            schema: "rma",
            table: "skill_categories",
            column: "resume_id");

        migrationBuilder.CreateIndex(
            name: "IX_skills_skill_category_id",
            schema: "rma",
            table: "skills",
            column: "skill_category_id");

        migrationBuilder.CreateIndex(
            name: "IX_users_email",
            schema: "rma",
            table: "users",
            column: "email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "companies",
            schema: "rma");

        migrationBuilder.DropTable(
            name: "educatiions",
            schema: "rma");

        migrationBuilder.DropTable(
            name: "experience_descriptions",
            schema: "rma");

        migrationBuilder.DropTable(
            name: "links",
            schema: "rma");

        migrationBuilder.DropTable(
            name: "skills",
            schema: "rma");

        migrationBuilder.DropTable(
            name: "experiences",
            schema: "rma");

        migrationBuilder.DropTable(
            name: "skill_categories",
            schema: "rma");

        migrationBuilder.DropTable(
            name: "resumes",
            schema: "rma");

        migrationBuilder.DropTable(
            name: "users",
            schema: "rma");
    }
}
