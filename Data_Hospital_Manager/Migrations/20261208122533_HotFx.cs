using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data_Hospital_Manager.Migrations
{
    /// <inheritdoc />
    public partial class HotFx : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "DoctorPatients",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Hospitals",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2026, 12, 8, 14, 25, 33, 369, DateTimeKind.Local).AddTicks(5660));

            migrationBuilder.UpdateData(
                table: "Hospitals",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2026, 12, 8, 14, 25, 33, 369, DateTimeKind.Local).AddTicks(5712));

            migrationBuilder.CreateIndex(
                name: "IX_DoctorPatients_UserId",
                table: "DoctorPatients",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorPatients_AspNetUsers_UserId",
                table: "DoctorPatients",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorPatients_AspNetUsers_UserId",
                table: "DoctorPatients");

            migrationBuilder.DropIndex(
                name: "IX_DoctorPatients_UserId",
                table: "DoctorPatients");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "DoctorPatients");

            migrationBuilder.UpdateData(
                table: "Hospitals",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2026, 12, 8, 14, 8, 17, 767, DateTimeKind.Local).AddTicks(6621));

            migrationBuilder.UpdateData(
                table: "Hospitals",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2026, 12, 8, 14, 8, 17, 767, DateTimeKind.Local).AddTicks(6665));
        }
    }
}
