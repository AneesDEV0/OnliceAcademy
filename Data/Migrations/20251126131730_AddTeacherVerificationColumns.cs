using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTeacherVerificationColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "TeacherProfiles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerifiedAt",
                table: "TeacherProfiles",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "PlatformInfo",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastUpdated",
                value: new DateTime(2025, 11, 26, 13, 17, 29, 469, DateTimeKind.Utc).AddTicks(2488));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "TeacherProfiles");

            migrationBuilder.DropColumn(
                name: "VerifiedAt",
                table: "TeacherProfiles");

            migrationBuilder.UpdateData(
                table: "PlatformInfo",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastUpdated",
                value: new DateTime(2025, 11, 12, 21, 11, 56, 353, DateTimeKind.Utc).AddTicks(3006));
        }
    }
}
