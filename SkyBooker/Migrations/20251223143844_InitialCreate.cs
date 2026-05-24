using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SkyBooker.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Transactions");

            migrationBuilder.CreateTable(
                name: "Airlines",
                columns: table => new
                {
                    AirlineId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AirlineName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AirlineCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstablishedYear = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Airlines", x => x.AirlineId);
                });

            migrationBuilder.CreateTable(
                name: "Airports",
                columns: table => new
                {
                    AirportId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AirportName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AirportCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Timezone = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Airports", x => x.AirportId);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Passengers",
                columns: table => new
                {
                    PassengerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PassportNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Passengers", x => x.PassengerId);
                });

            migrationBuilder.CreateTable(
                name: "Flights",
                columns: table => new
                {
                    FlightId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FlightNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AirlineId = table.Column<int>(type: "int", nullable: false),
                    DepartureAirportId = table.Column<int>(type: "int", nullable: false),
                    ArrivalAirportId = table.Column<int>(type: "int", nullable: false),
                    DepartureTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ArrivalTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AvailableSeats = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Flights", x => x.FlightId);
                    table.ForeignKey(
                        name: "FK_Flights_Airlines_AirlineId",
                        column: x => x.AirlineId,
                        principalTable: "Airlines",
                        principalColumn: "AirlineId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Flights_Airports_ArrivalAirportId",
                        column: x => x.ArrivalAirportId,
                        principalTable: "Airports",
                        principalColumn: "AirportId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Flights_Airports_DepartureAirportId",
                        column: x => x.DepartureAirportId,
                        principalTable: "Airports",
                        principalColumn: "AirportId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                schema: "Transactions",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FlightId = table.Column<int>(type: "int", nullable: false),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NumberOfPassengers = table.Column<int>(type: "int", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BookingStatus = table.Column<int>(type: "int", nullable: false),
                    BookingReference = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.BookingId);
                    table.ForeignKey(
                        name: "FK_Bookings_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bookings_Flights_FlightId",
                        column: x => x.FlightId,
                        principalTable: "Flights",
                        principalColumn: "FlightId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FlightPassengers",
                columns: table => new
                {
                    FlightId = table.Column<int>(type: "int", nullable: false),
                    PassengerId = table.Column<int>(type: "int", nullable: false),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    SeatNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Class = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlightPassengers", x => new { x.FlightId, x.PassengerId });
                    table.ForeignKey(
                        name: "FK_FlightPassengers_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalSchema: "Transactions",
                        principalTable: "Bookings",
                        principalColumn: "BookingId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FlightPassengers_Flights_FlightId",
                        column: x => x.FlightId,
                        principalTable: "Flights",
                        principalColumn: "FlightId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FlightPassengers_Passengers_PassengerId",
                        column: x => x.PassengerId,
                        principalTable: "Passengers",
                        principalColumn: "PassengerId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Airlines",
                columns: new[] { "AirlineId", "AirlineCode", "AirlineName", "Country", "EstablishedYear", "LogoUrl", "Status" },
                values: new object[,]
                {
                    { 1, "EKK", "Emirates", "UAE", 1985, "/images/emirates. png", 0 },
                    { 2, "THY", "Turkish Airlines", "Turkey", 1933, "/images/turkish.png", 0 },
                    { 3, "QTR", "Qatar Airways", "Qatar", 1993, "/images/qatar.png", 0 },
                    { 4, "LFT", "Lufthansa", "Germany", 1953, "/images/lufthansa.png", 0 },
                    { 5, "BAW", "British Airways", "United Kingdom", 1974, "/images/british.png", 0 }
                });

            migrationBuilder.InsertData(
                table: "Airports",
                columns: new[] { "AirportId", "AirportCode", "AirportName", "City", "Country", "Timezone" },
                values: new object[,]
                {
                    { 1, "JFK", "John F. Kennedy International Airport", "New York", "USA", "EST" },
                    { 2, "DXB", "Dubai International Airport", "Dubai", "UAE", "GST" },
                    { 3, "IST", "Istanbul Airport", "Istanbul", "Turkey", "TRT" },
                    { 4, "LHR", "London Heathrow Airport", "London", "United Kingdom", "GMT" },
                    { 5, "CDG", "Charles de Gaulle Airport", "Paris", "France", "CET" },
                    { 6, "FRA", "Frankfurt Airport", "Frankfurt", "Germany", "CET" },
                    { 7, "DOH", "Hamad International Airport", "Doha", "Qatar", "AST" },
                    { 8, "LAX", "Los Angeles International Airport", "Los Angeles", "USA", "PST" },
                    { 9, "SIN", "Singapore Changi Airport", "Singapore", "Singapore", "SGT" },
                    { 10, "HND", "Tokyo Haneda Airport", "Tokyo", "Japan", "JST" }
                });

            migrationBuilder.InsertData(
                table: "Passengers",
                columns: new[] { "PassengerId", "DateOfBirth", "Email", "FirstName", "LastName", "PassportNumber", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, new DateTime(1985, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "john.smith@email.com", "John", "Smith", "P12345678", "+1234567890" },
                    { 2, new DateTime(1990, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "sarah.j@email.com", "Sarah", "Johnson", "P87654321", "+1987654321" },
                    { 3, new DateTime(1988, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmed.ali@email.com", "Ahmed", "Ali", "P55555555", "+971501234567" }
                });

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "FlightId", "AirlineId", "ArrivalAirportId", "ArrivalTime", "AvailableSeats", "BasePrice", "DepartureAirportId", "DepartureTime", "FlightNumber", "IsActive" },
                values: new object[,]
                {
                    { 1, 1, 1, new DateTime(2025, 1, 15, 14, 45, 0, 0, DateTimeKind.Unspecified), 250, 850.00m, 2, new DateTime(2025, 1, 15, 8, 30, 0, 0, DateTimeKind.Unspecified), "EK201", true },
                    { 2, 1, 2, new DateTime(2025, 1, 17, 18, 30, 0, 0, DateTimeKind.Unspecified), 280, 920.00m, 1, new DateTime(2025, 1, 16, 22, 15, 0, 0, DateTimeKind.Unspecified), "EK202", true },
                    { 3, 2, 4, new DateTime(2025, 1, 18, 12, 30, 0, 0, DateTimeKind.Unspecified), 180, 320.00m, 3, new DateTime(2025, 1, 18, 10, 0, 0, 0, DateTimeKind.Unspecified), "TK123", true },
                    { 4, 2, 3, new DateTime(2025, 1, 19, 19, 15, 0, 0, DateTimeKind.Unspecified), 190, 340.00m, 4, new DateTime(2025, 1, 19, 14, 45, 0, 0, DateTimeKind.Unspecified), "TK124", true },
                    { 5, 3, 4, new DateTime(2025, 1, 20, 7, 45, 0, 0, DateTimeKind.Unspecified), 220, 680.00m, 7, new DateTime(2025, 1, 20, 2, 30, 0, 0, DateTimeKind.Unspecified), "QR450", true },
                    { 6, 3, 7, new DateTime(2025, 1, 21, 17, 30, 0, 0, DateTimeKind.Unspecified), 230, 710.00m, 4, new DateTime(2025, 1, 21, 9, 0, 0, 0, DateTimeKind.Unspecified), "QR451", true },
                    { 7, 4, 1, new DateTime(2025, 1, 22, 14, 30, 0, 0, DateTimeKind.Unspecified), 200, 780.00m, 6, new DateTime(2025, 1, 22, 11, 15, 0, 0, DateTimeKind.Unspecified), "LH456", true },
                    { 8, 4, 6, new DateTime(2025, 1, 24, 6, 45, 0, 0, DateTimeKind.Unspecified), 210, 800.00m, 1, new DateTime(2025, 1, 23, 16, 0, 0, 0, DateTimeKind.Unspecified), "LH457", true },
                    { 9, 5, 8, new DateTime(2025, 1, 24, 15, 15, 0, 0, DateTimeKind.Unspecified), 240, 950.00m, 4, new DateTime(2025, 1, 24, 12, 0, 0, 0, DateTimeKind.Unspecified), "BA789", true },
                    { 10, 5, 4, new DateTime(2025, 1, 26, 12, 45, 0, 0, DateTimeKind.Unspecified), 260, 980.00m, 8, new DateTime(2025, 1, 25, 18, 30, 0, 0, DateTimeKind.Unspecified), "BA790", true },
                    { 11, 1, 9, new DateTime(2025, 1, 26, 11, 30, 0, 0, DateTimeKind.Unspecified), 300, 1150.00m, 2, new DateTime(2025, 1, 26, 3, 0, 0, 0, DateTimeKind.Unspecified), "EK567", true },
                    { 12, 2, 5, new DateTime(2025, 1, 27, 10, 15, 0, 0, DateTimeKind.Unspecified), 170, 290.00m, 3, new DateTime(2025, 1, 27, 7, 45, 0, 0, DateTimeKind.Unspecified), "TK890", true },
                    { 13, 3, 10, new DateTime(2025, 1, 28, 16, 45, 0, 0, DateTimeKind.Unspecified), 270, 1320.00m, 7, new DateTime(2025, 1, 28, 1, 15, 0, 0, DateTimeKind.Unspecified), "QR234", true },
                    { 14, 4, 9, new DateTime(2025, 1, 30, 7, 0, 0, 0, DateTimeKind.Unspecified), 290, 1250.00m, 6, new DateTime(2025, 1, 29, 13, 30, 0, 0, DateTimeKind.Unspecified), "LH678", true },
                    { 15, 5, 2, new DateTime(2025, 1, 31, 7, 30, 0, 0, DateTimeKind.Unspecified), 230, 870.00m, 4, new DateTime(2025, 1, 30, 21, 0, 0, 0, DateTimeKind.Unspecified), "BA345", true },
                    { 16, 1, 4, new DateTime(2025, 2, 1, 8, 45, 0, 0, DateTimeKind.Unspecified), 245, 690.00m, 2, new DateTime(2025, 2, 1, 4, 15, 0, 0, DateTimeKind.Unspecified), "EK999", true },
                    { 17, 2, 1, new DateTime(2025, 2, 2, 19, 0, 0, 0, DateTimeKind.Unspecified), 195, 820.00m, 3, new DateTime(2025, 2, 2, 15, 30, 0, 0, DateTimeKind.Unspecified), "TK555", true },
                    { 18, 3, 5, new DateTime(2025, 2, 4, 5, 15, 0, 0, DateTimeKind.Unspecified), 215, 620.00m, 7, new DateTime(2025, 2, 3, 23, 45, 0, 0, DateTimeKind.Unspecified), "QR777", true },
                    { 19, 4, 8, new DateTime(2025, 2, 4, 13, 45, 0, 0, DateTimeKind.Unspecified), 265, 1050.00m, 6, new DateTime(2025, 2, 4, 10, 30, 0, 0, DateTimeKind.Unspecified), "LH111", true },
                    { 20, 5, 10, new DateTime(2025, 2, 6, 14, 30, 0, 0, DateTimeKind.Unspecified), 285, 1480.00m, 4, new DateTime(2025, 2, 5, 19, 0, 0, 0, DateTimeKind.Unspecified), "BA222", true }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_FlightId",
                schema: "Transactions",
                table: "Bookings",
                column: "FlightId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserId",
                schema: "Transactions",
                table: "Bookings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FlightPassengers_BookingId",
                table: "FlightPassengers",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_FlightPassengers_PassengerId",
                table: "FlightPassengers",
                column: "PassengerId");

            migrationBuilder.CreateIndex(
                name: "IX_Flights_AirlineId",
                table: "Flights",
                column: "AirlineId");

            migrationBuilder.CreateIndex(
                name: "IX_Flights_ArrivalAirportId",
                table: "Flights",
                column: "ArrivalAirportId");

            migrationBuilder.CreateIndex(
                name: "IX_Flights_DepartureAirportId",
                table: "Flights",
                column: "DepartureAirportId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "FlightPassengers");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Bookings",
                schema: "Transactions");

            migrationBuilder.DropTable(
                name: "Passengers");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Flights");

            migrationBuilder.DropTable(
                name: "Airlines");

            migrationBuilder.DropTable(
                name: "Airports");
        }
    }
}
