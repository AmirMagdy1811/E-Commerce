using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace E_Commerce.Migrations
{
    /// <inheritdoc />
    public partial class SeedIdentityTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "01a039df-896d-7138-8c2d-6ffa1f33a67f", "01a039e0-0703-7fd4-b637-aba109f1f4f8", false, false, "Admin", "ADMIN" },
                    { "01a039e0-6744-7ba9-9818-85740d772d87", "01a039e0-b37a-7f26-a4b7-d05fddeb01ac", true, false, "Member", "MEMBER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "01a039bc-64d1-7d7e-9e62-a5f35699af0b", 0, "01a039c3-9f23-7516-b602-a485348a75e4", "amirmagdy11995@gmail.com", true, false, null, "AMIRMAGDY11995@GMAIL.COM", "AMIRMAGDY11995@GMAIL.COM", "AQAAAAIAAYagAAAAEJ0k6elpGAuXLR3TJ0U0m8IAQ3V2qwTnss+UeB7a4S1RnbA91KmhyYDIjESF+Ywctg==", null, false, "C9063E0052434D5491619443BB2BDC3F", false, "Admin" });

            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[,]
                {
                    { 1, "permissions", "categories:read", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 2, "permissions", "categories:add", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 3, "permissions", "categories:update", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 4, "permissions", "categories:delete", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 5, "permissions", "products:read", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 6, "permissions", "products:add", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 7, "permissions", "products:update", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 8, "permissions", "products:delete", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 9, "permissions", "orders:read", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 10, "permissions", "orders:add", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 11, "permissions", "orders:update", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 12, "permissions", "orders:delete", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 13, "permissions", "cartItems:read", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 14, "permissions", "cartItems:add", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 15, "permissions", "cartItems:update", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 16, "permissions", "cartItems:delete", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 17, "permissions", "orderItems:read", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 18, "permissions", "orderItems:add", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 19, "permissions", "orderItems:update", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 20, "permissions", "orderItems:delete", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 21, "permissions", "users:read", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 22, "permissions", "users:add", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 23, "permissions", "users:update", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 24, "permissions", "users:delete", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 25, "permissions", "roles:read", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 26, "permissions", "roles:add", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 27, "permissions", "roles:update", "01a039df-896d-7138-8c2d-6ffa1f33a67f" },
                    { 28, "permissions", "roles:delete", "01a039df-896d-7138-8c2d-6ffa1f33a67f" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "01a039df-896d-7138-8c2d-6ffa1f33a67f", "01a039bc-64d1-7d7e-9e62-a5f35699af0b" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "01a039e0-6744-7ba9-9818-85740d772d87");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01a039df-896d-7138-8c2d-6ffa1f33a67f", "01a039bc-64d1-7d7e-9e62-a5f35699af0b" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "01a039df-896d-7138-8c2d-6ffa1f33a67f");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "01a039bc-64d1-7d7e-9e62-a5f35699af0b");
        }
    }
}
