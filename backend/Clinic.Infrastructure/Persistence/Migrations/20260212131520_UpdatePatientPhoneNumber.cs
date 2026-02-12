using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clinic.Clinic.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePatientPhoneNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_patients_TenantId_Email",
                table: "patients");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "patients",
                newName: "PhoneNumber");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "patients",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<Guid>(
                name: "PrimaryBranchId",
                table: "patients",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_patients_TenantId_PhoneNumber",
                table: "patients",
                columns: new[] { "TenantId", "PhoneNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_patients_TenantId_PhoneNumber",
                table: "patients");

            migrationBuilder.DropColumn(
                name: "PrimaryBranchId",
                table: "patients");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "patients",
                newName: "Phone");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "patients",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_patients_TenantId_Email",
                table: "patients",
                columns: new[] { "TenantId", "Email" },
                unique: true);
        }
    }
}
