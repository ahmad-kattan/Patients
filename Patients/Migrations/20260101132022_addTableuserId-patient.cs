using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Patients.Migrations
{
    public partial class addTableuserIdpatient : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1f87c687-d4c9-4285-824a-992bfb4a9c5a");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "876447bb-6331-4c87-9c1d-ffe6d026f39e");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "patients",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "98dfbab0-f739-4264-940c-5ec2f8a9db5b", "ea64db1a-3851-456c-93c2-1eea65204dd1", "User", "USER" });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "d267da4a-f1ec-46a8-81ff-79a1d60fd94d", "69caa973-3ce1-48c3-b147-5f18cb856cbc", "Admin", "ADMIN" });

            migrationBuilder.CreateIndex(
                name: "IX_patients_UserId",
                table: "patients",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_patients_AspNetUsers_UserId",
                table: "patients",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_patients_AspNetUsers_UserId",
                table: "patients");

            migrationBuilder.DropIndex(
                name: "IX_patients_UserId",
                table: "patients");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "98dfbab0-f739-4264-940c-5ec2f8a9db5b");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d267da4a-f1ec-46a8-81ff-79a1d60fd94d");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "patients");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "1f87c687-d4c9-4285-824a-992bfb4a9c5a", "3c5f23e4-373e-4529-a543-504523cf54e7", "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "876447bb-6331-4c87-9c1d-ffe6d026f39e", "62fdb9db-34a6-4455-a938-1942880d02f6", "User", "USER" });
        }
    }
}
