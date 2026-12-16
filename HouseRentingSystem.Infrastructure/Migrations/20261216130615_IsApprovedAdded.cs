using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HouseRentingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IsApprovedAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Houses",
                type: "bit",
                nullable: false,
                defaultValue: false,
                comment: "Is the house approved by admin");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6d5800ce-d726-4fc8-83d9-d6b3ac1f591e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "424afc3e-a47a-485d-b73b-bcd7ade90874", "AQAAAAIAAYagAAAAELHVyDQ7IPtDY0FPEBo30DDU/y2PdBqWo8Juw/uvXdckGjQ81/Q1RKJIRm5iNzlnog==", "df5f4500-0a09-4755-aa11-d3b5cb37ad86" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8a81e910-59a3-4681-8dd6-bc06f57607ab",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "ef902bfd-eda3-4221-80f4-3db432ec4a1a", "AQAAAAIAAYagAAAAEFN4yC3W2jywEXoIlVYdSAJjHtY/OoztaNvwvfZ0s3cyLW5prglwRs92kAhZxIOp+g==", "cf6f6afe-41d4-4582-b59b-4474e7a459e4" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dea12856-c198-4129-b3f3-b893d8395082",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "bd16963c-8740-4857-9d63-6e54f52294df", "AQAAAAIAAYagAAAAEOBlus2EsiV2evz54RCTrWXGXomLhITzLNAmvbkhbfkz8yAxWK/2zabwtOnSlFzBUg==", "34202fd9-2c27-4bde-a6c1-07f2b4f2b6d8" });

            migrationBuilder.UpdateData(
                table: "Houses",
                keyColumn: "Id",
                keyValue: 1,
                column: "IsApproved",
                value: false);

            migrationBuilder.UpdateData(
                table: "Houses",
                keyColumn: "Id",
                keyValue: 2,
                column: "IsApproved",
                value: false);

            migrationBuilder.UpdateData(
                table: "Houses",
                keyColumn: "Id",
                keyValue: 3,
                column: "IsApproved",
                value: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Houses");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6d5800ce-d726-4fc8-83d9-d6b3ac1f591e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f0b9c71c-c33f-42dd-98eb-6fe1ff6889a3", "AQAAAAIAAYagAAAAEKWR/84j+b+uxcAB5aYdL2XuRKCOV0qRY+B8WTaHSQZ+sHv0BJGi6tgixyv/sl1x+w==", "3010669b-2f05-48c4-8013-b16d503dda65" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8a81e910-59a3-4681-8dd6-bc06f57607ab",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "98807d1e-5e5b-486a-95b2-f130747116fb", "AQAAAAIAAYagAAAAEOtDsIxiyVD7r3p54xL9i6VO+QiuGrJbrBvKvWZ81cVHONzql886mLZhY+VLeLD2Ew==", "7091939a-814b-444a-afa5-62e61a81e13a" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dea12856-c198-4129-b3f3-b893d8395082",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d2edce4d-601e-4365-b0d4-c08fd3693582", "AQAAAAIAAYagAAAAEIwvWm6MZqQnxebPyRaUEyRvTiCWyf1pMZi0NetDLXjkBoRYhaOuifXFOfpSP6eelA==", "bc17144e-4f1d-4d93-ae4e-f26e0fff41c0" });
        }
    }
}
