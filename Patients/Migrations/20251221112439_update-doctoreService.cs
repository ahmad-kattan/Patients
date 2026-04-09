using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Patients.Migrations
{
    public partial class updatedoctoreService : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DoctorServices_ServiceId",
                table: "DoctorServices");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorServices_ServiceId_DoctorId",
                table: "DoctorServices",
                columns: new[] { "ServiceId", "DoctorId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DoctorServices_ServiceId_DoctorId",
                table: "DoctorServices");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorServices_ServiceId",
                table: "DoctorServices",
                column: "ServiceId");
        }
    }
}
