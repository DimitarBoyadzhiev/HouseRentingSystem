using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HouseRentingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdminAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6d5800ce-d726-4fc8-83d9-d6b3ac1f591e",
                columns: new[] { "ConcurrencyStamp", "FirstName", "LastName", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f0b9c71c-c33f-42dd-98eb-6fe1ff6889a3", "Guest", "Guestov", "AQAAAAIAAYagAAAAEKWR/84j+b+uxcAB5aYdL2XuRKCOV0qRY+B8WTaHSQZ+sHv0BJGi6tgixyv/sl1x+w==", "3010669b-2f05-48c4-8013-b16d503dda65" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dea12856-c198-4129-b3f3-b893d8395082",
                columns: new[] { "ConcurrencyStamp", "FirstName", "LastName", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d2edce4d-601e-4365-b0d4-c08fd3693582", "Agent", "Agentov", "AQAAAAIAAYagAAAAEIwvWm6MZqQnxebPyRaUEyRvTiCWyf1pMZi0NetDLXjkBoRYhaOuifXFOfpSP6eelA==", "bc17144e-4f1d-4d93-ae4e-f26e0fff41c0" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "8a81e910-59a3-4681-8dd6-bc06f57607ab", 0, "98807d1e-5e5b-486a-95b2-f130747116fb", "admin@mail.com", false, "Admin", "Adminov", false, null, "ADMIN@MAIL.COM", "ADMIN@MAIL.COM", "AQAAAAIAAYagAAAAEOtDsIxiyVD7r3p54xL9i6VO+QiuGrJbrBvKvWZ81cVHONzql886mLZhY+VLeLD2Ew==", null, false, "7091939a-814b-444a-afa5-62e61a81e13a", false, "admin@mail.com" });

            migrationBuilder.InsertData(
                table: "Agents",
                columns: new[] { "Id", "PhoneNumber", "UserId" },
                values: new object[] { 6, "+359888888887", "8a81e910-59a3-4681-8dd6-bc06f57607ab" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Agents",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8a81e910-59a3-4681-8dd6-bc06f57607ab");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6d5800ce-d726-4fc8-83d9-d6b3ac1f591e",
                columns: new[] { "ConcurrencyStamp", "FirstName", "LastName", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f46e09d2-3543-4830-ba64-9e23d2d03e1b", "", "", "AQAAAAIAAYagAAAAEPbtF5cuWCskmbrTtehpnSVzWQ3WYacpnjGdpcP/Jkcpnk7E21Qu+I9jG0tVNu7R+A==", "fce4b80b-ff80-488f-8553-c7b6048f8dae" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dea12856-c198-4129-b3f3-b893d8395082",
                columns: new[] { "ConcurrencyStamp", "FirstName", "LastName", "PasswordHash", "SecurityStamp" },
                values: new object[] { "066f423a-8240-48b5-a27c-16998ad3cab4", "", "", "AQAAAAIAAYagAAAAEKcGIeG931tZ0RRnSktqFrXrWzZKciqRLLS18J23fgMmP/jDqXgQHy4DBbCqoMG06A==", "5200fa29-a8bd-43ba-aa80-8fb9e2344d5c" });
        }
    }
}
