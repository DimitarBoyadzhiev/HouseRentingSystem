using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HouseRentingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UserClaimsAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetUserClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "UserId" },
                values: new object[,]
                {
                    { 5, "user:fullname", "Agent Agentov", "dea12856-c198-4129-b3f3-b893d8395082" },
                    { 6, "user:fullname", "Guest Guestov", "6d5800ce-d726-4fc8-83d9-d6b3ac1f591e" },
                    { 7, "user:fullname", "Admin Adminov", "8a81e910-59a3-4681-8dd6-bc06f57607ab" }
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6d5800ce-d726-4fc8-83d9-d6b3ac1f591e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "bbac2884-ad2e-4a8e-b3e4-9c538ebf1ee1", "AQAAAAIAAYagAAAAEHsWZx11NtO4L+gy/qFppb5v8960pzNXxxnPQ9xxZn9t33QobqWYZf4B7nx/QgYxkA==", "22ab485d-cbab-48e0-b81e-07429c1c3224" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8a81e910-59a3-4681-8dd6-bc06f57607ab",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5a34abec-3742-48a8-bbaf-185b6e335420", "AQAAAAIAAYagAAAAENbshZieHh5PNuv3UzgGmnlYoiftcaAU2mdZp3es+7u9s+dXvj9A1+FCrwuFy0OSNQ==", "efff1b49-fecb-4c9f-9bf4-f6e764cef049" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dea12856-c198-4129-b3f3-b893d8395082",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "81398f21-d1fd-4be4-8cc6-e12e4bf2f7f4", "AQAAAAIAAYagAAAAEEFgdLlUvPx17U49vm5CuJdq3hfF+vjOf1upYYbRyNEuHDTwysfn0Ttd2zlW3k5BXQ==", "24b94421-d6d6-4d51-a702-ef5ae8baf985" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserClaims",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AspNetUserClaims",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AspNetUserClaims",
                keyColumn: "Id",
                keyValue: 7);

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
        }
    }
}
