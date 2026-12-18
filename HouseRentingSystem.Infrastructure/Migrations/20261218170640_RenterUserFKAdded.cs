using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HouseRentingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenterUserFKAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Agents_UserId",
                table: "Agents");

            migrationBuilder.AlterColumn<string>(
                name: "RenterId",
                table: "Houses",
                type: "nvarchar(450)",
                nullable: true,
                comment: "Renter Identifier",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldComment: "Renter Identifier");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6d5800ce-d726-4fc8-83d9-d6b3ac1f591e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "aaf9f5d8-ddf8-4327-afa2-1dd93c996f18", "AQAAAAIAAYagAAAAELnCqDRvS849GtnlB3vNTblmBE0FIH6sF90sGaaMh5J63Vtch3SkVUf0FPL57Rr9vQ==", "079f7fa2-9c37-4af1-99dc-8c2962114624" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8a81e910-59a3-4681-8dd6-bc06f57607ab",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2147d5a2-c3f7-4ea0-8709-56f440f85609", "AQAAAAIAAYagAAAAEE66AZLlwItjEyrVrc8KTZU0DzBArahHRpuYGy+jy4j2NZlaM0d8C3ropsETmLYeWQ==", "5f3836c1-7a02-4985-b3ed-f7c895fabbb5" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dea12856-c198-4129-b3f3-b893d8395082",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "16f7eb6d-9d78-4f0a-bc04-2fd2d042f39d", "AQAAAAIAAYagAAAAEIabUL/SJLNBSmG99RCOErxBdiAOeeyVmMlGQ/2h+gpBMUw8BcFizJFT3lBm76dT5Q==", "adc032f1-bf8a-4847-a50d-02ab7f7776e9" });

            migrationBuilder.CreateIndex(
                name: "IX_Houses_RenterId",
                table: "Houses",
                column: "RenterId");

            migrationBuilder.CreateIndex(
                name: "IX_Agents_UserId",
                table: "Agents",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Houses_AspNetUsers_RenterId",
                table: "Houses",
                column: "RenterId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Houses_AspNetUsers_RenterId",
                table: "Houses");

            migrationBuilder.DropIndex(
                name: "IX_Houses_RenterId",
                table: "Houses");

            migrationBuilder.DropIndex(
                name: "IX_Agents_UserId",
                table: "Agents");

            migrationBuilder.AlterColumn<string>(
                name: "RenterId",
                table: "Houses",
                type: "nvarchar(max)",
                nullable: true,
                comment: "Renter Identifier",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true,
                oldComment: "Renter Identifier");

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

            migrationBuilder.CreateIndex(
                name: "IX_Agents_UserId",
                table: "Agents",
                column: "UserId");
        }
    }
}
