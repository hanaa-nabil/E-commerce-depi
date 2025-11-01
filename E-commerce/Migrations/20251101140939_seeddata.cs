using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace E_commerce.Migrations
{
    /// <inheritdoc />
    public partial class seeddata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", "3ed40522-5648-4935-8e43-94282178e56d", "Admin", "ADMIN" },
                    { "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", "8276d644-46d8-4ea1-86af-f5ecaefde5e2", "Customer", "CUSTOMER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Age", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Role", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "admin-user-id-1234567890", 0, 30, "8d5705b7-1f8a-444a-b86c-2603109dee98", new DateTime(2025, 11, 1, 14, 9, 37, 679, DateTimeKind.Utc).AddTicks(7709), "admin@ecommerce.com", true, false, null, "ADMIN@ECOMMERCE.COM", "ADMIN@ECOMMERCE.COM", "AQAAAAIAAYagAAAAEF9O7Q0JR9qUujbyy4+HY23JdKWmFU+uo8EzhiUpeuE9Z657kz2dPPsSai8CVcq0OQ==", null, false, "Admin", "7db112f2-62c0-4eae-9ee1-452b87169f7c", false, "admin@ecommerce.com" },
                    { "customer1-id-1234567890", 0, 28, "63becef8-34e4-48cb-a2d6-86af8f311ee8", new DateTime(2025, 11, 1, 14, 9, 37, 810, DateTimeKind.Utc).AddTicks(6731), "john.doe@email.com", true, false, null, "JOHN.DOE@EMAIL.COM", "JOHN.DOE@EMAIL.COM", "AQAAAAIAAYagAAAAEM7iOwSt4sKwc+ykNVWqV7Ou7e0+EkuGbg2FzO2zHFHECxHPV/hbwuFWIq3PP3K8Vw==", null, false, "Customer", "8c582988-2588-487c-b5f6-d4548cbc898e", false, "john.doe@email.com" },
                    { "customer2-id-1234567890", 0, 25, "623589c0-5276-4b05-811e-f83a425ad54b", new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(2451), "jane.smith@email.com", true, false, null, "JANE.SMITH@EMAIL.COM", "JANE.SMITH@EMAIL.COM", "AQAAAAIAAYagAAAAEJuI8eMGnyvjw0ukl6AbAbnGTd8/pi4cP3sWEGQQarNsKvdRODsfbL/y31XPX1imLQ==", null, false, "Customer", "436dea56-1eb9-4c93-b52c-d273b629ee2a", false, "jane.smith@email.com" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Description", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(3796), "Electronic devices and accessories", "Electronics" },
                    { 2, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(3801), "Men's and Women's fashion", "Clothing" },
                    { 3, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(3804), "Books and reading materials", "Books" },
                    { 4, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(3808), "Home appliances and kitchen items", "Home & Kitchen" },
                    { 5, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(3811), "Sports equipment and accessories", "Sports" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", "admin-user-id-1234567890" },
                    { "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", "customer1-id-1234567890" },
                    { "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", "customer2-id-1234567890" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "ImageUrl", "Name", "Price", "Quantity", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(4020), "Latest flagship smartphone with advanced features", "/images/products/smartphone.jpg", "Smartphone X Pro", 999.99m, 50, null },
                    { 2, 1, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(4027), "Premium noise-canceling wireless headphones", "/images/products/headphones.jpg", "Wireless Headphones", 249.99m, 100, null },
                    { 3, 1, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(4034), "High-performance laptop for professionals", "/images/products/laptop.jpg", "Laptop Pro 15", 1599.99m, 30, null },
                    { 4, 2, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(4038), "Comfortable cotton casual shirt", "/images/products/shirt.jpg", "Men's Casual Shirt", 39.99m, 200, null },
                    { 5, 2, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(4045), "Elegant summer dress in various colors", "/images/products/dress.jpg", "Women's Summer Dress", 59.99m, 150, null },
                    { 6, 2, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(4051), "Classic fit denim jeans", "/images/products/jeans.jpg", "Denim Jeans", 49.99m, 180, null },
                    { 7, 3, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(4057), "Comprehensive guide to programming", "/images/products/book-programming.jpg", "Programming Fundamentals", 29.99m, 75, null },
                    { 8, 3, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(4061), "Bestselling mystery novels bundle", "/images/products/book-mystery.jpg", "Mystery Novel Collection", 24.99m, 120, null },
                    { 9, 4, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(4074), "Programmable coffee maker with timer", "/images/products/coffee-maker.jpg", "Coffee Maker Deluxe", 79.99m, 60, null },
                    { 10, 4, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(4086), "10-piece non-stick cookware set", "/images/products/cookware.jpg", "Non-Stick Cookware Set", 149.99m, 45, null },
                    { 11, 5, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(4093), "Extra thick yoga mat with carrying strap", "/images/products/yoga-mat.jpg", "Yoga Mat Premium", 34.99m, 90, null },
                    { 12, 5, new DateTime(2025, 11, 1, 14, 9, 37, 940, DateTimeKind.Utc).AddTicks(4098), "Lightweight running shoes with cushioning", "/images/products/running-shoes.jpg", "Running Shoes", 89.99m, 110, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", "admin-user-id-1234567890" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", "customer1-id-1234567890" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", "customer2-id-1234567890" });

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin-user-id-1234567890");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "customer1-id-1234567890");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "customer2-id-1234567890");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
