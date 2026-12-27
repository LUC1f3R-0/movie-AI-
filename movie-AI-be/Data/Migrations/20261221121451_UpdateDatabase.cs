using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace movie_AI_be.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Hashed_Password",
                table: "users");

            migrationBuilder.DropColumn(
                name: "temp_otp_Hashed",
                table: "users");

            migrationBuilder.RenameColumn(
                name: "temp_otp_TimeOut",
                table: "users",
                newName: "TempOtpTimeOut");

            migrationBuilder.RenameColumn(
                name: "Updated_atutc",
                table: "users",
                newName: "UpdatedAtUtc");

            migrationBuilder.RenameColumn(
                name: "Otp_Expired_atutc",
                table: "users",
                newName: "OtpExpiredAtUtc");

            migrationBuilder.RenameColumn(
                name: "Created_atutc",
                table: "users",
                newName: "CreatedAtUtc");

            migrationBuilder.RenameColumn(
                name: "Updated_atutc",
                table: "sessions",
                newName: "UpdatedAtUtc");

            migrationBuilder.RenameColumn(
                name: "Revoked_atutc",
                table: "sessions",
                newName: "RevokedAtUtc");

            migrationBuilder.RenameColumn(
                name: "Expired_atutc",
                table: "sessions",
                newName: "ExpiredAtUtc");

            migrationBuilder.RenameColumn(
                name: "Created_atutc",
                table: "sessions",
                newName: "CreatedAtUtc");

            migrationBuilder.RenameIndex(
                name: "IX_sessions_Expired_atutc",
                table: "sessions",
                newName: "IX_sessions_ExpiredAtUtc");

            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "users",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "users",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsVerified",
                table: "users",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddColumn<string>(
                name: "HashedPassword",
                table: "users",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TempOtpHashed",
                table: "users",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "contents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ContentUuid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Year = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Poster = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    Description = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: false),
                    YoutubeLink = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    IsMembersOnly = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "genres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GenreUuid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    GenreName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_genres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "content_genres",
                columns: table => new
                {
                    ContentId = table.Column<int>(type: "integer", nullable: false),
                    GenreId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_content_genres", x => new { x.ContentId, x.GenreId });
                    table.ForeignKey(
                        name: "FK_content_genres_contents_ContentId",
                        column: x => x.ContentId,
                        principalTable: "contents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_content_genres_genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_content_genres_GenreId",
                table: "content_genres",
                column: "GenreId");

            migrationBuilder.CreateIndex(
                name: "IX_contents_ContentUuid",
                table: "contents",
                column: "ContentUuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_genres_GenreName",
                table: "genres",
                column: "GenreName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_genres_GenreUuid",
                table: "genres",
                column: "GenreUuid",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "content_genres");

            migrationBuilder.DropTable(
                name: "contents");

            migrationBuilder.DropTable(
                name: "genres");

            migrationBuilder.DropColumn(
                name: "HashedPassword",
                table: "users");

            migrationBuilder.DropColumn(
                name: "TempOtpHashed",
                table: "users");

            migrationBuilder.RenameColumn(
                name: "UpdatedAtUtc",
                table: "users",
                newName: "Updated_atutc");

            migrationBuilder.RenameColumn(
                name: "TempOtpTimeOut",
                table: "users",
                newName: "temp_otp_TimeOut");

            migrationBuilder.RenameColumn(
                name: "OtpExpiredAtUtc",
                table: "users",
                newName: "Otp_Expired_atutc");

            migrationBuilder.RenameColumn(
                name: "CreatedAtUtc",
                table: "users",
                newName: "Created_atutc");

            migrationBuilder.RenameColumn(
                name: "UpdatedAtUtc",
                table: "sessions",
                newName: "Updated_atutc");

            migrationBuilder.RenameColumn(
                name: "RevokedAtUtc",
                table: "sessions",
                newName: "Revoked_atutc");

            migrationBuilder.RenameColumn(
                name: "ExpiredAtUtc",
                table: "sessions",
                newName: "Expired_atutc");

            migrationBuilder.RenameColumn(
                name: "CreatedAtUtc",
                table: "sessions",
                newName: "Created_atutc");

            migrationBuilder.RenameIndex(
                name: "IX_sessions_ExpiredAtUtc",
                table: "sessions",
                newName: "IX_sessions_Expired_atutc");

            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "users",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsVerified",
                table: "users",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Hashed_Password",
                table: "users",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "temp_otp_Hashed",
                table: "users",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
