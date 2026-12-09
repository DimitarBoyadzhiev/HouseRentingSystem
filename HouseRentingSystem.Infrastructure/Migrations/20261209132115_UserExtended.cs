using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HouseRentingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UserExtended : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUsers",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUsers",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6d5800ce-d726-4fc8-83d9-d6b3ac1f591e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d8f45639-9ff7-4b97-bb05-bae6af354365", "AQAAAAIAAYagAAAAEL3cw7EifphqBZQ9ifvU8JL0b7Xc91/+H/yttW40VloqdQ5BI1ATQzY4XH6ko8HqcQ==", "9171ca1c-e026-46c6-9ff2-e0023c0aa0dc" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dea12856-c198-4129-b3f3-b893d8395082",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "84e8127f-a2d7-41fc-8623-026f3f4bc23a", "AQAAAAIAAYagAAAAEHUrnP+7Usvfsu8irhVt9llka9iuSBHuP6iwuEuz+PG2x4hnV6+W2CStpF15px5YBA==", "b3cf32c3-dc3f-49e6-bd5c-a1c7fc3b7ef7" });
        }
    }
}
