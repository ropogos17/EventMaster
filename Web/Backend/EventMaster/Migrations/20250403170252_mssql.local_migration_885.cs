using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EventMaster.Migrations
{
    /// <inheritdoc />
    public partial class mssqllocal_migration_885 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                name: "EventStates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventStates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EventTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Translations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Hu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    En = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    De = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    It = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cz = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ru = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Jp = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Translations", x => x.Id);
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
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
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
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Salt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastPasswordChange = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: true),
                    HasAvatar = table.Column<bool>(type: "bit", nullable: false),
                    IsAuthenticated = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OrganizerId = table.Column<int>(type: "int", nullable: true),
                    TwoFAId = table.Column<int>(type: "int", nullable: false),
                    BillingId = table.Column<int>(type: "int", nullable: false),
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
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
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
                name: "Billings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Zip = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Billings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Billings_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Coupons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coupons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Coupons_AspNetUsers_ClientId",
                        column: x => x.ClientId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Organizers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organizers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Organizers_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TwoFAs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MobileApp = table.Column<bool>(type: "bit", nullable: false),
                    SmsAuth = table.Column<bool>(type: "bit", nullable: false),
                    Authenticator = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TwoFAs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TwoFAs_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserExternalLogins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoginProvider = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LinkedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserExternalLogins", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserExternalLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserExternalLogins_AspNetUsers_UserId1",
                        column: x => x.UserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserSession",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSession", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserSession_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Chats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsSupport = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    OrganizerId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Chats_AspNetUsers_ClientId",
                        column: x => x.ClientId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Chats_Organizers_OrganizerId",
                        column: x => x.OrganizerId,
                        principalTable: "Organizers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PayDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PreferredCity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PreferredCapacity = table.Column<int>(type: "int", nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    IsContractSigned = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    RequestedCancel = table.Column<bool>(type: "bit", nullable: false),
                    RequestedCancelAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OrganizerId = table.Column<int>(type: "int", nullable: true),
                    EventTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Events_AspNetUsers_ClientId",
                        column: x => x.ClientId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Events_EventTypes_EventTypeId",
                        column: x => x.EventTypeId,
                        principalTable: "EventTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Events_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Events_Organizers_OrganizerId",
                        column: x => x.OrganizerId,
                        principalTable: "Organizers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EventTypeOrganizer",
                columns: table => new
                {
                    EventTypesId = table.Column<int>(type: "int", nullable: false),
                    OrganizersId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventTypeOrganizer", x => new { x.EventTypesId, x.OrganizersId });
                    table.ForeignKey(
                        name: "FK_EventTypeOrganizer_EventTypes_EventTypesId",
                        column: x => x.EventTypesId,
                        principalTable: "EventTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventTypeOrganizer_Organizers_OrganizersId",
                        column: x => x.OrganizersId,
                        principalTable: "Organizers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MessageText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SeenAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SenderId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ChatId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_AspNetUsers_SenderId",
                        column: x => x.SenderId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Messages_Chats_ChatId",
                        column: x => x.ChatId,
                        principalTable: "Chats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Price = table.Column<int>(type: "int", nullable: true),
                    IsCoupon = table.Column<bool>(type: "bit", nullable: false),
                    IsGift = table.Column<bool>(type: "bit", nullable: false),
                    EventStateId = table.Column<int>(type: "int", nullable: true),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    EventId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventService", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventService_EventStates_EventStateId",
                        column: x => x.EventStateId,
                        principalTable: "EventStates",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EventService_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventService_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Offers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    OrganizerId = table.Column<int>(type: "int", nullable: false),
                    EventId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Offers_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Offers_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Offers_Organizers_OrganizerId",
                        column: x => x.OrganizerId,
                        principalTable: "Organizers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OrganizerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_AspNetUsers_ClientId",
                        column: x => x.ClientId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Reviews_Organizers_OrganizerId",
                        column: x => x.OrganizerId,
                        principalTable: "Organizers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "OfferEventService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Price = table.Column<int>(type: "int", nullable: false),
                    EventServiceId = table.Column<int>(type: "int", nullable: false),
                    OfferId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferEventService", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfferEventService_EventService_EventServiceId",
                        column: x => x.EventServiceId,
                        principalTable: "EventService",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OfferEventService_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "OfferGift",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferId = table.Column<int>(type: "int", nullable: false),
                    ServiceId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferGift", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfferGift_Offers_OfferId",
                        column: x => x.OfferId,
                        principalTable: "Offers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OfferGift_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "EventStates",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, 0 },
                    { 2, 1 },
                    { 3, 2 }
                });

            migrationBuilder.InsertData(
                table: "Translations",
                columns: new[] { "Id", "Cz", "De", "En", "Hu", "It", "Jp", "Key", "Ru" },
                values: new object[,]
                {
                    { 1, "Události", "Veranstaltungen", "Events", "Események", "Eventi", "イベント", "events", "События" },
                    { 2, "Čekající události", "Ausstehende Veranstaltungen", "Pending events", "Függőben lévő események", "Eventi in attesa", "保留中のイベント", "pending_events", "Ожидающие события" },
                    { 3, "Přijaté události", "Erhaltene Veranstaltungen", "Received events", "Beérkezett események", "Eventi ricevuti", "受信したイベント", "received_events", "Полученные события" },
                    { 4, "Momentálně nejsou k zobrazení žádné události!", "Derzeit keine Veranstaltungen anzuzeigen!", "No events to display currently!", "Jelenleg nincs megjeleníthető esemény!", "Nessun evento da visualizzare attualmente!", "現在表示するイベントはありません！", "no_events", "В настоящее время нет событий для отображения!" },
                    { 5, "Žádost o zrušení odeslána! Počkejte prosím na odpověď organizátora!", "Stornierungsanfrage gesendet! Bitte warten Sie auf die Antwort des Organisators!", "Cancellation request sent! Please wait for the organizer's response!", "Lemondási kérelem elküldve! Kérem várja meg a szervező válaszát!", "Richiesta di cancellazione inviata! Attendere la risposta dell'organizzatore!", "キャンセルリクエストを送信しました！主催者の返答をお待ちください！", "cancellation_sent", "Запрос на отмену отправлен! Пожалуйста, дождитесь ответа организатора!" },
                    { 6, "Žádost o zrušení úspěšně přijata!", "Stornierungsanfrage erfolgreich akzeptiert!", "Cancellation request successfully accepted!", "Lemondási kérelem sikeresen elfogadva!", "Richiesta di cancellazione accettata con successo!", "キャンセルリクエストが承認されました！", "cancellation_accepted", "Запрос на отмену успешно принят!" },
                    { 7, "Žádost o zrušení úspěšně zamítnuta", "Stornierungsanfrage erfolgreich abgelehnt", "Cancellation request successfully rejected", "Lemondási kérelem sikeresen elutasítva", "Richiesta di cancellazione respinta con successo", "キャンセルリクエストが拒否されました", "cancellation_rejected", "Запрос на отмену успешно отклонен" },
                    { 8, "Přijímáte zrušení?", "Akzeptieren Sie die Stornierung?", "Do you accept the cancellation?", "Elfogadja a lemondást?", "Accetti la cancellazione?", "キャンセルを承認しますか？", "accept_cancellation", "Вы принимаете отмену?" },
                    { 9, "Odmítnout", "Ablehnen", "Reject", "Elutasít", "Rifiuta", "拒否", "reject", "Отклонить" },
                    { 10, "Přijmout", "Akzeptieren", "Accept", "Elfogad", "Accetta", "承認", "accept", "Принять" },
                    { 11, "Typ události:", "Veranstaltungstyp:", "Event type:", "Rendezvény típusa:", "Tipo di evento:", "イベントタイプ：", "event_type_colon", "Тип события:" },
                    { 12, "Datum události:", "Veranstaltungsdatum:", "Event date:", "Esemény dátuma:", "Data dell'evento:", "イベント日：", "event_date_colon", "Дата события:" },
                    { 13, "Organizátor:", "Organisator:", "Organizer:", "Szervező:", "Organizzatore:", "主催者：", "organizer_colon", "Организатор:" },
                    { 14, "Pro zrušení události je také potřeba schválení organizátorem!", "Für die Stornierung der Veranstaltung ist auch die Genehmigung des Organisators erforderlich!", "The organizer's approval is also required to cancel the event!", "Az esemény lemondásához a szervező jóváhagyása is szükséges!", "È necessaria anche l'approvazione dell'organizzatore per cancellare l'evento!", "イベントをキャンセルするには主催者の承認も必要です！", "cancellation_approval", "Для отмены мероприятия также требуется одобрение организатора!" },
                    { 15, "Podrobnosti", "Details", "Details", "Részletek", "Dettagli", "詳細", "details", "Подробности" },
                    { 16, "Zrušení", "Stornierung", "Cancellation", "Lemondás", "Cancellazione", "キャンセル", "cancellation", "Отмена" },
                    { 17, "Hodnocení", "Bewertung", "Rating", "Értékelés", "Valutazione", "評価", "rating_evaluation", "Оценка" },
                    { 18, "Kreativní a vzrušující programy, dokonalá atmosféra, profesionální a pozorný tým. Pokud chcete nezapomenutelnou párty, vyberte si je!", "Kreative und spannende Programme, perfekte Atmosphäre, professionelles und aufmerksames Team. Wenn Sie eine unvergessliche Party wollen, wählen Sie sie!", "Creative and exciting programs, perfect atmosphere, professional and attentive team. If you want a memorable party, choose them!", "Kreatív és izgalmas programok, tökéletes hangulat, profi és figyelmes csapat. Ha emlékezetes bulit szeretnél, válaszd őket!", "Programmi creativi ed emozionanti, atmosfera perfetta, team professionale e attento. Se vuoi una festa memorabile, scegli loro!", "クリエイティブでエキサイティングなプログラム、完璧な雰囲気、プロフェッショナルで気配りのあるチーム。思い出に残るパーティーをご希望なら、彼らを選んでください！", "testimonial_1", "Креативные и увлекательные программы, идеальная атмосфера, профессиональная и внимательная команда. Если вы хотите незабываемую вечеринку, выбирайте их!" },
                    { 19, "Byl to fantastický zážitek! Tým věnoval pozornost každému detailu a zorganizoval pro nás dokonalou událost.", "Es war ein fantastisches Erlebnis! Das Team achtete auf jedes Detail und organisierte ein perfektes Event für uns.", "It was a fantastic experience! The team paid attention to every detail and organized a perfect event for us.", "Fantasztikus élmény volt! A csapat minden részletre odafigyelt és tökéletes eseményt szerveztek számunkra.", "È stata un'esperienza fantastica! Il team ha prestato attenzione ad ogni dettaglio e ha organizzato un evento perfetto per noi.", "素晴らしい経験でした！チームはあらゆる細部に気を配り、私たちのために完璧なイベントを企画してくれました。", "testimonial_2", "Это был фантастический опыт! Команда уделила внимание каждой детали и организовала для нас идеальное мероприятие." },
                    { 20, "Byl jsem velmi spokojen se službou. Profesionální tým, skvělé nápady, mohu jen doporučit všem!", "Ich war mit dem Service sehr zufrieden. Professionelles Team, tolle Ideen, ich kann es nur jedem empfehlen!", "I was very satisfied with the service. Professional team, great ideas, I can only recommend it to everyone!", "Nagyon elégedett voltam a szolgáltatással. Profi csapat, remek ötletek, csak ajánlani tudom mindenkinek!", "Sono rimasto molto soddisfatto del servizio. Team professionale, ottime idee, posso solo raccomandarlo a tutti!", "サービスに大変満足しています。プロフェッショナルなチーム、素晴らしいアイデア、皆さんにお勧めします！", "testimonial_3", "Я был очень доволен сервисом. Профессиональная команда, отличные идеи, могу только рекомендовать всем!" },
                    { 21, "Skvělá atmosféra, vynikající organizace. Děkujeme za nezapomenutelný zážitek!", "Tolle Atmosphäre, ausgezeichnete Organisation. Vielen Dank für das unvergessliche Erlebnis!", "Great atmosphere, excellent organization. Thank you for the unforgettable experience!", "Szuper hangulat, remek szervezés. Köszönjük a felejthetetlen élményt!", "Ottima atmosfera, eccellente organizzazione. Grazie per l'esperienza indimenticabile!", "素晴らしい雰囲気、優れた組織。忘れられない体験をありがとうございました！", "testimonial_4", "Отличная атмосфера, превосходная организация. Спасибо за незабываемые впечатления!" },
                    { 22, "Předčilo to všechna naše očekávání! Každý okamžik byl od začátku do konce dokonalý.", "Es hat alle unsere Erwartungen übertroffen! Jeder Moment war von Anfang bis Ende perfekt.", "It exceeded all our expectations! Every moment was perfect from beginning to end.", "Minden várakozásunkat felülmúlta! Tökéletes volt minden pillanat az elejétől a végéig.", "Ha superato tutte le nostre aspettative! Ogni momento è stato perfetto dall'inizio alla fine.", "私たちの期待をすべて上回りました！始めから終わりまで、すべての瞬間が完璧でした。", "testimonial_5", "Это превзошло все наши ожидания! Каждый момент был идеальным от начала до конца." },
                    { 23, "Všechna pole musí být vyplněna!", "Alle Felder müssen ausgefüllt werden!", "All fields must be filled out!", "Minden mező kitöltése kötelező!", "Tutti i campi devono essere compilati!", "すべてのフィールドに入力してください！", "all_fields_required", "Все поля должны быть заполнены!" },
                    { 24, "Místo s tímto názvem a adresou již existuje!", "Ein Veranstaltungsort mit diesem Namen und dieser Adresse existiert bereits!", "A venue with this name and address already exists!", "Ilyen névvel és címmel már létezik helyszín!", "Esiste già una sede con questo nome e indirizzo!", "この名前と住所の会場はすでに存在します！", "venue_exists", "Место с таким названием и адресом уже существует!" },
                    { 25, "Minimální kapacita musí být alespoň 1!", "Die Mindestkapazität muss mindestens 1 sein!", "The minimum capacity must be at least 1!", "A minimum férőhely legalább 1 kell legyen!", "La capacità minima deve essere almeno 1!", "最小収容人数は1以上である必要があります！", "min_capacity", "Минимальная вместимость должна быть не менее 1!" },
                    { 26, "Úspěšné uložení!", "Erfolgreich gespeichert!", "Successful save!", "Sikeres mentés!", "Salvataggio riuscito!", "保存に成功しました！", "save_success", "Успешное сохранение!" },
                    { 27, "Místo a čas", "Veranstaltungsort und Zeit", "Venue and time", "Helyszín és időpont", "Luogo e orario", "会場と時間", "venue_and_time", "Место и время" },
                    { 28, "Vyberte prosím místo konání!", "Bitte wählen Sie einen Veranstaltungsort!", "Please choose a venue!", "Kérem válasszon helyszínt!", "Scegli una sede!", "会場を選択してください！", "choose_venue", "Пожалуйста, выберите место проведения!" },
                    { 29, "Název nového místa...", "Name des neuen Veranstaltungsortes...", "New venue name...", "Új helyszín neve...", "Nome della nuova sede...", "新しい会場名...", "new_venue_name", "Название нового места..." },
                    { 30, "Adresa místa...", "Adresse des Veranstaltungsortes...", "Venue address...", "Helyszín címe...", "Indirizzo della sede...", "会場の住所...", "venue_address", "Адрес места проведения..." },
                    { 31, "Kapacita:", "Kapazität:", "Capacity:", "Férőhely:", "Capacità:", "収容人数：", "capacity", "Вместимость:" },
                    { 32, "Přidat", "Hinzufügen", "Add", "Hozzáadás", "Aggiungi", "追加", "add", "Добавить" },
                    { 33, "Při odhlášení došlo k chybě!", "Während des Abmeldens ist ein Fehler aufgetreten!", "An error occurred during logout!", "Hiba történt a kijelentkezés során!", "Si è verificato un errore durante il logout!", "ログアウト中にエラーが発生しました！", "logout_error", "Произошла ошибка при выходе из системы!" },
                    { 34, "Ovládací panel", "Dashboard", "Dashboard", "Kezelőfelület", "Dashboard", "ダッシュボード", "dashboard", "Панель управления" },
                    { 35, "Účet", "Konto", "Account", "Fiók", "Account", "アカウント", "account", "Аккаунт" },
                    { 36, "Chat", "Chat", "Chat", "Chat", "Chat", "チャット", "chat", "Чат" },
                    { 37, "Domů", "Startseite", "Home", "Kezdőlap", "Home", "ホーム", "home", "Главная" },
                    { 38, "O nás", "Über uns", "About us", "Rólunk", "Chi siamo", "私たちについて", "about_us", "О нас" },
                    { 39, "Organizátoři", "Organisatoren", "Organizers", "Szervezők", "Organizzatori", "主催者", "organizers", "Организаторы" },
                    { 40, "Kontakt", "Kontakt", "Contact", "Kapcsolat", "Contatti", "お問い合わせ", "contact", "Контакты" },
                    { 41, "Odhlásit se", "Abmelden", "Logout", "Kijelentkezés", "Logout", "ログアウト", "logout", "Выход" },
                    { 42, "Přihlášení", "Anmelden", "Login", "Bejelentkezés", "Accedi", "ログイン", "login", "Вход" },
                    { 43, "Registrovat", "Registrieren", "Register", "Regisztráció", "Registrati", "登録", "register", "Регистрация" },
                    { 44, "Odstranění události úspěšné!", "Veranstaltung erfolgreich gelöscht!", "Event deletion successful!", "Esemény törlése sikeres!", "Eliminazione dell'evento riuscita!", "イベントの削除に成功しました！", "event_delete_success", "Событие успешно удалено!" },
                    { 45, "Přihlaste se prosím!", "Bitte melden Sie sich an!", "Please log in!", "Kérem jelentkezzen be!", "Accedi per favore!", "ログインしてください！", "please_login", "Пожалуйста, войдите в систему!" },
                    { 46, "Při mazání došlo k chybě!", "Bei der Löschung ist ein Fehler aufgetreten!", "An error occurred during deletion!", "Hiba történt a törlés során!", "Si è verificato un errore durante l'eliminazione!", "削除中にエラーが発生しました！", "delete_error", "Произошла ошибка при удалении!" },
                    { 47, "Jste si jisti?", "Sind Sie sicher?", "Are you sure?", "Biztos benne?", "Sei sicuro?", "本当によろしいですか？", "are_you_sure", "Вы уверены?" },
                    { 48, "Tuto akci nelze vrátit!", "Diese Aktion kann nicht rückgängig gemacht werden!", "This action cannot be undone!", "A művelet nem visszavonható!", "Questa azione non può essere annullata!", "この操作は元に戻せません！", "action_irreversible", "Это действие нельзя отменить!" },
                    { 49, "Zrušit", "Abbrechen", "Cancel", "Mégsem", "Annulla", "キャンセル", "cancel", "Отмена" },
                    { 50, "Smazat", "Löschen", "Delete", "Törlés", "Elimina", "削除", "delete", "Удалить" },
                    { 51, "Zobrazit nabídky", "Angebote anzeigen", "View quotes", "Árajánlatok megtekintése", "Visualizza preventivi", "見積もりを表示", "view_quotes", "Просмотр предложений" },
                    { 52, "Preferované umístění:", "Bevorzugter Ort:", "Preferred location:", "Preferált település:", "Località preferita:", "希望する場所：", "preferred_location", "Предпочтительное местоположение:" },
                    { 53, "Zavřít", "Schließen", "Close", "Bezárás", "Chiudi", "閉じる", "close", "Закрыть" },
                    { 54, "Dárky", "Geschenke", "Gifts", "Ajándékok", "Regali", "ギフト", "gifts", "Подарки" },
                    { 55, "Služby", "Dienstleistungen", "Services", "Szolgáltatások", "Servizi", "サービス", "services", "Услуги" },
                    { 56, "Kupón", "Coupon", "coupon", "kupon", "Coupon", "クーポン", "coupon", "Купон" },
                    { 57, "Dárek", "Geschenk", "gift", "ajándék", "Regalo", "ギフト", "gift", "Подарок" },
                    { 58, "Žádné dárky k zobrazení!", "Keine Geschenke anzuzeigen!", "No gifts to display!", "Nincs megjeleníthető ajándék!", "Nessun regalo da visualizzare!", "表示するギフトはありません！", "no_gifts", "Нет подарков для отображения!" },
                    { 59, "Datum události nemůže být v minulosti!", "Das Veranstaltungsdatum darf nicht in der Vergangenheit liegen!", "The event date cannot be in the past!", "Az esemény dátuma nem lehet a múltban!", "La data dell'evento non può essere nel passato!", "イベント日は過去にすることはできません！", "past_date_error", "Дата события не может быть в прошлом!" },
                    { 60, "Úspěšné podání nabídky!", "Angebot erfolgreich abgegeben!", "Quote submission successful!", "Sikeres árajánlatleadás!", "Invio preventivo riuscito!", "見積もりの提出が成功しました！", "quote_success", "Предложение успешно отправлено!" },
                    { 61, "Došlo k jiné chybě!", "Ein anderer Fehler ist aufgetreten!", "Other error occurred!", "Egyéb hiba történt!", "Si è verificato un altro errore!", "他のエラーが発生しました！", "other_error", "Произошла другая ошибка!" },
                    { 62, "Odeslat", "Senden", "Send", "Küldés", "Invia", "送信", "send", "Отправить" },
                    { 63, "Zaplaceno", "Bezahlt", "Paid", "Fizetve", "Pagato", "支払済み", "paid", "Оплачено" },
                    { 64, "Nezaplaceno", "Nicht bezahlt", "Not paid", "Nem fizetve", "Non pagato", "未払い", "not_paid", "Не оплачено" },
                    { 65, "Vyberte kupón…", "Coupon auswählen…", "Select coupon…", "Kupon kiválasztása…", "Seleziona coupon…", "クーポンを選択…", "select_coupon", "Выберите купон…" },
                    { 66, "Nové přání…", "Neuer Wunsch…", "New wish…", "Új kívánság…", "Nuovo desiderio…", "新しい願い事…", "new_wish", "Новое пожелание…" },
                    { 67, "Nový dárek…", "Neues Geschenk…", "New gift…", "Új ajándék…", "Nuovo regalo…", "新しいギフト…", "new_gift", "Новый подарок…" },
                    { 68, "Cena…", "Preis…", "Price…", "Ár…", "Prezzo…", "価格…", "price", "Цена…" },
                    { 69, "Událost úspěšně zaplacena!", "Veranstaltung erfolgreich bezahlt!", "Event successfully paid!", "Esemény sikeresen kifizetve!", "Evento pagato con successo!", "イベントの支払いが完了しました！", "event_paid_success", "Событие успешно оплачено!" },
                    { 70, "Úspěšné odeslání faktury!", "Rechnungseinreichung erfolgreich!", "Invoice submission successful!", "Sikeres számlabeküldés!", "Invio fattura riuscito!", "請求書の提出に成功しました！", "invoice_success", "Счет успешно отправлен!" },
                    { 71, "Potvrdit platbu", "Zahlung bestätigen", "Confirm payment", "Fizetés megerősítése", "Conferma pagamento", "支払いを確認", "confirm_payment", "Подтвердить оплату" },
                    { 72, "Zobrazit fakturu", "Rechnung anzeigen", "View invoice", "Számla megtekintése", "Visualizza fattura", "請求書を表示", "view_invoice", "Просмотр счета" },
                    { 73, "Odeslat fakturu", "Rechnung einreichen", "Submit invoice", "Számla beküldése", "Invia fattura", "請求書を提出", "submit_invoice", "Отправить счет" },
                    { 74, "Fakturu nelze zobrazit bez fakturační adresy!", "Die Rechnung kann ohne Rechnungsadresse nicht angezeigt werden!", "The invoice cannot be viewed without a billing address!", "Számlázási cím nélkül nem tekinthető meg a számla!", "La fattura non può essere visualizzata senza un indirizzo di fatturazione!", "請求先住所がないと請求書を表示できません！", "billing_address_required", "Счет нельзя просмотреть без адреса для выставления счета!" },
                    { 75, "Dohodnutá cena:", "Vereinbarter Preis:", "Agreed price:", "Megbeszélt ár:", "Prezzo concordato:", "合意価格：", "agreed_price", "Согласованная цена:" },
                    { 76, "Zaplaceno:", "Bezahlt:", "Paid:", "Fizetve:", "Pagato:", "支払い額：", "paid_amount", "Оплачено:" },
                    { 77, "Popis:", "Beschreibung:", "Description:", "Leírás:", "Descrizione:", "説明：", "description", "Описание:" },
                    { 78, "Místo", "Veranstaltungsort", "Venue", "Helyszín", "Sede", "会場", "venue", "Место проведения" },
                    { 79, "Název:", "Name:", "Name:", "Név:", "Nome:", "名前：", "name_colon", "Имя:" },
                    { 80, "Adresa:", "Adresse:", "Address:", "Cím:", "Indirizzo:", "住所：", "address", "Адрес:" },
                    { 81, "Faktura", "Rechnung", "Invoice", "Számla", "Fattura", "請求書", "invoice", "Счет" },
                    { 82, "Stáhnout", "Herunterladen", "Download", "Letöltés", "Scarica", "ダウンロード", "download", "Скачать" },
                    { 83, "Další informace", "Weitere Informationen", "Other information", "Egyéb információk", "Altre informazioni", "その他の情報", "other_info", "Другая информация" },
                    { 84, "Datum objednávky:", "Bestelldatum:", "Order date:", "Megrendelés dátuma:", "Data dell'ordine:", "注文日：", "order_date", "Дата заказа:" },
                    { 85, "Datum platby:", "Zahlungsdatum:", "Payment date:", "Fizetés dátuma:", "Data di pagamento:", "支払日：", "payment_date", "Дата оплаты:" },
                    { 86, "Způsob platby:", "Zahlungsmethode:", "Payment method:", "Fizetés módja:", "Metodo di pagamento:", "支払方法：", "payment_method", "Способ оплаты:" },
                    { 87, "bankovní převod", "Überweisung", "bank transfer", "átutalás", "bonifico bancario", "銀行振込", "bank_transfer", "банковский перевод" },
                    { 88, "Úspěšná aktualizace!", "Erfolgreiche Aktualisierung!", "Successful update!", "Sikeres módosítás!", "Aggiornamento riuscito!", "更新に成功しました！", "update_success", "Успешное обновление!" },
                    { 89, "smazáno", "gelöscht", "deleted", "törölve", "eliminato", "削除済み", "status_deleted", "удалено" },
                    { 90, "probíhá", "in Bearbeitung", "in progress", "folyamatban", "in corso", "進行中", "status_in_progress", "в процессе" },
                    { 91, "zorganizováno", "organisiert", "organized", "leszervezve", "organizzato", "手配済み", "status_organized", "организовано" },
                    { 92, "Založení", "Gründung", "Foundation", "Alapítás", "Fondazione", "設立", "foundation", "Основание" },
                    { 93, "EventMaster byl vytvořen s vizí revolucionizovat organizaci událostí.", "EventMaster wurde mit der Vision gegründet, die Veranstaltungsorganisation zu revolutionieren.", "EventMaster was created with the vision to revolutionize event organization.", "Az EventMaster azzal a vízióval jött létre, hogy forradalmasítsa a rendezvényszervezést.", "EventMaster è stato creato con la visione di rivoluzionare l'organizzazione di eventi.", "EventMasterはイベント運営に革命をもたらすというビジョンで創設されました。", "foundation_text", "EventMaster был создан с видением революционизировать организацию мероприятий." },
                    { 94, "První velký klient", "Erster großer Kunde", "First major client", "Első nagy ügyfél", "Primo grande cliente", "最初の大口顧客", "first_client", "Первый крупный клиент" },
                    { 95, "Získali jsme našeho prvního významného klienta a úspěšně jsme uspořádali konferenci s více než 1000 účastníky.", "Wir haben unseren ersten bedeutenden Kunden gewonnen und erfolgreich eine Konferenz mit mehr als 1000 Teilnehmern durchgeführt.", "We acquired our first significant client and successfully conducted a conference with more than 1000 attendees.", "Megszereztük első jelentős ügyfelünket, és sikeresen lebonyolítottunk egy több mint 1000 fős konferenciát.", "Abbiamo acquisito il nostro primo cliente significativo e condotto con successo una conferenza con più di 1000 partecipanti.", "最初の重要なクライアントを獲得し、1000人以上が参加するカンファレンスを成功裏に開催しました。", "first_client_text", "Мы приобрели нашего первого значимого клиента и успешно провели конференцию с более чем 1000 участников." },
                    { 96, "Uvedení produktu", "Produkteinführung", "Product launch", "Termékbevezetés", "Lancio del prodotto", "製品発売", "product_launch", "Запуск продукта" },
                    { 97, "Spustili jsme náš vlajkový produkt, EventMaster Pro, komplexní platformu pro organizaci událostí.", "Wir haben unser Flaggschiff-Produkt EventMaster Pro eingeführt, eine umfassende Plattform für die Veranstaltungsorganisation.", "We launched our flagship product, EventMaster Pro, a comprehensive event organizing platform.", "Elindítottuk zászlóshajó termékünket, az EventMaster Pro-t, egy átfogó rendezvényszervező platformot.", "Abbiamo lanciato il nostro prodotto di punta, EventMaster Pro, una piattaforma completa per l'organizzazione di eventi.", "フラッグシップ製品のEventMaster Pro、包括的なイベント企画プラットフォームを発売しました。", "product_launch_text", "Мы запустили наш флагманский продукт, EventMaster Pro, комплексную платформу для организации мероприятий." },
                    { 98, "Mezinárodní expanze", "Internationale Expansion", "International expansion", "Nemzetközi terjeszkedés", "Espansione internazionale", "国際展開", "international_expansion", "Международное расширение" },
                    { 99, "Rozšířili jsme naše působení do 5 nových zemí v Evropě a Asii.", "Wir haben unsere Tätigkeiten auf 5 neue Länder in Europa und Asien ausgeweitet.", "We expanded our operations to 5 new countries in Europe and Asia.", "Működésünket 5 új országra bővítettük Európában és Ázsiában.", "Abbiamo espanso le nostre operazioni in 5 nuovi paesi in Europa e Asia.", "ヨーロッパとアジアの5カ国に事業を拡大しました。", "international_expansion_text", "Мы расширили нашу деятельность на 5 новых стран в Европе и Азии." },
                    { 100, "Cena za inovaci", "Innovationspreis", "Innovation award", "Innovációs díj", "Premio per l'innovazione", "イノベーション賞", "innovation_award", "Награда за инновации" },
                    { 101, "Získali jsme ocenění za inovace v oboru za náš systém doporučování událostí podporovaný umělou inteligencí.", "Wir haben den Brancheninnovationspreis für unser KI-gestütztes Veranstaltungsempfehlungssystem gewonnen.", "We won the industry innovation award for our artificial intelligence-supported event recommendation system.", "Elnyertük az iparági innovációs díjat mesterséges intelligenciával támogatott rendezvényajánló rendszerünkért.", "Abbiamo vinto il premio per l'innovazione del settore per il nostro sistema di raccomandazione eventi supportato dall'intelligenza artificiale.", "人工知能を活用したイベント推薦システムで業界イノベーション賞を受賞しました。", "innovation_award_text", "Мы получили отраслевую премию за инновации за нашу систему рекомендаций мероприятий с поддержкой искусственного интеллекта." },
                    { 102, "Vize", "Vision", "Vision", "Jövőkép", "Visione", "ビジョン", "vision", "Видение" },
                    { 103, "Pracujeme na vytvoření nejintuitivnějšího a nejefektivnějšího ekosystému pro organizaci událostí na světě.", "Wir arbeiten daran, das intuitivste und effizienteste Ökosystem für die Veranstaltungsorganisation der Welt zu schaffen.", "We are working to create the world's most intuitive and efficient event organizing ecosystem.", "Azért dolgozunk, hogy megteremtsük a világ legintuitívabb és leghatékonyabb rendezvényszervező ökoszisztémáját.", "Stiamo lavorando per creare l'ecosistema di organizzazione eventi più intuitivo ed efficiente al mondo.", "世界で最も直感的で効率的なイベント企画エコシステムの構築に取り組んでいます。", "vision_text", "Мы работаем над созданием самой интуитивно понятной и эффективной экосистемы организации мероприятий в мире." },
                    { 104, "Historie naší společnosti", "Unsere Firmengeschichte", "Our company history", "Cégünk története", "La storia della nostra azienda", "当社の歴史", "company_history", "История нашей компании" },
                    { 105, "EventMaster byl vytvořen, aby posunul organizaci událostí na novou úroveň a vytvářel nezapomenutelné zážitky. Věříme, že každá událost je výjimečná, ať už jde o firemní setkání, narozeniny nebo dokonce větší festival.", "EventMaster wurde gegründet, um die Veranstaltungsorganisation auf eine neue Ebene zu heben und unvergessliche Erlebnisse zu schaffen. Wir glauben, dass jede Veranstaltung besonders ist, sei es ein Unternehmenstreffen, ein Geburtstag oder sogar ein größeres Festival.", "EventMaster was created to take event organization to a new level and create unforgettable experiences. We believe that every event is special, whether it's a corporate meeting, a birthday, or even a larger festival.", "Az EventMaster azért jött létre, hogy a rendezvényszervezést új szintre emelje és felejthetetlen élményeket teremtsen. Hiszünk abban, hogy minden esemény különleges, legyen szó céges találkozóról, születésnapról vagy akár egy nagyobb fesztiválról.", "EventMaster è stato creato per portare l'organizzazione di eventi a un nuovo livello e creare esperienze indimenticabili. Crediamo che ogni evento sia speciale, che si tratti di un incontro aziendale, un compleanno o anche un festival più grande.", "EventMasterは、イベント運営を新たなレベルに引き上げ、忘れられない体験を創り出すために設立されました。企業会議、誕生日、あるいは大きなフェスティバルであっても、すべてのイベントは特別であると私たちは信じています。", "company_description_full", "EventMaster был создан, чтобы вывести организацию мероприятий на новый уровень и создать незабываемые впечатления. Мы верим, что каждое мероприятие особенное, будь то корпоративная встреча, день рождения или даже крупный фестиваль." },
                    { 106, "S našimi službami můžete rychle a snadno najít místa, účinkující nebo týmy pro organizaci akcí, které nejlépe vyhovují vašim potřebám.", "Mit unseren Dienstleistungen können Sie schnell und einfach Veranstaltungsorte, Künstler oder Veranstaltungsteams finden, die am besten zu Ihren Bedürfnissen passen.", "With our services, you can quickly and easily find venues, performers, or event organizing teams that best suit your needs.", "Szolgáltatásainkkal gyorsan és egyszerűen megtalálhatja az igényeihez leginkább illő helyszíneket, fellépőket vagy rendezvényszervező csapatot.", "Con i nostri servizi, puoi trovare rapidamente e facilmente luoghi, artisti o team di organizzazione eventi che meglio si adattano alle tue esigenze.", "私たちのサービスを利用すれば、あなたのニーズに最も適した会場、出演者、またはイベント企画チームを素早く簡単に見つけることができます。", "services_description", "С нашими услугами вы можете быстро и легко найти места проведения, исполнителей или команды организаторов мероприятий, которые наилучшим образом соответствуют вашим потребностям." },
                    { 107, "Posuňte pro podrobnosti", "Scrollen Sie für Details", "Scroll for details", "Görgess a részletekért", "Scorri per i dettagli", "詳細については下にスクロール", "scroll_for_details", "Прокрутите для подробностей" },
                    { 108, "Náš Příběh", "Unsere Geschichte", "Our Story", "Történetünk", "La Nostra Storia", "私たちのストーリー", "our_story", "Наша История" },
                    { 109, "Získejte přehled o tom, jak naše společnost EventMaster začínala a jak jsme se stali tak úspěšnými.", "Gewinnen Sie Einblicke darüber, wie unser Unternehmen, EventMaster, gegründet wurde und wie wir so erfolgreich wurden.", "Gain insight into how our company, EventMaster, started and how we became so successful.", "Nyerj betekintést, hogy hogyan indult cégünk, az EventMaster, és hogy lettünk ilyen sikeresek.", "Ottieni informazioni su come è iniziata la nostra azienda, EventMaster, e come siamo diventati così di successo.", "当社EventMasterがどのように始まり、どのように成功を収めたかについての洞察を得てください。", "story_insight", "Получите представление о том, как начиналась наша компания, EventMaster, и как мы стали такими успешными." },
                    { 110, "Buďte součástí naší společné cesty!", "Sei Teil unserer gemeinsamen Reise!", "Be part of our shared journey!", "Légy részese közös utazásunknak!", "Fai parte del nostro viaggio condiviso!", "私たちの共通の旅の一部になりましょう！", "join_journey", "Станьте частью нашего общего пути!" },
                    { 111, "V EventMaster se neustále vyvíjíme a posouváme hranice možného. Jsme nadšeni z budoucnosti a rádi bychom, abyste byli součástí našeho příběhu.", "Bei EventMaster entwickeln wir uns ständig weiter und überschreiten die Grenzen des Möglichen. Wir sind begeistert von der Zukunft und würden uns freuen, wenn Sie Teil unserer Geschichte werden würden.", "At EventMaster, we are constantly evolving and pushing the boundaries of what's possible. We are excited about the future and would love to have you be part of our story.", "Az EventMaster-nél folyamatosan fejlődünk és átlépjük a lehetséges határokat. Izgatottak vagyunk a jövő iránt, és örömmel látnánk, ha te is része lennél a történetünknek.", "In EventMaster, siamo in continua evoluzione e spingiamo i confini del possibile. Siamo entusiasti del futuro e saremmo felici di averti come parte della nostra storia.", "EventMasterでは、常に進化し、可能性の限界を押し広げています。私たちは未来に興奮しており、あなたが私たちのストーリーの一部になることを歓迎します。", "growth_vision", "В EventMaster мы постоянно развиваемся и раздвигаем границы возможного. Мы с нетерпением ждем будущего и будем рады, если вы станете частью нашей истории." },
                    { 112, "S touto e-mailovou adresou není registrován žádný účet!", "Mit dieser E-Mail-Adresse ist kein Konto registriert!", "No account is registered with this email address!", "Az alábbi e-mail címmel nincs fiók regisztrálva!", "Nessun account è registrato con questo indirizzo email!", "このメールアドレスで登録されているアカウントはありません！", "email_not_registered", "Нет учетной записи, зарегистрированной с этим адресом электронной почты!" },
                    { 113, "Nesprávné heslo!", "Falsches Passwort!", "Incorrect password!", "Hibás  jelszó!", "Password errata!", "パスワードが間違っています！", "wrong_password", "Неверный пароль!" },
                    { 114, "Zadejte kód!", "Bitte geben Sie den Code ein!", "Please enter the code!", "Kérem adja meg a kódot!", "Inserisci il codice!", "コードを入力してください！", "enter_code", "Пожалуйста, введите код!" },
                    { 115, "Úspěšné přihlášení!", "Erfolgreich angemeldet!", "Successful login!", "Sikeres bejelentkezés!", "Accesso riuscito!", "ログインに成功しました！", "login_success", "Успешный вход!" },
                    { 116, "Google není připojen k žádnému externímu účtu!", "Google ist mit keinem externen Konto verbunden!", "Google is not connected to any external account!", "A Google nincs összekötve egy külső fiókkal sem!", "Google non è collegato a nessun account esterno!", "Googleは外部アカウントに接続されていません！", "google_not_connected", "Google не подключен ни к одной внешней учетной записи!" },
                    { 117, "Facebook není připojen k žádnému externímu účtu!", "Facebook ist mit keinem externen Konto verbunden!", "Facebook is not connected to any external account!", "A Facebook nincs összekötve egy külső fiókkal sem!", "Facebook non è collegato a nessun account esterno!", "Facebookは外部アカウントに接続されていません！", "facebook_not_connected", "Facebook не подключен ни к одной внешней учетной записи!" },
                    { 118, "Microsoft není připojen k žádnému externímu účtu!", "Microsoft ist mit keinem externen Konto verbunden!", "Microsoft is not connected to any external account!", "A Microsoft nincs összekötve egy külső fiókkal sem!", "Microsoft non è collegato a nessun account esterno!", "Microsoftは外部アカウントに接続されていません！", "microsoft_not_connected", "Microsoft не подключен ни к одной внешней учетной записи!" },
                    { 119, "Přihlášení", "Anmelden", "Login", "Bejelentkezés", "Accedi", "ログイン", "login_title", "Вход" },
                    { 120, "E-mailová adresa", "E-Mail-Adresse", "Email address", "E-mail cím", "Indirizzo email", "メールアドレス", "email", "Адрес электронной почты" },
                    { 121, "Heslo", "Passwort", "Password", "Jelszó", "Password", "パスワード", "password", "Пароль" },
                    { 122, "Registrace", "Registrierung", "Registration", "Regisztráció", "Registrazione", "登録", "register_title", "Регистрация" },
                    { 123, "Pro přihlášení zadejte 6místný kód z aplikace autentifikátoru!", "Geben Sie zum Anmelden den 6-stelligen Code aus der Authenticator-App ein!", "To log in, enter the 6-digit code from the authenticator app!", "A bejelentkezéshez írja be a 6 számjegyű kódot az autentikátor alkalmazásból!", "Per accedere, inserisci il codice a 6 cifre dall'app di autenticazione!", "ログインするには、認証アプリから6桁のコードを入力してください！", "enter_auth_code", "Для входа введите 6-значный код из приложения аутентификатора!" },
                    { 124, "Přihlásit se", "Anmelden", "Log in", "Belépés", "Accedi", "ログイン", "login_button", "Войти" },
                    { 125, "Všechna pole jsou povinná!", "Alle Felder sind obligatorisch!", "All fields are mandatory!", "Minden mező megadása kötelező!", "Tutti i campi sono obbligatori!", "すべてのフィールドは必須です！", "all_fields_mandatory", "Все поля обязательны!" },
                    { 126, "Zadejte platnou e-mailovou adresu!", "Bitte geben Sie eine gültige E-Mail-Adresse ein!", "Please enter a valid email address!", "Kérem rendes email címet adjon meg!", "Inserisci un indirizzo email valido!", "有効なメールアドレスを入力してください！", "enter_valid_email", "Пожалуйста, введите действительный адрес электронной почты!" },
                    { 127, "Heslo musí mít délku mezi 6 a 20 znaky a obsahovat alespoň jedno malé písmeno, jedno velké písmeno, jedno číslo a jeden speciální znak.", "Das Passwort muss zwischen 6 und 20 Zeichen lang sein und mindestens einen Kleinbuchstaben, einen Großbuchstaben, eine Zahl und ein Sonderzeichen enthalten.", "The password must be between 6 and 20 characters and contain at least one lowercase letter, one uppercase letter, one number, and one special character.", "A jelszónak 6 és 20 karakter között kell lennie, és tartalmaznia kell legalább egy kisbetűt, egy nagybetűt, egy számot és egy speciális karaktert.", "La password deve essere compresa tra 6 e 20 caratteri e contenere almeno una lettera minuscola, una lettera maiuscola, un numero e un carattere speciale.", "パスワードは6〜20文字で、少なくとも1つの小文字、1つの大文字、1つの数字、1つの特殊文字を含む必要があります。", "password_requirements", "Пароль должен содержать от 6 до 20 символов и включать хотя бы одну строчную букву, одну заглавную букву, одну цифру и один специальный символ." },
                    { 128, "Dvě hesla se neshodují!", "Die beiden Passwörter stimmen nicht überein!", "The two passwords do not match!", "A két jelszó nem egyezik!", "Le due password non corrispondono!", "2つのパスワードが一致しません！", "passwords_mismatch", "Два пароля не совпадают!" },
                    { 129, "Přijměte prosím Smluvní podmínky!", "Bitte akzeptieren Sie die Allgemeinen Geschäftsbedingungen!", "Please accept the Terms and Conditions!", "Kérem fogadja el az ÁSZF-t!", "Accetta i Termini e Condizioni!", "利用規約に同意してください！", "accept_terms", "Пожалуйста, примите Условия использования!" },
                    { 130, "Úspěšné odeslání! Potvrďte svou registraci e-mailem!", "Erfolgreiche Übermittlung! Bestätigen Sie Ihre Registrierung per E-Mail!", "Successful submission! Confirm your registration via email!", "Sikeres küldés! Erősítse meg regisztrációját e-mailben!", "Invio riuscito! Conferma la tua registrazione via email!", "送信が成功しました！メールで登録を確認してください！", "registration_successfully_sent", "Успешная отправка! Подтвердите свою регистрацию по электронной почте!" },
                    { 131, "Jméno", "Name", "Name", "Név", "Nome", "名前", "name", "Имя" },
                    { 132, "Typ účtu", "Kontotyp", "Account type", "Fiók típusa", "Tipo di account", "アカウントタイプ", "account_type", "Тип учетной записи" },
                    { 133, "Heslo znovu", "Passwort wiederholen", "Password again", "Jelszó újra", "Ripeti password", "パスワード再入力", "password_again", "Пароль еще раз" },
                    { 134, "Přijímám Smluvní podmínky", "Ich akzeptiere die Allgemeinen Geschäftsbedingungen", "I accept the Terms and Conditions", "Elfogadom az ÁSZF-et", "Accetto i Termini e Condizioni", "利用規約に同意します", "accept_terms_checkbox", "Я принимаю Условия использования" },
                    { 135, "Došlo k chybě!", "Ein Fehler ist aufgetreten!", "An error occurred!", "Hiba történt!", "Si è verificato un errore!", "エラーが発生しました！", "error", "Произошла ошибка!" },
                    { 136, "Zákaznický servis", "Kundendienst", "Customer Service", "Ügyfélszolgálat", "Servizio clienti", "カスタマーサービス", "customer_service", "Служба поддержки" },
                    { 137, "Napište svou zprávu zde...", "Schreibe deine Nachricht hier...", "Write your message here...", "Ide írd üzeneted...", "Scrivi qui il tuo messaggio...", "ここにメッセージを書いてください...", "message_placeholder", "Напишите ваше сообщение здесь..." },
                    { 138, "Zatím nemáte žádné konverzace!", "Du hast noch keine Gespräche!", "You don't have any conversations yet!", "Még nincs egy beszélgetésed sem!", "Non hai ancora conversazioni!", "まだ会話がありません！", "no_conversations", "У вас еще нет разговоров!" },
                    { 139, "Zpráva úspěšně odeslána!", "Nachricht erfolgreich gesendet!", "Message sent successfully!", "Üzenet elküldése sikeres!", "Messaggio inviato con successo!", "メッセージが正常に送信されました！", "message_sent_success", "Сообщение успешно отправлено!" },
                    { 140, "Napište nám!", "Schreibe uns!", "Message us!", "Üzenj nekünk!", "Scrivici!", "メッセージを送ってください！", "message_us", "Напишите нам!" },
                    { 141, "Zpráva", "Nachricht", "Message", "Üzenet", "Messaggio", "メッセージ", "message", "Сообщение" },
                    { 142, "Zadejte telefonní číslo ve formátu +36301234567!", "Bitte geben Sie die Telefonnummer im Format +36301234567 ein!", "Please enter the phone number in +36301234567 format!", "Kérem a telefonszámot +36301234567 formátumban adja meg!", "Inserisci il numero di telefono nel formato +36301234567!", "電話番号は+36301234567の形式で入力してください！", "phone_format", "Пожалуйста, введите номер телефона в формате +36301234567!" },
                    { 143, "Minimální věk je 18 let!", "Das Mindestalter beträgt 18 Jahre!", "The minimum age is 18 years!", "A minimum életkor 18 év!", "L'età minima è di 18 anni!", "最低年齢は18歳です！", "min_age", "Минимальный возраст - 18 лет!" },
                    { 144, "Uveďte své pohlaví!", "Bitte geben Sie Ihr Geschlecht an!", "Please specify your gender!", "Kérem adja meg a nemét!", "Specifica il tuo genere!", "性別を指定してください！", "enter_gender", "Пожалуйста, укажите ваш пол!" },
                    { 145, "Uveďte alespoň 1 typ!", "Bitte geben Sie mindestens 1 Typ an!", "Please specify at least 1 type!", "Kérem legalább 1 típust adjon meg!", "Specifica almeno 1 tipo!", "少なくとも1つのタイプを指定してください！", "min_type", "Пожалуйста, укажите хотя бы 1 тип!" },
                    { 146, "Vyplňte všechna pole!", "Bitte füllen Sie alle Felder aus!", "Please fill out all fields!", "Kérem töltse ki az összes mezőt!", "Compila tutti i campi!", "すべてのフィールドに記入してください！", "fill_all_fields", "Пожалуйста, заполните все поля!" },
                    { 147, "Nová hesla se neshodují!", "Die neuen Passwörter stimmen nicht überein!", "The new passwords do not match!", "Az új jelszók nem egyeznek!", "Le nuove password non corrispondono!", "新しいパスワードが一致しません！", "new_passwords_mismatch", "Новые пароли не совпадают!" },
                    { 148, "Změna hesla úspěšná!", "Passwortänderung erfolgreich!", "Password change successful!", "Sikeres jelszóváltoztatás!", "Cambio password riuscito!", "パスワード変更に成功しました！", "password_change_success", "Пароль успешно изменен!" },
                    { 149, "Chyba při změně hesla!", "Fehler beim Ändern des Passworts!", "Error changing password!", "Hiba a jelszó megváltoztatása során!", "Errore durante il cambio della password!", "パスワード変更中にエラーが発生しました！", "password_change_error", "Ошибка при изменении пароля!" },
                    { 150, "Odstranění účtu úspěšné!", "Kontolöschung erfolgreich!", "Account deletion successful!", "Sikeres fióktörlés!", "Eliminazione account riuscita!", "アカウント削除に成功しました！", "account_delete_success", "Учетная запись успешно удалена!" },
                    { 151, "Ověřovací kód je povinný!", "Der Verifizierungscode ist erforderlich!", "The verification code is required!", "A verifikációs kód megadása kötelező!", "Il codice di verifica è obbligatorio!", "確認コードが必要です！", "verification_code_required", "Требуется код подтверждения!" },
                    { 152, "Nastavení dvoufaktorového ověření úspěšné!", "Einrichtung der Zwei-Faktor-Authentifizierung erfolgreich!", "Two-factor authentication setup successful!", "Kétfaktoros hitelesítés beállítása sikeres!", "Configurazione dell'autenticazione a due fattori riuscita!", "二要素認証の設定に成功しました！", "2fa_setup_success", "Настройка двухфакторной аутентификации успешна!" },
                    { 153, "Dvoufaktorové ověření úspěšně deaktivováno!", "Zwei-Faktor-Authentifizierung erfolgreich deaktiviert!", "Two-factor authentication successfully disabled!", "Kétfaktoros azonosítás sikeresen kikapcsolva!", "Autenticazione a due fattori disabilitata con successo!", "二要素認証が正常に無効化されました！", "2fa_disabled_success", "Двухфакторная аутентификация успешно отключена!" },
                    { 154, "Úspěšné připojení!", "Erfolgreiche Verbindung!", "Successful connection!", "Sikeres összekapcsolás!", "Connessione riuscita!", "接続に成功しました！", "connection_success", "Успешное соединение!" },
                    { 155, "Změnit heslo", "Passwort ändern", "Change password", "Jelszó megváltoztatása", "Cambia password", "パスワードを変更", "change_password", "Изменить пароль" },
                    { 156, "Staré heslo", "Altes Passwort", "Old password", "Régi jelszó", "Vecchia password", "古いパスワード", "old_password", "Старый пароль" },
                    { 157, "Nové heslo", "Neues Passwort", "New password", "Új jelszó", "Nuova password", "新しいパスワード", "new_password", "Новый пароль" },
                    { 158, "Zopakujte nové heslo", "Neues Passwort wiederholen", "Repeat new password", "Új jelszó ismétlése", "Ripeti nuova password", "新しいパスワードを再入力", "new_password_repeat", "Повторите новый пароль" },
                    { 159, "Vypnout dvoufaktorové ověřování", "Zwei-Faktor-Authentifizierung deaktivieren", "Disable two-factor authentication", "Kétlépcsős azonosítás kikapcsolása", "Disattiva l'autenticazione a due fattori", "二要素認証を無効にする", "disable_2fa", "Отключить двухфакторную аутентификацию" },
                    { 160, "Zapnout dvoufaktorové ověřování", "Zwei-Faktor-Authentifizierung aktivieren", "Enable two-factor authentication", "Kétlépcsős azonosítás bekapcsolása", "Attiva l'autenticazione a due fattori", "二要素認証を有効にする", "enable_2fa", "Включить двухфакторную аутентификацию" },
                    { 161, "Naskenujte QR kód pomocí aplikace pro ověřování nebo zadejte níže uvedený textový kód pro začátek. Po dokončení stiskněte tlačítko další!", "Scannen Sie den QR-Code mit der Authenticator-App oder geben Sie den untenstehenden Textcode ein, um zu beginnen. Wenn Sie fertig sind, drücken Sie die Weiter-Taste!", "Scan the QR code with the authenticator app, or enter the text code below to get started. When you're done, press the next button!", "Az autentikátor alkalmazással szkennelje be a QR kódot, vagy írja be az alábbi szöveges kódot a kezdéshez. Amennyiben végzett, nyomjon a tovább gombra!", "Scansiona il codice QR con l'app di autenticazione o inserisci il codice di testo qui sotto per iniziare. Quando hai finito, premi il pulsante avanti!", "認証アプリでQRコードをスキャンするか、下記のテキストコードを入力して開始してください。完了したら、次へボタンを押してください！", "2fa_setup_instruction", "Отсканируйте QR-код с помощью приложения аутентификатора или введите текстовый код ниже, чтобы начать. Когда закончите, нажмите кнопку далее!" },
                    { 162, "Další", "Weiter", "Next", "Tovább", "Avanti", "次へ", "next", "Далее" },
                    { 163, "Nyní zadejte 6místný kód zobrazený aplikací.", "Geben Sie nun den von der Anwendung angezeigten 6-stelligen Code ein.", "Now enter the 6-digit code displayed by the application.", "Most írja be az applikáció által kijelzett 6 számjegyű kódot.", "Ora inserisci il codice a 6 cifre visualizzato dall'applicazione.", "次にアプリに表示される6桁のコードを入力してください。", "enter_app_code", "Теперь введите 6-значный код, отображаемый приложением." },
                    { 164, "Dokončit", "Abschließen", "Finalize", "Véglegesítés", "Finalizza", "確定", "finalize", "Завершить" },
                    { 165, "Zadejte své heslo pro vypnutí dvoufaktorového ověřování!", "Geben Sie Ihr Passwort ein, um die Zwei-Faktor-Authentifizierung zu deaktivieren!", "Enter your password to disable two-factor authentication!", "A kétfaktoros azonosítás kikapcsolásához adja meg jelszavát!", "Inserisci la tua password per disabilitare l'autenticazione a due fattori!", "二要素認証を無効にするにはパスワードを入力してください！", "2fa_disable_password", "Введите свой пароль, чтобы отключить двухфакторную аутентификацию!" },
                    { 166, "Potvrdit", "Bestätigen", "Confirm", "Megerősítés", "Conferma", "確認", "confirm", "Подтвердить" },
                    { 167, "Zdravím,", "Hallo,", "Hi,", "Üdv,", "Ciao,", "こんにちは、", "greeting", "Привет," },
                    { 168, "Zákazník", "Kunde", "Customer", "Ügyfél", "Cliente", "顧客", "customer", "Клиент" },
                    { 169, "Organizátor", "Organisator", "Organizer", "Szervező", "Organizzatore", "主催者", "organizer", "Организатор" },
                    { 170, "Změnit profilový obrázek", "Profilbild ändern", "Change profile picture", "Profilkép módosítása", "Cambia immagine del profilo", "プロフィール写真を変更", "change_profile_picture", "Изменить фото профиля" },
                    { 171, "Telefonní číslo", "Telefonnummer", "Phone number", "Telefonszám", "Numero di telefono", "電話番号", "phone", "Номер телефона" },
                    { 172, "Datum narození", "Geburtsdatum", "Birth date", "Születési dátum", "Data di nascita", "生年月日", "birth_date", "Дата рождения" },
                    { 173, "Pohlaví", "Geschlecht", "Gender", "Nem", "Genere", "性別", "gender", "Пол" },
                    { 174, "Muž", "Männlich", "Male", "Férfi", "Maschio", "男性", "male", "Мужской" },
                    { 175, "Žena", "Weiblich", "Female", "Nő", "Femmina", "女性", "female", "Женский" },
                    { 176, "Popis...", "Beschreibung...", "Description...", "Leírás...", "Descrizione...", "説明...", "description_placeholder", "Описание..." },
                    { 177, "Sídlo", "Hauptsitz", "Headquarters", "Székhely", "Sede centrale", "本社", "headquarters", "Штаб-квартира" },
                    { 178, "Typy událostí", "Veranstaltungstypen", "Event types", "Rendezvény típusok", "Tipi di evento", "イベントタイプ", "event_types", "Типы мероприятий" },
                    { 179, "Vyberte prosím...", "Bitte wählen...", "Please select...", "Kérem válasszon...", "Seleziona...", "選択してください...", "please_select", "Пожалуйста, выберите..." },
                    { 180, "Zadejte typ události...", "Bitte geben Sie einen Veranstaltungstyp ein...", "Please enter an event type...", "Kérem írjon be egy rendezvénytípust...", "Inserisci un tipo di evento...", "イベントタイプを入力してください...", "enter_event_type", "Пожалуйста, введите тип мероприятия..." },
                    { 181, "Typ události musí mít alespoň 3 znaky!", "Der Veranstaltungstyp muss mindestens 3 Zeichen lang sein!", "The event type must be at least 3 characters!", "A rendezvény típusa legalább 3 karakternek kell lennie!", "Il tipo di evento deve contenere almeno 3 caratteri!", "イベントタイプは3文字以上である必要があります！", "event_type_min_length", "Тип мероприятия должен содержать не менее 3 символов!" },
                    { 182, "Typ události nemůže obsahovat pouze čísla!", "Der Veranstaltungstyp darf nicht nur Zahlen enthalten!", "The event type cannot contain only numbers!", "A rendezvény típusa nem tartalmazhat csak számokat!", "Il tipo di evento non può contenere solo numeri!", "イベントタイプは数字のみであってはいけません！", "event_type_not_numbers", "Тип мероприятия не может содержать только цифры!" },
                    { 183, "Aktualizovat", "Aktualisieren", "Update", "Frissítés", "Aggiorna", "更新", "update", "Обновить" },
                    { 184, "Zabezpečení", "Sicherheit", "Security", "Biztonság", "Sicurezza", "セキュリティ", "security", "Безопасность" },
                    { 185, "Poslední aktualizace:", "Letzte Aktualisierung:", "Last update:", "Utolsó változtatás:", "Ultimo aggiornamento:", "最終更新：", "last_update", "Последнее обновление:" },
                    { 186, "Opravdu chcete smazat svůj účet?", "Möchten Sie Ihr Konto wirklich löschen?", "Do you really want to delete your account?", "Tényleg törli fiókját?", "Vuoi davvero eliminare il tuo account?", "本当にアカウントを削除しますか？", "delete_account_confirm", "Вы действительно хотите удалить свою учетную запись?" },
                    { 187, "Smazat účet", "Konto löschen", "Delete account", "Fiók törlése", "Elimina account", "アカウントを削除", "delete_account", "Удалить учетную запись" },
                    { 188, "Nevratné!", "Nicht rückgängig zu machen!", "Irreversible!", "Nem visszavonható!", "Irreversibile!", "元に戻せません！", "irreversible", "Необратимо!" },
                    { 189, "Připojení externího účtu", "Verbindung mit externem Konto", "External account connection", "Külső fiókhoz hozzárendelés", "Connessione account esterno", "外部アカウント接続", "external_accounts", "Подключение внешней учетной записи" },
                    { 190, "Účet Google", "Google-Konto", "Google account", "Google fiók", "Account Google", "Googleアカウント", "google_account", "Аккаунт Google" },
                    { 191, "Přidat Google", "Google hinzufügen", "Add Google", "Google hozzáadása", "Aggiungi Google", "Googleを追加", "add_google", "Добавить Google" },
                    { 192, "Odebrat Google", "Google entfernen", "Remove Google", "Google eltávolítása", "Rimuovi Google", "Googleを削除", "remove_google", "Удалить Google" },
                    { 193, "Účet Facebook", "Facebook-Konto", "Facebook account", "Facebook fiók", "Account Facebook", "Facebookアカウント", "facebook_account", "Аккаунт Facebook" },
                    { 194, "Přidat Facebook", "Facebook hinzufügen", "Add Facebook", "Facebook hozzáadása", "Aggiungi Facebook", "Facebookを追加", "add_facebook", "Добавить Facebook" },
                    { 195, "Odebrat Facebook", "Facebook entfernen", "Remove Facebook", "Facebook eltávolítása", "Rimuovi Facebook", "Facebookを削除", "remove_facebook", "Удалить Facebook" },
                    { 196, "Účet Microsoft", "Microsoft-Konto", "Microsoft account", "Microsoft fiók", "Account Microsoft", "Microsoftアカウント", "microsoft_account", "Аккаунт Microsoft" },
                    { 197, "Přidat Microsoft", "Microsoft hinzufügen", "Add Microsoft", "Microsoft hozzáadása", "Aggiungi Microsoft", "Microsoftを追加", "add_microsoft", "Добавить Microsoft" },
                    { 198, "Odebrat Microsoft", "Microsoft entfernen", "Remove Microsoft", "Microsoft eltávolítása", "Rimuovi Microsoft", "Microsoftを削除", "remove_microsoft", "Удалить Microsoft" },
                    { 199, "Fakturační adresa", "Rechnungsadresse", "Billing address", "Számlázási cím", "Indirizzo di fatturazione", "請求先住所", "billing_address", "Платежный адрес" },
                    { 200, "Celé jméno", "Vollständiger Name", "Full name", "Teljes név", "Nome completo", "氏名", "full_name", "Полное имя" },
                    { 201, "Země", "Land", "Country", "Ország", "Paese", "国", "country", "Страна" },
                    { 202, "Maďarsko", "Ungarn", "Hungary", "Magyarország", "Ungheria", "ハンガリー", "hungary", "Венгрия" },
                    { 203, "Německo", "Deutschland", "Germany", "Németország", "Germania", "ドイツ", "germany", "Германия" },
                    { 204, "PSČ", "Postleitzahl", "ZIP code", "Irányítószám", "Codice postale", "郵便番号", "zip", "Почтовый индекс" },
                    { 205, "Město", "Stadt", "City", "Település", "Città", "市区町村", "city", "Город" },
                    { 206, "Ulice, číslo domu", "Straße, Hausnummer", "Street, house number", "Utca, házszám", "Via, numero civico", "番地", "street_number", "Улица, номер дома" },
                    { 207, "Slevy", "Rabatte", "Discounts", "Kedvezmények", "Sconti", "割引", "discounts", "Скидки" },
                    { 208, "Zatím nemáte žádné slevy!", "Du hast noch keine Rabatte!", "You don't have any discounts yet!", "Jelenleg még nincs kedvezményed!", "Non hai ancora sconti!", "まだ割引はありません！", "no_discounts", "У вас еще нет скидок!" },
                    { 209, "Další informace", "Weitere Informationen", "Other information", "Egyéb információk", "Altre informazioni", "その他の情報", "other_info_section", "Другая информация" },
                    { 210, "Registrován:", "Registriert:", "Registered:", "Regisztrált:", "Registrato:", "登録日：", "registered_since", "Зарегистрирован:" },
                    { 211, "Celkové výdaje:", "Gesamtausgaben:", "Total spending:", "Összes költés:", "Spesa totale:", "総支出：", "total_spending", "Общие расходы:" },
                    { 212, "Celkové události:", "Gesamtereignisse:", "Total events:", "Összes rendezvény:", "Eventi totali:", "総イベント数：", "total_events", "Всего мероприятий:" },
                    { 213, "počet", "Anzahl", "count", "db", "conteggio", "数", "count", "количество" },
                    { 214, "Organizované události:", "Organisierte Veranstaltungen:", "Organized events:", "Szervezett rendezvények:", "Eventi organizzati:", "企画したイベント：", "organized_events", "Организованные мероприятия:" },
                    { 215, "Počet hodnocení:", "Anzahl der Bewertungen:", "Number of ratings:", "Értékelések száma:", "Numero di valutazioni:", "評価数：", "number_of_ratings", "Количество оценок:" },
                    { 216, "Počet vyměněných zpráv:", "Anzahl der ausgetauschten Nachrichten:", "Number of exchanged messages:", "Váltott üzenetek száma:", "Numero di messaggi scambiati:", "交換したメッセージ数：", "message_count", "Количество обмененных сообщений:" },
                    { 217, "Nejoblíbenější služba:", "Beliebtester Service:", "Most popular service:", "Legkedveltebb szolgáltatás:", "Servizio più popolare:", "最も人気のあるサービス：", "favorite_service", "Самая популярная услуга:" },
                    { 218, "Nejpopulárnější služba:", "Beliebtester Service:", "Most popular service:", "Legnépszerűbb szolgáltatás:", "Servizio più popolare:", "最も人気のあるサービス：", "most_popular_service", "Самая популярная услуга:" },
                    { 219, "Nejdražší událost:", "Teuerste Veranstaltung:", "Most expensive event:", "Legdrágább rendezvény:", "Evento più costoso:", "最も高価なイベント：", "most_expensive_event", "Самое дорогое мероприятие:" },
                    { 220, "Svatba", "Hochzeit", "Wedding", "Esküvő", "Matrimonio", "結婚式", "wedding", "Свадьба" },
                    { 221, "Svatba je slavnostní událost, při které se dva lidé, kteří se milují, oficiálně spojí na celý život...", "Eine Hochzeit ist ein festliches Ereignis, bei dem zwei Menschen, die sich lieben, offiziell fürs Leben verbunden werden...", "A wedding is a celebratory event where two people who are in love officially unite for life...", "Az esküvő egy olyan ünnepi esemény, amelyet két ember, akik szerelmesek egymásba, hivatalosan is összekötnek életre...", "Un matrimonio è un evento celebrativo in cui due persone innamorate si uniscono ufficialmente per la vita...", "結婚式は、お互いに愛し合う二人が人生を共にすることを公式に結び付ける祝賀行事です...", "wedding_description", "Свадьба - это праздничное событие, на котором два человека, влюбленные друг в друга, официально объединяются на всю жизнь..." },
                    { 222, "Dort", "Torte", "Cake", "Torta", "Torta", "ケーキ", "cake", "Торт" },
                    { 223, "Večeře", "Abendessen", "Dinner", "Vacsora", "Cena", "ディナー", "dinner", "Ужин" },
                    { 224, "Dekorace", "Dekoration", "Decoration", "Dekoráció", "Decorazione", "装飾", "decoration", "Украшение" },
                    { 225, "Fotograf a kameraman", "Fotograf und Videograf", "Photographer and videographer", "Fotós és videós", "Fotografo e videografo", "写真家とビデオグラファー", "photo_video", "Фотограф и видеооператор" },
                    { 226, "DJ", "DJ", "DJ", "Zenepult", "DJ", "DJ", "dj", "Диджей" },
                    { 227, "Ceremoniář", "Zeremonienmeister", "Master of ceremonies", "Vőfély", "Maestro di cerimonie", "司会者", "master_of_ceremonies", "Церемониймейстер" },
                    { 228, "Konference", "Konferenz", "Conference", "Konferencia", "Conferenza", "会議", "conference", "Конференция" },
                    { 229, "Konference je událost, kde se profesionálové, výzkumníci, podnikatelé nebo zájemci scházejí, aby...", "Eine Konferenz ist eine Veranstaltung, bei der Fachleute, Forscher, Geschäftsleute oder Interessierte zusammenkommen, um...", "A conference is an event where professionals, researchers, businesspeople, or interested parties gather to...", "A konferencia egy olyan rendezvény, amelyen szakemberek, kutatók, üzletemberek vagy érdeklődők gyűlnek össze, hogy...", "Una conferenza è un evento in cui professionisti, ricercatori, uomini d'affari o parti interessate si riuniscono per...", "会議は、専門家、研究者、ビジネスマン、または関心のある人々が集まるイベントで...", "conference_description", "Конференция - это мероприятие, на котором специалисты, исследователи, бизнесмены или заинтересованные стороны собираются, чтобы..." },
                    { 230, "Bezpečnostní služba", "Sicherheitsdienst", "Security service", "Biztonsági szolgálat", "Servizio di sicurezza", "警備サービス", "security_service", "Служба безопасности" },
                    { 231, "Přestávka na kávu a Catering", "Kaffeepause und Catering", "Coffee break and Catering", "Kávészünet és Catering", "Pausa caffè e Catering", "コーヒーブレイクとケータリング", "coffee_break", "Кофе-брейк и кейтеринг" },
                    { 232, "Živé vysílání", "Live-Streaming", "Live streaming", "Online közvetítés", "Streaming dal vivo", "ライブ配信", "live_streaming", "Прямая трансляция" },
                    { 233, "Komunitní programy", "Gemeinschaftsprogramme", "Community programs", "Közösségi programok", "Programmi comunitari", "コミュニティプログラム", "community_programs", "Общественные программы" },
                    { 234, "Rozlučka se svobodou", "Junggesellen-/Junggesellinnenabschied", "Bachelor/bachelorette party", "Legény/leánybúcsú", "Addio al celibato/nubilato", "独身最後のパーティー", "bachelor_party", "Мальчишник/девичник" },
                    { 235, "Rozlučky se svobodou jsou události pořádané před svatbou, kde budoucí manželka a manžel slaví se svými přáteli a rodinou...", "Junggesellen- und Junggesellinnenabschiede sind Veranstaltungen, die vor der Hochzeit abgehalten werden, damit die zukünftige Ehefrau und der zukünftige Ehemann mit ihren Freunden und Familien...", "Bachelor and bachelorette parties are events held before marriage, where the future wife and husband celebrate with their friends and family...", "A legény- és leánybúcsú olyan  rendezvények, amelyeket a házasság előtt tartanak, hogy a leendő feleség és férj barátaikkal és családjukkal...", "L'addio al celibato e al nubilato sono eventi tenuti prima del matrimonio, dove la futura moglie e marito festeggiano con amici e familiari...", "独身最後のパーティーは、結婚前に開催されるイベントで、新郎新婦が友人や家族と...", "bachelor_party_description", "Мальчишник и девичник - это мероприятия, проводимые перед свадьбой, где будущие жена и муж празднуют со своими друзьями и семьей..." },
                    { 236, "Nápoje", "Getränke", "Drinks", "Italok", "Bevande", "ドリンク", "drinks", "Напитки" },
                    { 237, "Zábava", "Unterhaltung", "Entertainment", "Szórakoztatás", "Intrattenimento", "エンターテイメント", "entertainment", "Развлечения" },
                    { 238, "Jídlo", "Mahlzeit", "Meal", "Étkezés", "Pasto", "食事", "meal", "Еда" },
                    { 239, "Fotograf", "Fotograf", "Photographer", "Fotós", "Fotografo", "写真家", "photographer", "Фотограф" },
                    { 240, "Překvapení a hry", "Überraschungen und Spiele", "Surprises and games", "Meglepetések és játékok", "Sorprese e giochi", "サプライズとゲーム", "surprises_games", "Сюрпризы и игры" },
                    { 241, "Firemní večírek", "Firmenfeier", "Corporate party", "Céges party", "Festa aziendale", "企業パーティー", "corporate_party", "Корпоративная вечеринка" },
                    { 242, "Firemní večírek je akce pořádaná společností pro své zaměstnance, aby oslavili zábavným způsobem...", "Eine Firmenfeier ist eine Veranstaltung, die von einem Unternehmen für seine Mitarbeiter organisiert wird, um auf unterhaltsame Weise zu feiern...", "A corporate party is an event organized by a company for its employees to celebrate in an entertaining way...", "A céges party egy olyan rendezvény, amelyet egy vállalat szervez a munkavállalók számára, hogy szórakoztató módon ünnepeljék...", "Una festa aziendale è un evento organizzato da un'azienda per i suoi dipendenti per celebrare in modo divertente...", "企業パーティーは、企業が従業員のために開催する、楽しい方法で祝うイベントです...", "corporate_party_description", "Корпоративная вечеринка - это мероприятие, организованное компанией для своих сотрудников, чтобы отпраздновать в развлекательной форме..." },
                    { 243, "Catering a balíčky nápojů", "Catering und Getränkepakete", "Catering and drink packages", "Catering és italcsomagok", "Catering e pacchetti bevande", "ケータリングとドリンクパッケージ", "catering_drinks", "Кейтеринг и пакеты напитков" },
                    { 244, "Živá hudba", "Live-Musik", "Live music", "Élőzene", "Musica dal vivo", "生演奏", "live_music", "Живая музыка" },
                    { 245, "Show program", "Show-Programm", "Show program", "Showműsor", "Programma di spettacolo", "ショープログラム", "show_program", "Шоу-программа" },
                    { 246, "Teambuildingové programy", "Teambuilding-Programme", "Team building programs", "Csapatépítő programok", "Programmi di team building", "チームビルディングプログラム", "team_building", "Программы по командообразованию" },
                    { 247, "Vlastní událost", "Individuelle Veranstaltung", "Custom event", "Egyedi rendezvény", "Evento personalizzato", "カスタムイベント", "custom_event", "Индивидуальное мероприятие" },
                    { 248, "Personalizované místo, programy a dekorace přispívají k tomu, aby se událost odlišila od ostatních...", "Personalisierter Veranstaltungsort, Programme und Dekorationen tragen alle dazu bei, dass die Veranstaltung sich von anderen abhebt...", "Personalized venue, programs, and decorations all contribute to making the event stand out from the rest...", "A személyre szabott helyszín, programok és díszítés mind hozzájárulnak ahhoz, hogy a rendezvény kiemelkedjen a többi...", "Location personalizzata, programmi e decorazioni contribuiscono a far risaltare l'evento rispetto agli altri...", "パーソナライズされた会場、プログラム、装飾はすべて、イベントが他と一線を画すことに貢献します...", "custom_event_description", "Персонализированное место проведения, программы и декорации - все это способствует тому, чтобы мероприятие выделялось среди остальных..." },
                    { 249, "Nelze vytvořit novou událost bez služby!", "Ohne Dienstleistung kann kein neues Ereignis erstellt werden!", "Cannot create a new event without a service!", "Szolgáltatás nélkül nem lehet új eseményt létrehozni!", "Impossibile creare un nuovo evento senza un servizio!", "サービスなしで新しいイベントを作成することはできません！", "no_service_error", "Невозможно создать новое событие без услуги!" },
                    { 250, "Události se musí zúčastnit alespoň 1 osoba!", "Mindestens 1 Person muss an der Veranstaltung teilnehmen!", "At least 1 person must attend the event!", "A rendezvényen legalább 1 ember részt kell vegyen!", "Almeno 1 persona deve partecipare all'evento!", "イベントには少なくとも1人が参加する必要があります！", "min_attendees", "На мероприятии должен присутствовать как минимум 1 человек!" },
                    { 251, "Vybrat šablonu", "Vorlage auswählen", "Select template", "Sablon kiválasztása", "Seleziona modello", "テンプレートを選択", "select_template", "Выбрать шаблон" },
                    { 252, "Podrobnosti", "Details", "Details", "Részletek", "Dettagli", "詳細", "details_form", "Детали" },
                    { 253, "Typ události", "Veranstaltungstyp", "Event type", "Rendezvény típusa", "Tipo di evento", "イベントタイプ", "event_type_form", "Тип мероприятия" },
                    { 254, "Vyberte prosím jednu!", "Bitte wählen Sie eine aus!", "Please select one!", "Kérem válasszon egyet!", "Selezionane uno!", "1つ選択してください！", "please_select_one", "Пожалуйста, выберите один!" },
                    { 255, "Název události", "Name der Veranstaltung", "Event name", "Rendezvény neve", "Nome dell'evento", "イベント名", "event_name", "Название мероприятия" },
                    { 256, "Datum", "Datum", "Date", "Időpont", "Data", "日時", "date", "Дата" },
                    { 257, "Preferované umístění:", "Bevorzugter Ort:", "Preferred location:", "Preferált település:", "Località preferita:", "希望する場所：", "preferred_location_form", "Предпочтительное местоположение:" },
                    { 258, "Počet účastníků:", "Teilnehmerzahl:", "Number of attendees:", "Létszám:", "Numero di partecipanti:", "参加者数：", "attendees", "Количество участников:" },
                    { 259, "Služby", "Dienstleistungen", "Services", "Szolgáltatások", "Servizi", "サービス", "services_form", "Услуги" },
                    { 260, "Uplatnit kupón", "Gutschein einlösen", "Redeem coupon", "Kupon beváltása", "Riscatta coupon", "クーポンを利用する", "redeem_coupon", "Использовать купон" },
                    { 261, "Nemáte žádné uplatnitelné kupóny!", "Du hast keine einlösbaren Gutscheine!", "You don't have any redeemable coupons!", "Jelenleg nincs beváltható kuponod!", "Non hai coupon riscattabili!", "利用可能なクーポンがありません！", "no_coupons", "У вас нет купонов для использования!" },
                    { 262, "Dokončení", "Fertigstellung", "Finalization", "Véglegesítés", "Finalizzazione", "完了", "finalization", "Завершение" },
                    { 263, "Nabídka úspěšně přijata!", "Angebot erfolgreich angenommen!", "Offer successfully accepted!", "Ajánlat sikeresen elfogadva!", "Offerta accettata con successo!", "オファーが承認されました！", "offer_accepted", "Предложение успешно принято!" },
                    { 264, "Nabídka úspěšně smazána!", "Angebot erfolgreich gelöscht!", "Offer deleted successfully!", "Ajánlat törlése sikeres!", "Offerta eliminata con successo!", "オファーの削除に成功しました！", "offer_deleted_successfully", "Предложение успешно удалено!" },
                    { 265, "Přijmout nabídku", "Angebot annehmen", "Accept offer", "Ajánlat elfogadása", "Accetta offerta", "オファーを承諾する", "accept_offer", "Принять предложение" },
                    { 266, "Nabídky", "Angebote", "Quotes", "Árajánlatok", "Preventivi", "見積もり", "quotes", "Предложения" },
                    { 267, "Žádné dostupné nabídky!", "Keine verfügbaren Angebote!", "No available offers!", "Nincsenek elérhető ajánlatok!", "Nessuna offerta disponibile!", "利用可能なオファーはありません！", "no_quotes", "Нет доступных предложений!" },
                    { 268, "Špatné", "Schlecht", "Poor", "Gyenge", "Scarso", "悪い", "poor", "Плохо" },
                    { 269, "Podprůměrné", "Unterdurchschnittlich", "Below average", "Átlag alatti", "Sotto la media", "平均以下", "below_average", "Ниже среднего" },
                    { 270, "Průměrné", "Durchschnittlich", "Average", "Megfelelő", "Medio", "普通", "average", "Средний" },
                    { 271, "Velmi dobré", "Sehr gut", "Very good", "Nagyon jó", "Molto buono", "とても良い", "very_good", "Очень хорошо" },
                    { 272, "Vynikající", "Ausgezeichnet", "Excellent", "Kiváló", "Eccellente", "優れている", "excellent", "Отлично" },
                    { 273, "Žádné hodnocení", "Keine Bewertung", "No rating", "Nincs értékelés", "Nessuna valutazione", "評価なし", "no_rating", "Нет оценки" },
                    { 274, "Dosud pořádané události:", "Bisher organisierte Veranstaltungen:", "Events organized so far:", "Eddig rendezett események:", "Eventi organizzati finora:", "これまでに企画したイベント：", "events_organized", "Организованные на данный момент мероприятия:" },
                    { 275, "Typy událostí:", "Veranstaltungstypen:", "Event types:", "Rendezvényfajták:", "Tipi di eventi:", "イベントタイプ：", "event_types_organized", "Типы мероприятий:" },
                    { 276, "Kontakt", "Kontakt", "Contact", "Kapcsolat", "Contatti", "連絡先", "contact_section", "Контакты" },
                    { 277, "Hodnocení", "Bewertung", "Rating", "Értékelés", "Valutazione", "評価", "rating", "Рейтинг" },
                    { 278, "Recenze", "Bewertungen", "Reviews", "Vélemények", "Recensioni", "レビュー", "reviews", "Отзывы" },
                    { 279, "Zatím žádné recenze!", "Noch keine Bewertungen!", "No reviews yet!", "Még nincs egy értékelés sem!", "Nessuna recensione ancora!", "まだレビューはありません！", "no_reviews", "Пока нет отзывов!" },
                    { 280, "Filtr", "Filter", "Filter", "Szűrés", "Filtra", "フィルター", "filter", "Фильтр" },
                    { 281, "Všechny kategorie", "Alle Kategorien", "All categories", "Minden kategória", "Tutte le categorie", "すべてのカテゴリー", "all_categories", "Все категории" },
                    { 282, "Minimální hodnocení", "Mindestbewertung", "Minimum rating", "Minimum értékelés", "Valutazione minima", "最低評価", "min_rating", "Минимальный рейтинг" },
                    { 283, "Žádní organizátoři k zobrazení podle kritérií!", "Keine Organisatoren nach den Kriterien anzuzeigen!", "No organizers to display according to the criteria!", "Nincs a feltételek szerint megjeleníthető szervező!", "Nessun organizzatore da visualizzare secondo i criteri!", "条件に合う主催者はいません！", "no_organizers", "Нет организаторов для отображения по критериям!" },
                    { 284, "Délka recenze nesmí přesáhnout 500 znaků!", "Die Bewertungslänge darf 500 Zeichen nicht überschreiten!", "The review length must not exceed 500 characters!", "Az értékelés hossza nem haladhatja meg az 500 karaktert!", "La lunghezza della recensione non deve superare i 500 caratteri!", "レビューの長さは500文字を超えてはいけません！", "review_length", "Длина отзыва не должна превышать 500 символов!" },
                    { 285, "Nemůžete odeslat prázdnou recenzi!", "Sie können keine leere Bewertung abgeben!", "You cannot submit an empty review!", "Üres véleményt nem adhat le!", "Non puoi inviare una recensione vuota!", "空のレビューを送信することはできません！", "empty_review", "Вы не можете отправить пустой отзыв!" },
                    { 286, "Děkujeme za vaši recenzi!", "Vielen Dank für Ihre Bewertung!", "Thank you for your review!", "Köszönjük véleményét!", "Grazie per la tua recensione!", "レビューありがとうございます！", "thanks_for_review", "Спасибо за ваш отзыв!" },
                    { 287, "Obchodní podmínky", "Allgemeine Geschäftsbedingungen", "Terms and Conditions", "Általános Szerződési Feltételek", "Termini e Condizioni", "利用規約", "terms_conditions", "Условия использования" },
                    { 288, "Platné od: 1. dubna 2024", "Gültig ab: 1. April 2024", "Effective: April 1, 2024", "Hatályos: 2024. április 1.", "In vigore: 1 aprile 2024", "発効日：2024年4月1日", "effective_date", "Действует с: 1 апреля 2024 г." },
                    { 289, "1. Úvod", "1. Einführung", "1. Introduction", "1. Bevezetés", "1. Introduzione", "1. はじめに", "terms_section_1", "1. Введение" },
                    { 290, "EventMaster je aplikace pro organizaci událostí, která pomáhá uživatelům vytvářet události, spravovat faktury a administrovat uživatelské účty. Používáním aplikace přijímáte následující podmínky.", "EventMaster ist eine Veranstaltungsorganisations-Anwendung, die Benutzern hilft, Veranstaltungen zu erstellen, Rechnungen zu verwalten und Benutzerkonten zu administrieren. Durch die Nutzung der Anwendung akzeptieren Sie die folgenden Bedingungen.", "EventMaster is an event organizing application that helps users create events, manage invoices, and administer user accounts. By using the application, you accept the following terms.", "Az EventMaster egy rendezvényszervező alkalmazás, amely segít a felhasználóknak eseményeket létrehozni, kezelni a számlákat és adminisztrálni a felhasználói fiókokat. Az alkalmazás használatával Ön elfogadja az alábbi feltételeket.", "EventMaster è un'applicazione per l'organizzazione di eventi che aiuta gli utenti a creare eventi, gestire fatture e amministrare account utente. Utilizzando l'applicazione, accetti i seguenti termini.", "EventMasterは、ユーザーがイベントを作成し、請求書を管理し、ユーザーアカウントを管理するのを支援するイベント組織アプリケーションです。アプリケーションを使用することにより、以下の条件に同意したものとみなされます。", "terms_section_1_text", "EventMaster - это приложение для организации мероприятий, которое помогает пользователям создавать мероприятия, управлять счетами и администрировать учетные записи пользователей. Используя приложение, вы принимаете следующие условия." },
                    { 291, "2. Použití služby", "2. Nutzung des Dienstes", "2. Service Usage", "2. Szolgáltatás használata", "2. Utilizzo del servizio", "2. サービスの利用", "terms_section_2", "2. Использование услуг" },
                    { 292, "Službu lze používat pouze k legálním účelům. Uživatelé nesmí porušovat práva třetích stran a nesmí používat systém k odesílání spamu nebo podvodům.", "Der Dienst darf nur für rechtmäßige Zwecke genutzt werden. Benutzer dürfen nicht die Rechte Dritter verletzen und das System nicht für das Versenden von Spam oder Betrug nutzen.", "The service may only be used for lawful purposes. Users may not violate the rights of third parties and may not use the system for sending spam or fraud.", "A szolgáltatást csak jogszerű célokra lehet használni. A felhasználók nem sérthetik meg harmadik felek jogait, és nem használhatják a rendszert spamküldésre vagy csalásra.", "Il servizio può essere utilizzato solo per scopi legali. Gli utenti non possono violare i diritti di terzi e non possono utilizzare il sistema per l'invio di spam o frodi.", "サービスは合法的な目的でのみ使用できます。ユーザーは第三者の権利を侵害してはならず、スパム送信や詐欺行為にシステムを使用してはなりません。", "terms_section_2_text", "Услуга может использоваться только в законных целях. Пользователи не могут нарушать права третьих лиц и не могут использовать систему для отправки спама или мошенничества." },
                    { 293, "3. Účet a bezpečnost", "3. Konto und Sicherheit", "3. Account and Security", "3. Fiók és biztonság", "3. Account e sicurezza", "3. アカウントとセキュリティ", "terms_section_3", "3. Учетная запись и безопасность" },
                    { 294, "Uživatelé jsou povinni zajistit bezpečnost svých účtů. EventMaster nenese odpovědnost za škody vyplývající z neoprávněného přístupu.", "Benutzer sind verpflichtet, für die Sicherheit ihres Kontos zu sorgen. EventMaster übernimmt keine Haftung für Schäden, die aus unbefugtem Zugriff resultieren.", "Users are responsible for maintaining the security of their accounts. EventMaster is not liable for damages resulting from unauthorized access.", "A felhasználók kötelesek gondoskodni fiókjuk biztonságáról. Az EventMaster nem vállal felelősséget az illetéktelen hozzáférésekből eredő károkért.", "Gli utenti sono responsabili del mantenimento della sicurezza dei propri account. EventMaster non è responsabile per danni derivanti da accessi non autorizzati.", "ユーザーは自分のアカウントのセキュリティを維持する責任があります。EventMasterは、不正アクセスによる損害について責任を負いません。", "terms_section_3_text", "Пользователи обязаны обеспечивать безопасность своих учетных записей. EventMaster не несет ответственности за ущерб, возникший в результате несанкционированного доступа." },
                    { 295, "4. Platební podmínky", "4. Zahlungsbedingungen", "4. Payment Terms", "4. Fizetési feltételek", "4. Termini di pagamento", "4. 支払い条件", "terms_section_4", "4. Условия оплаты" },
                    { 296, "Pokud používáte placené části služby, souhlasíte s úhradou stanovených poplatků. Platební informace jsou zpracovávány bezpečně.", "Wenn Sie die kostenpflichtigen Teile des Dienstes nutzen, erklären Sie sich damit einverstanden, die festgelegten Gebühren zu zahlen. Zahlungsinformationen werden sicher behandelt.", "If you use the paid portions of the service, you agree to pay the specified fees. Payment information is handled securely.", "Ha a szolgáltatás fizetős részeit használja, Ön vállalja a meghatározott díjak megfizetését. A fizetési információkat biztonságosan kezeljük.", "Se utilizzi le parti a pagamento del servizio, accetti di pagare le tariffe specificate. Le informazioni di pagamento vengono gestite in modo sicuro.", "サービスの有料部分を利用する場合、指定された料金を支払うことに同意するものとします。支払い情報は安全に処理されます。", "terms_section_4_text", "Если вы используете платные части услуги, вы соглашаетесь оплачивать указанные сборы. Платежная информация обрабатывается безопасно." },
                    { 297, "5. Omezení odpovědnosti", "5. Haftungsbeschränkung", "5. Limitation of Liability", "5. Felelősség korlátozása", "5. Limitazione di responsabilità", "5. 責任の制限", "terms_section_5", "5. Ограничение ответственности" },
                    { 298, "EventMaster nenese odpovědnost za škody vyplývající z chyb, výpadků nebo potenciální ztráty dat v aplikaci.", "EventMaster übernimmt keine Haftung für Schäden, die aus Fehlern, Ausfällen oder potenziellem Datenverlust in der Anwendung resultieren.", "EventMaster is not liable for damages resulting from errors, outages, or potential data loss in the application.", "Az EventMaster nem vállal felelősséget az alkalmazás hibáiból, kimaradásaiból vagy az esetleges adatvesztésekből eredő károkért.", "EventMaster non è responsabile per danni derivanti da errori, interruzioni o potenziale perdita di dati nell'applicazione.", "EventMasterは、アプリケーションのエラー、停止、またはデータ損失の可能性によって生じる損害について責任を負いません。", "terms_section_5_text", "EventMaster не несет ответственности за ущерб, возникший в результате ошибок, сбоев или потенциальной потери данных в приложении." },
                    { 299, "6. Zpracování dat", "6. Datenverarbeitung", "6. Data Processing", "6. Adatkezelés", "6. Trattamento dei dati", "6. データ処理", "terms_section_6", "6. Обработка данных" },
                    { 300, "Vaše osobní údaje jsou zpracovávány v souladu s našimi Zásadami ochrany osobních údajů. Další informace o ochraně údajů naleznete v prohlášení o ochraně osobních údajů.", "Ihre persönlichen Daten werden gemäß unserer Datenschutzrichtlinie verarbeitet. Weitere Informationen zum Datenschutz finden Sie in der Datenschutzerklärung.", "Your personal data is processed in accordance with our Privacy Policy. Additional information regarding data protection can be found in the privacy statement.", "Az Ön személyes adatait az Adatvédelmi irányelveinknek megfelelően kezeljük. Az adatvédelemmel kapcsolatos további információkat az adatvédelmi tájékoztatóban találja.", "I tuoi dati personali vengono elaborati in conformità con la nostra Informativa sulla privacy. Ulteriori informazioni sulla protezione dei dati sono disponibili nell'informativa sulla privacy.", "あなたの個人データは、当社のプライバシーポリシーに従って処理されます。データ保護に関する追加情報は、プライバシーステートメントに記載されています。", "terms_section_6_text", "Ваши личные данные обрабатываются в соответствии с нашей Политикой конфиденциальности. Дополнительную информацию о защите данных можно найти в заявлении о конфиденциальности." },
                    { 301, "7. Úpravy", "7. Änderungen", "7. Modifications", "7. Módosítások", "7. Modifiche", "7. 変更", "terms_section_7", "7. Изменения" },
                    { 302, "Vyhrazujeme si právo kdykoli upravit Obchodní podmínky. Uživatelé budou o změnách informováni předem.", "Wir behalten uns das Recht vor, die Allgemeinen Geschäftsbedingungen jederzeit zu ändern. Benutzer werden im Voraus über Änderungen informiert.", "We reserve the right to modify the Terms and Conditions at any time. Users will be notified in advance of any changes.", "Fenntartjuk a jogot az ÁSZF bármikori módosítására. A változásokról előzetesen értesítjük a felhasználókat.", "Ci riserviamo il diritto di modificare i Termini e Condizioni in qualsiasi momento. Gli utenti saranno avvisati in anticipo di eventuali modifiche.", "当社は、いつでも利用規約を変更する権利を留保します。変更がある場合は、事前にユーザーに通知されます。", "terms_section_7_text", "Мы оставляем за собой право изменять Условия использования в любое время. Пользователи будут заранее уведомлены о любых изменениях." },
                    { 303, "Uspořádejte si vlastní akci snadno!", "Organisieren Sie einfach Ihre eigene Veranstaltung!", "Organize your own event easily!", "Szervezzen Ön is rendezvényt egyszerűen!", "Organizza facilmente il tuo evento!", "簡単にイベントを企画しましょう！", "organize_event", "Легко организуйте собственное мероприятие!" },
                    { 304, "Více informací", "Mehr Infos", "More info", "Bővebben", "Maggiori informazioni", "詳細", "more_info", "Подробнее" },
                    { 305, "Svatby, konference, stand-up show...", "Hochzeiten, Konferenzen, Stand-up-Shows...", "Weddings, conferences, standup shows...", "Esküvők, konferenciák, standupok...", "Matrimoni, conferenze, spettacoli stand-up...", "結婚式、会議、スタンドアップショー...", "event_types_tagline", "Свадьбы, конференции, стендап-шоу..." },
                    { 306, "(téměř)", "(fast)", "(almost)", "(majdnem)", "(quasi)", "(ほぼ)", "we_handle_almost", "(почти)" },
                    { 307, "VŠE", "ALLES", "EVERYTHING", "MINDENT", "TUTTO", "すべて", "we_handle_everything", "ВСЁ" },
                    { 308, "zařídíme!", "erledigen wir!", "we handle!", "elintézünk!", "gestiamo noi!", "対応します！", "we_handle", "мы решаем!" },
                    { 309, "A neříkáme to jen my:", "Und nicht nur wir sagen das:", "And we're not the only ones saying this:", "És ezt nem csak mi állítjuk:", "E non siamo gli unici a dirlo:", "そして、私たちだけがそう言っているわけではありません：", "not_just_us", "И не только мы это говорим:" },
                    { 310, "registrovaní uživatelé", "registrierte Benutzer", "registered users", "regisztrált felhasználó", "utenti registrati", "登録ユーザー", "registered_users", "зарегистрированных пользователей" },
                    { 311, "úspěšných událostí", "erfolgreiche Veranstaltungen", "successful events", "sikeres rendezvény", "eventi di successo", "成功したイベント", "successful_events", "успешных мероприятий" },
                    { 312, "Jste připraveni uspořádat svou první událost?", "Sind Sie bereit, Ihre erste Veranstaltung zu organisieren?", "Are you ready to organize your first event?", "Készen áll megszervezni első rendezvényét?", "Sei pronto per organizzare il tuo primo evento?", "最初のイベントを企画する準備はできていますか？", "ready_to_organize", "Вы готовы организовать свое первое мероприятие?" },
                    { 313, "Pojďme začít!", "Fangen wir an!", "Let's get started!", "Vágjunk bele!", "Iniziamo!", "始めましょう！", "lets_get_started", "Давайте начнем!" },
                    { 314, "Účet je odhlášen.", "Das Konto ist abgemeldet.", "The account is logged out.", "A fiók ki van jelentkezve.", "L'account è disconnesso.", "アカウントはログアウトしています。", "account_logged_out", "Аккаунт вышел из системы." },
                    { 315, "Uživatel nebyl nalezen.", "Der Benutzer wurde nicht gefunden.", "The user was not found.", "A felhasználó nem található.", "L'utente non è stato trovato.", "ユーザーが見つかりませんでした。", "user_not_found", "Пользователь не найден." },
                    { 316, "Uživatelé úspěšně načteni", "Benutzer erfolgreich abgerufen", "Users fetched successfully", "Felhasználók sikeresen lekérve", "Utenti recuperati con successo", "ユーザーの取得に成功しました", "users_fetched", "Пользователи успешно получены" },
                    { 317, "Uživatel nenalezen", "Benutzer nicht gefunden", "User not found", "Felhasználó nem található", "Utente non trovato", "ユーザーが見つかりません", "user_not_found_short", "Пользователь не найден" },
                    { 318, "Uživatel úspěšně načten", "Benutzer erfolgreich abgerufen", "User fetched successfully", "Felhasználó sikeresen lekérve", "Utente recuperato con successo", "ユーザーの取得に成功しました", "user_fetched", "Пользователь успешно получен" },
                    { 319, "Uživatel nemá avatar.", "Der Benutzer hat keinen Avatar.", "The user has no avatar.", "A felhasználónak nincs profilképe.", "L'utente non ha un avatar.", "ユーザーはアバターを持っていません。", "no_avatar", "У пользователя нет аватара." },
                    { 320, "Události uživatele úspěšně načteny", "Benutzerereignisse erfolgreich abgerufen", "User events fetched successfully", "Felhasználói események sikeresen lekérve", "Eventi utente recuperati con successo", "ユーザーイベントの取得に成功しました", "user_events_fetched", "События пользователя успешно получены" },
                    { 321, "Odstranění účtu", "Kontolöschung", "Account Deletion", "Fiók törlése", "Eliminazione dell'account", "アカウント削除", "account_deletion", "Удаление аккаунта" },
                    { 322, "Byl jste vyloučen z platformy. Pokud se domníváte, že se jedná o chybu, kontaktujte podporu.", "Sie wurden von der Plattform gesperrt. Wenn Sie glauben, dass dies ein Fehler ist, kontaktieren Sie bitte den Support.", "You have been banned from the platform. If you believe this is a mistake, please contact support.", "Ön ki lett tiltva a platformról. Ha úgy gondolja, hogy ez tévedés, kérjük, vegye fel a kapcsolatot az ügyfélszolgálattal.", "Sei stato bannato dalla piattaforma. Se ritieni che si tratti di un errore, contatta l'assistenza.", "あなたはプラットフォームからBanされました。これが間違いだと思われる場合は、サポートにお問い合わせください。", "user_banned", "Вы были заблокированы на платформе. Если вы считаете, что это ошибка, пожалуйста, свяжитесь с поддержкой." },
                    { 323, "Uživatel úspěšně smazán", "Benutzer erfolgreich gelöscht", "User deleted successfully", "Felhasználó sikeresen törölve", "Utente eliminato con successo", "ユーザーの削除に成功しました", "user_deleted", "Пользователь успешно удален" },
                    { 324, "Uživatel není smazán", "Benutzer ist nicht gelöscht", "User is not deleted", "A felhasználó nincs törölve", "L'utente non è stato eliminato", "ユーザーは削除されていません", "user_not_deleted", "Пользователь не удален" },
                    { 325, "Obnovení účtu", "Kontowiederherstellung", "Account Restoration", "Fiók helyreállítása", "Ripristino dell'account", "アカウント復元", "account_restoration", "Восстановление аккаунта" },
                    { 326, "Váš účet byl obnoven. Vítejte zpět!", "Ihr Konto wurde wiederhergestellt. Willkommen zurück!", "Your account has been restored. Welcome back!", "Fiókja helyreállításra került. Üdvözöljük újra!", "Il tuo account è stato ripristinato. Bentornato!", "あなたのアカウントが復元されました。お帰りなさい！", "account_restored", "Ваша учетная запись восстановлена. Добро пожаловать!" },
                    { 327, "Uživatel úspěšně obnoven", "Benutzer erfolgreich wiederhergestellt", "User restored successfully", "Felhasználó sikeresen helyreállítva", "Utente ripristinato con successo", "ユーザーの復元に成功しました", "user_restored", "Пользователь успешно восстановлен" },
                    { 328, "Role úspěšně načteny", "Rollen erfolgreich abgerufen", "Roles fetched successfully", "Szerepkörök sikeresen lekérve", "Ruoli recuperati con successo", "ロールの取得に成功しました", "roles_fetched", "Роли успешно получены" },
                    { 329, "Role nenalezena", "Rolle nicht gefunden", "Role not found", "Szerepkör nem található", "Ruolo non trovato", "ロールが見つかりません", "role_not_found", "Роль не найдена" },
                    { 330, "Nejste oprávněni provést tuto akci.", "Sie sind nicht berechtigt, diese Aktion auszuführen.", "You are not authorized to perform this action.", "Nincs jogosultsága végrehajtani ezt a műveletet.", "Non sei autorizzato a eseguire questa azione.", "このアクションを実行する権限がありません。", "not_authorized", "Вы не авторизованы для выполнения этого действия." },
                    { 331, "Uživatel již tuto roli má", "Benutzer hat diese Rolle bereits", "User already has this role", "A felhasználó már rendelkezik ezzel a szerepkörrel", "L'utente ha già questo ruolo", "ユーザーはすでにこのロールを持っています", "user_has_role", "Пользователь уже имеет эту роль" },
                    { 332, "Změna role", "Rollenänderung", "Role Change", "Szerepkör változtatás", "Cambio di ruolo", "ロール変更", "role_change", "Изменение роли" },
                    { 333, "Vaše role byla změněna! Nyní jste", "Ihre Rolle wurde geändert! Sie sind jetzt ein(e)", "Your role has been changed! You are now a(n)", "Szerepköre megváltozott! Ön most egy", "Il tuo ruolo è stato cambiato! Ora sei un", "あなたのロールが変更されました！あなたは現在", "role_changed", "Ваша роль изменена! Теперь вы" },
                    { 334, "Role úspěšně změněna", "Rolle erfolgreich geändert", "Role changed successfully", "Szerepkör sikeresen megváltoztatva", "Ruolo cambiato con successo", "ロールの変更に成功しました", "role_change_success", "Роль успешно изменена" },
                    { 335, "Kupóny úspěšně aktualizovány", "Gutscheine erfolgreich aktualisiert", "Coupons updated successfully", "Kuponok sikeresen frissítve", "Coupon aggiornati con successo", "クーポンの更新に成功しました", "coupons_updated", "Купоны успешно обновлены" },
                    { 336, "Typ události již existuje", "Ereignistyp existiert bereits", "Event type already exists", "Az eseménytípus már létezik", "Il tipo di evento esiste già", "イベントタイプはすでに存在します", "event_type_exists", "Тип события уже существует" },
                    { 337, "Typ události úspěšně přidán", "Ereignistyp erfolgreich hinzugefügt", "Event type added successfully", "Eseménytípus sikeresen hozzáadva", "Tipo di evento aggiunto con successo", "イベントタイプの追加に成功しました", "event_type_added", "Тип события успешно добавлен" },
                    { 338, "Typ události úspěšně upraven", "Ereignistyp erfolgreich geändert", "Event type modified successfully", "Eseménytípus sikeresen módosítva", "Tipo di evento modificato con successo", "イベントタイプの変更に成功しました", "event_type_modified", "Тип события успешно изменен" },
                    { 339, "Existuje pouze jeden typ události, který je používán událostmi", "Es existiert nur ein Ereignistyp, der von Ereignissen verwendet wird", "Only one event type exists, which is used by events", "Csak egy eseménytípus létezik, amelyet események használnak", "Esiste un solo tipo di evento, che è utilizzato dagli eventi", "イベントで使用されているイベントタイプは1つだけです", "only_one_event_type", "Существует только один тип события, который используется событиями" },
                    { 340, "Typ události má události", "Ereignistyp hat Ereignisse", "Event type has events", "Az eseménytípushoz események tartoznak", "Il tipo di evento ha eventi", "イベントタイプにはイベントがあります", "event_type_has_events", "У типа события есть события" },
                    { 341, "Náhradní typ je stejný jako odstraněný typ", "Ersatztyp ist derselbe wie der entfernte Typ", "Replacement type is the same as the removed type", "A helyettesítő típus megegyezik az eltávolított típussal", "Il tipo di sostituzione è lo stesso del tipo rimosso", "置換タイプは削除されたタイプと同じです", "replacement_type_same", "Тип замены такой же, как удаленный тип" },
                    { 342, "Náhradní typ nenalezen", "Ersatztyp nicht gefunden", "Replacement type not found", "Helyettesítő típus nem található", "Tipo di sostituzione non trovato", "置換タイプが見つかりません", "replacement_type_not_found", "Тип замены не найден" },
                    { 343, "Typ události úspěšně odstraněn", "Ereignistyp erfolgreich entfernt", "Event type removed successfully", "Eseménytípus sikeresen eltávolítva", "Tipo di evento rimosso con successo", "イベントタイプの削除に成功しました", "event_type_removed", "Тип события успешно удален" },
                    { 344, "Dvoufaktorová autentizace vyžadována", "Zwei-Faktor-Authentifizierung erforderlich", "Two-factor authentication required", "Kétfaktoros hitelesítés szükséges", "Autenticazione a due fattori richiesta", "二要素認証が必要です", "2fa_required", "Требуется двухфакторная аутентификация" },
                    { 345, "Neplatné heslo", "Ungültiges Passwort", "Invalid password", "Érvénytelen jelszó", "Password non valida", "無効なパスワード", "invalid_password", "Неверный пароль" },
                    { 346, "Účet uzamčen. Zkuste to prosím později.", "Konto gesperrt. Bitte versuchen Sie es später erneut.", "Account locked. Please try again later.", "Fiók zárolva. Kérjük, próbálja újra később.", "Account bloccato. Riprova più tardi.", "アカウントがロックされています。後でもう一度お試しください。", "account_locked", "Учетная запись заблокирована. Пожалуйста, повторите попытку позже." },
                    { 347, "Potvrďte svůj e-mail pro přihlášení", "Bitte bestätigen Sie Ihre E-Mail-Adresse, um sich anzumelden", "Please confirm your email to login", "Kérjük, erősítse meg e-mail címét a bejelentkezéshez", "Conferma la tua email per accedere", "ログインするにはメールを確認してください", "confirm_email", "Пожалуйста, подтвердите свою электронную почту для входа" },
                    { 348, "Neplatný ověřovací kód", "Ungültiger Bestätigungscode", "Invalid verification code", "Érvénytelen ellenőrző kód", "Codice di verifica non valido", "無効な確認コード", "invalid_verification_code", "Недействительный проверочный код" },
                    { 349, "Role neexistuje", "Rolle existiert nicht", "Role does not exist", "A szerepkör nem létezik", "Il ruolo non esiste", "ロールが存在しません", "role_not_exist", "Роль не существует" },
                    { 350, "E-mail je již používán", "E-Mail wird bereits verwendet", "Email is already in use", "Az email cím már használatban van", "L'email è già in uso", "メールアドレスはすでに使用されています", "email_in_use", "Электронная почта уже используется" },
                    { 351, "Uživatelské jméno nemůže obsahovat po sobě jdoucí mezery.", "Benutzername darf keine aufeinanderfolgenden Leerzeichen enthalten.", "Username cannot contain consecutive spaces.", "A felhasználónév nem tartalmazhat egymást követő szóközöket.", "Il nome utente non può contenere spazi consecutivi.", "ユーザー名に連続したスペースを含めることはできません。", "username_spaces", "Имя пользователя не может содержать последовательные пробелы." },
                    { 352, "Registrace úspěšná! Potvrďte svůj e-mail pro přihlášení.", "Erfolgreich registriert! Bitte bestätigen Sie Ihre E-Mail-Adresse, um sich anzumelden.", "Registered successfully! Please confirm your email to login.", "Sikeres regisztráció! Kérjük, erősítse meg e-mail címét a bejelentkezéshez.", "Registrazione effettuata con successo! Conferma la tua email per accedere.", "登録に成功しました！ログインするにはメールを確認してください。", "register_success", "Регистрация прошла успешно! Пожалуйста, подтвердите свою электронную почту для входа." },
                    { 353, "Je vyžadováno ID uživatele a token", "Benutzer-ID und Token sind erforderlich", "User ID and token are required", "Felhasználói azonosító és token szükséges", "Sono richiesti ID utente e token", "ユーザーIDとトークンが必要です", "user_id_token_required", "Требуются ID пользователя и токен" },
                    { 354, "Chyba při potvrzování vašeho e-mailu. Zkuste to prosím znovu.", "Fehler beim Bestätigen Ihrer E-Mail. Bitte versuchen Sie es erneut.", "Error confirming your email. Please try again.", "Hiba az e-mail megerősítése során. Kérjük, próbálja újra.", "Errore durante la conferma della tua email. Riprova.", "メールの確認中にエラーが発生しました。もう一度お試しください。", "email_confirm_error", "Ошибка подтверждения вашей электронной почты. Пожалуйста, попробуйте снова." },
                    { 355, "Úspěšná registrace!", "Erfolgreiche Registrierung!", "Successful registration!", "Sikeres regisztráció!", "Registrazione riuscita!", "登録成功！", "registration_success", "Успешная регистрация!" },
                    { 356, "Můžete bezpečně zavřít stránku a přihlásit se.", "Sie können die Seite sicher schließen und sich anmelden.", "You can safely close the page and log in.", "Nyugodtan bezárhatja az oldalt és bejelentkezhet.", "Puoi chiudere tranquillamente la pagina e accedere.", "ページを安全に閉じてログインできます。", "close_and_login", "Вы можете безопасно закрыть страницу и войти в систему." },
                    { 357, "Je vyžadováno ID uživatele, telefonní token a telefonní číslo", "Benutzer-ID, Telefon-Token und Telefonnummer sind erforderlich", "User ID, phone token, and phone number are required", "Felhasználói azonosító, telefon token és telefonszám szükséges", "Sono richiesti ID utente, token telefonico e numero di telefono", "ユーザーID、電話トークン、電話番号が必要です", "phone_verification_required", "Требуются ID пользователя, телефонный токен и номер телефона" },
                    { 358, "Chyba při ověřování vašeho telefonního čísla. Zkuste to prosím znovu.", "Fehler bei der Überprüfung Ihrer Telefonnummer. Bitte versuchen Sie es erneut.", "Error verifying your phone number. Please try again.", "Hiba a telefonszám ellenőrzése során. Kérjük, próbálja újra.", "Errore durante la verifica del tuo numero di telefono. Riprova.", "電話番号の確認中にエラーが発生しました。もう一度お試しください。", "phone_verify_error", "Ошибка проверки вашего номера телефона. Пожалуйста, попробуйте снова." },
                    { 359, "Děkujeme za ověření telefonního čísla. Nyní se můžete přihlásit ke svému účtu.", "Vielen Dank für die Bestätigung Ihrer Telefonnummer. Sie können sich jetzt bei Ihrem Konto anmelden.", "Thank you for verifying your phone number. You can now login to your account.", "Köszönjük a telefonszáma ellenőrzését. Most már bejelentkezhet fiókjába.", "Grazie per aver verificato il tuo numero di telefono. Ora puoi accedere al tuo account.", "電話番号を確認していただきありがとうございます。アカウントにログインできるようになりました。", "phone_verify_success", "Спасибо за подтверждение номера телефона. Теперь вы можете войти в свою учетную запись." },
                    { 360, "E-mail je vyžadován", "E-Mail ist erforderlich", "Email is required", "E-mail cím megadása kötelező", "L'email è richiesta", "メールアドレスが必要です", "email_required", "Требуется электронная почта" },
                    { 361, "Odkaz pro resetování hesla byl odeslán na váš e-mail.", "Ein Link zum Zurücksetzen des Passworts wurde an Ihre E-Mail-Adresse gesendet.", "Password reset link has been sent to your email.", "Jelszó-visszaállítási link elküldve az e-mail címére.", "Il link per reimpostare la password è stato inviato alla tua email.", "パスワードリセットリンクがメールに送信されました。", "password_reset_link", "Ссылка для сброса пароля отправлена на вашу электронную почту." },
                    { 362, "E-mail, token a heslo jsou vyžadovány", "E-Mail, Token und Passwort sind erforderlich", "Email, token, and password are required", "E-mail, token és jelszó megadása kötelező", "Email, token e password sono richiesti", "メール、トークン、パスワードが必要です", "password_reset_required", "Требуются электронная почта, токен и пароль" },
                    { 363, "Chyba při resetování hesla. Zkuste to prosím znovu.", "Fehler beim Zurücksetzen Ihres Passworts. Bitte versuchen Sie es erneut.", "Error resetting your password. Please try again.", "Hiba a jelszó visszaállítása során. Kérjük, próbálja újra.", "Errore durante il ripristino della password. Riprova.", "パスワードのリセット中にエラーが発生しました。もう一度お試しください。", "password_reset_error", "Ошибка сброса пароля. Пожалуйста, попробуйте снова." },
                    { 364, "Heslo bylo úspěšně resetováno. Nyní se můžete přihlásit ke svému účtu.", "Passwort erfolgreich zurückgesetzt. Sie können sich jetzt bei Ihrem Konto anmelden.", "Password reset successfully. You can now login to your account.", "Jelszó sikeresen visszaállítva. Most már bejelentkezhet fiókjába.", "Password reimpostata con successo. Ora puoi accedere al tuo account.", "パスワードのリセットに成功しました。アカウントにログインできるようになりました。", "password_reset_success", "Пароль успешно сброшен. Теперь вы можете войти в свою учетную запись." },
                    { 365, "Odhlášení úspěšné", "Erfolgreich abgemeldet", "Logged out successfully", "Sikeres kijelentkezés", "Disconnesso con successo", "ログアウトに成功しました", "logout_success", "Выход выполнен успешно" },
                    { 366, "Nebyl poskytnut žádný token", "Kein Token angegeben", "No token provided", "Nincs megadva token", "Nessun token fornito", "トークンが提供されていません", "no_token", "Токен не предоставлен" },
                    { 367, "Token úspěšně obnoven", "Token erfolgreich aktualisiert", "Token refreshed successfully", "Token sikeresen frissítve", "Token aggiornato con successo", "トークンの更新に成功しました", "token_refresh_success", "Токен успешно обновлен" },
                    { 368, "Chyba při načítání informací o externím přihlášení", "Fehler beim Laden externer Anmeldeinformationen", "Error loading external login information", "Hiba a külső bejelentkezési információk betöltése során", "Errore durante il caricamento delle informazioni di accesso esterne", "外部ログイン情報の読み込み中にエラーが発生しました", "external_login_error", "Ошибка загрузки информации о внешнем входе" },
                    { 369, "Chyba při přihlašování s externím poskytovatelem", "Fehler bei der Anmeldung mit externem Anbieter", "Error logging in with external provider", "Hiba a külső szolgáltatón keresztüli bejelentkezés során", "Errore durante l'accesso con provider esterno", "外部プロバイダーでのログイン中にエラーが発生しました", "external_provider_error", "Ошибка входа с внешним провайдером" },
                    { 370, "Tato metoda přihlášení byla odstraněna z účtu.", "Diese Anmeldemethode wurde aus dem Konto entfernt.", "This login method has been removed from the account.", "Ez a bejelentkezési módszer el lett távolítva a fiókból.", "Questo metodo di accesso è stato rimosso dall'account.", "このログイン方法はアカウントから削除されました。", "login_method_removed", "Этот метод входа был удален из учетной записи." },
                    { 371, "Chaty úspěšně načteny.", "Chats erfolgreich abgerufen.", "Chats fetched successfully.", "Csevegések sikeresen lekérve.", "Chat recuperate con successo.", "チャットの取得に成功しました。", "chats_fetched", "Чаты успешно получены." },
                    { 372, "Účet není oprávněn vytvářet chaty.", "Das Konto ist nicht berechtigt, Chats zu erstellen.", "The account is not authorized to create chats.", "A fiók nem jogosult csevegések létrehozására.", "L'account non è autorizzato a creare chat.", "アカウントはチャットを作成する権限がありません。", "not_authorized_chat", "Учетная запись не авторизована для создания чатов." },
                    { 373, "Zprávy úspěšně načteny.", "Nachrichten erfolgreich abgerufen.", "Messages fetched successfully.", "Üzenetek sikeresen lekérve.", "Messaggi recuperati con successo.", "メッセージの取得に成功しました。", "messages_fetched", "Сообщения успешно получены." },
                    { 374, "Chat nenalezen.", "Chat nicht gefunden.", "Chat not found.", "Csevegés nem található.", "Chat non trovata.", "チャットが見つかりません。", "chat_not_found", "Чат не найден." },
                    { 375, "Uživatel nemá přístup k tomuto chatu.", "Benutzer hat keinen Zugriff auf diesen Chat.", "User does not have access to this chat.", "A felhasználónak nincs hozzáférése ehhez a csevegéshez.", "L'utente non ha accesso a questa chat.", "ユーザーはこのチャットにアクセスできません。", "no_chat_access", "У пользователя нет доступа к этому чату." },
                    { 376, "Zpráva je vyžadována.", "Nachricht ist erforderlich.", "Message is required.", "Üzenet megadása kötelező.", "Il messaggio è obbligatorio.", "メッセージが必要です。", "message_required", "Требуется сообщение." },
                    { 377, "Partner nebyl nalezen.", "Der Partner wurde nicht gefunden.", "The partner was not found.", "A partner nem található.", "Il partner non è stato trovato.", "パートナーが見つかりませんでした。", "partner_not_found", "Партнер не найден." },
                    { 378, "Nemůžete vytvořit chat sami se sebou.", "Sie können keinen Chat mit sich selbst erstellen.", "You cannot create a chat with yourself.", "Nem hozhat létre csevegést saját magával.", "Non puoi creare una chat con te stesso.", "自分自身とチャットを作成することはできません。", "no_self_chat", "Вы не можете создать чат с самим собой." },
                    { 379, "Neplatný partner.", "Ungültiger Partner.", "Invalid partner.", "Érvénytelen partner.", "Partner non valido.", "無効なパートナー。", "invalid_partner", "Недействительный партнер." },
                    { 380, "Chat úspěšně vytvořen.", "Chat erfolgreich erstellt.", "Chat created successfully.", "Csevegés sikeresen létrehozva.", "Chat creata con successo.", "チャットの作成に成功しました。", "chat_created", "Чат успешно создан." },
                    { 381, "Účet není oprávněn odesílat zprávy.", "Das Konto ist nicht berechtigt, Nachrichten zu senden.", "The account is not authorized to send messages.", "A fiók nem jogosult üzenetek küldésére.", "L'account non è autorizzato a inviare messaggi.", "アカウントはメッセージを送信する権限がありません。", "not_authorized_message", "Учетная запись не авторизована для отправки сообщений." },
                    { 382, "Zpráva úspěšně odeslána.", "Nachricht erfolgreich gesendet.", "Message sent successfully.", "Üzenet sikeresen elküldve.", "Messaggio inviato con successo.", "メッセージの送信に成功しました。", "message_sent", "Сообщение успешно отправлено." },
                    { 383, "Účet není oprávněn získat počet nepřečtených zpráv.", "Das Konto ist nicht berechtigt, die Anzahl ungelesener Nachrichten abzurufen.", "The account is not authorized to get unread messages count.", "A fiók nem jogosult az olvasatlan üzenetek számának lekérésére.", "L'account non è autorizzato a ottenere il conteggio dei messaggi non letti.", "アカウントは未読メッセージ数を取得する権限がありません。", "not_authorized_unread", "Учетная запись не авторизована для получения количества непрочитанных сообщений." },
                    { 384, "Počet nepřečtených zpráv úspěšně načten.", "Anzahl ungelesener Nachrichten erfolgreich abgerufen.", "Unread messages count fetched successfully.", "Olvasatlan üzenetek száma sikeresen lekérve.", "Conteggio messaggi non letti recuperato con successo.", "未読メッセージ数の取得に成功しました。", "unread_fetched", "Количество непрочитанных сообщений успешно получено." },
                    { 385, "Profil klienta nalezen", "Kundenprofil gefunden", "Client profile found", "Ügyfélprofil megtalálva", "Profilo cliente trovato", "クライアントプロフィールが見つかりました", "client_profile_found", "Профиль клиента найден" },
                    { 386, "E-mail je již obsazen.", "E-Mail ist bereits vergeben.", "Email is already taken.", "Az e-mail cím már foglalt.", "L'email è già stata presa.", "メールアドレスはすでに使用されています。", "email_taken", "Электронная почта уже занята." },
                    { 387, "Neplatné datum narození. Uživatel musí být alespoň 18 let starý.", "Ungültiges Geburtsdatum. Der Benutzer muss mindestens 18 Jahre alt sein.", "Invalid birth date. The user must be at least 18 years old.", "Érvénytelen születési dátum. A felhasználónak legalább 18 évesnek kell lennie.", "Data di nascita non valida. L'utente deve avere almeno 18 anni.", "無効な生年月日。ユーザーは少なくとも18歳以上である必要があります。", "invalid_birth_date", "Недействительная дата рождения. Пользователь должен быть не моложе 18 лет." },
                    { 388, "Neplatný formát telefonního čísla.", "Ungültiges Telefonnummernformat.", "Invalid phone number format.", "Érvénytelen telefonszám formátum.", "Formato numero di telefono non valido.", "無効な電話番号形式。", "invalid_phone_format", "Недействительный формат номера телефона." },
                    { 389, "Telefonní číslo je již obsazeno.", "Telefonnummer ist bereits vergeben.", "Phone number is already taken.", "A telefonszám már foglalt.", "Il numero di telefono è già stato preso.", "電話番号はすでに使用されています。", "phone_taken", "Номер телефона уже занят." },
                    { 390, "Profil klienta úspěšně aktualizován", "Kundenprofil erfolgreich aktualisiert", "Client profile updated successfully", "Ügyfélprofil sikeresen frissítve", "Profilo cliente aggiornato con successo", "クライアントプロフィールの更新に成功しました", "client_profile_updated", "Профиль клиента успешно обновлен" },
                    { 391, "Uživatel nemá žádné události.", "Der Benutzer hat keine Ereignisse.", "The user has no events.", "A felhasználónak nincsenek eseményei.", "L'utente non ha eventi.", "ユーザーにはイベントがありません。", "no_user_events", "У пользователя нет событий." },
                    { 392, "Neplatná data události. Zkontrolujte databázi.", "Ungültige Ereignisdaten. Überprüfen Sie die Datenbank.", "Invalid event data. Check database.", "Érvénytelen eseményadatok. Ellenőrizze az adatbázist.", "Dati evento non validi. Controlla il database.", "無効なイベントデータ。データベースを確認してください。", "invalid_event_data", "Недействительные данные события. Проверьте базу данных." },
                    { 393, "Událost nalezena", "Ereignis gefunden", "Event found", "Esemény megtalálva", "Evento trovato", "イベントが見つかりました", "event_found", "Событие найдено" },
                    { 394, "Kupony nalezeny", "Gutscheine gefunden", "Coupons found", "Kuponok megtalálva", "Coupon trovati", "クーポンが見つかりました", "coupons_found", "Купоны найдены" },
                    { 395, "Neplatná data. Vyplňte prosím všechna povinná pole.", "Ungültige Daten. Bitte geben Sie alle erforderlichen Felder an.", "Invalid data. Please provide all required fields.", "Érvénytelen adatok. Kérjük, adja meg az összes kötelező mezőt.", "Dati non validi. Fornisci tutti i campi richiesti.", "無効なデータ。必須フィールドをすべて入力してください。", "invalid_data", "Недействительные данные. Пожалуйста, укажите все необходимые поля." },
                    { 396, "Datum musí být v budoucnosti.", "Datum muss in der Zukunft liegen.", "Date must be in the future.", "A dátumnak a jövőben kell lennie.", "La data deve essere nel futuro.", "日付は未来である必要があります。", "future_date", "Дата должна быть в будущем." },
                    { 397, "Kapacita musí být větší než 0.", "Kapazität muss größer als 0 sein.", "Capacity must be greater than 0.", "A befogadóképességnek nagyobbnak kell lennie 0-nál.", "La capacità deve essere maggiore di 0.", "収容人数は0より大きい必要があります。", "capacity_greater_than_zero", "Вместимость должна быть больше 0." },
                    { 398, "Je vyžadována alespoň jedna služba.", "Mindestens ein Dienst ist erforderlich.", "At least one service is required.", "Legalább egy szolgáltatás szükséges.", "È richiesto almeno un servizio.", "少なくとも1つのサービスが必要です。", "service_required", "Требуется хотя бы одна услуга." },
                    { 399, "Neplatné ID kupónu.", "Ungültige Gutschein-ID.", "Invalid coupon id.", "Érvénytelen kupon azonosító.", "ID coupon non valido.", "無効なクーポンID。", "invalid_coupon_id", "Недействительный идентификатор купона." },
                    { 400, "Duplicitní ID kupónu.", "Doppelte Gutschein-ID.", "Duplicate coupon id.", "Ismétlődő kupon azonosító.", "ID coupon duplicato.", "重複したクーポンID。", "duplicate_coupon_id", "Дублированный идентификатор купона." },
                    { 401, "Duplicitní služba.", "Doppelter Dienst.", "Duplicate service.", "Ismétlődő szolgáltatás.", "Servizio duplicato.", "重複したサービス。", "duplicate_service", "Дублированная услуга." },
                    { 402, "Název služby musí mít méně než 50 znaků.", "Dienstname muss weniger als 50 Zeichen haben.", "Service name must be less than 50 characters.", "A szolgáltatás neve legfeljebb 50 karakter lehet.", "Il nome del servizio deve contenere meno di 50 caratteri.", "サービス名は50文字未満である必要があります。", "service_name_length", "Название услуги должно содержать менее 50 символов." },
                    { 403, "Název události je již obsazen.", "Ereignisname ist bereits vergeben.", "Event name is already taken.", "Az esemény neve már foglalt.", "Il nome dell'evento è già stato preso.", "イベント名はすでに使用されています。", "event_name_taken", "Название события уже занято." },
                    { 404, "Chyba při přidávání služby místa.", "Fehler beim Hinzufügen des Ortsdienstes.", "Error adding place service.", "Hiba a helyszíni szolgáltatás hozzáadása során.", "Errore durante l'aggiunta del servizio di luogo.", "場所サービスの追加中にエラーが発生しました。", "place_service_error", "Ошибка при добавлении услуги места." },
                    { 405, "Chyba při přidávání služby.", "Fehler beim Hinzufügen des Dienstes.", "Error adding service.", "Hiba a szolgáltatás hozzáadása során.", "Errore durante l'aggiunta del servizio.", "サービスの追加中にエラーが発生しました。", "service_error", "Ошибка при добавлении услуги." },
                    { 406, "Chyba při přidávání kupónové služby.", "Fehler beim Hinzufügen des Gutscheindienstes.", "Error adding coupon service.", "Hiba a kupon szolgáltatás hozzáadása során.", "Errore durante l'aggiunta del servizio coupon.", "クーポンサービスの追加中にエラーが発生しました。", "coupon_service_error", "Ошибка при добавлении купонной услуги." },
                    { 407, "Klientská událost úspěšně přidána", "Kundenereignis erfolgreich hinzugefügt", "Client event added successfully", "Ügyfél esemény sikeresen hozzáadva", "Evento cliente aggiunto con successo", "クライアントイベントの追加に成功しました", "client_event_added", "Клиентское событие успешно добавлено" },
                    { 408, "Smlouva je již podepsána.", "Der Vertrag ist bereits unterschrieben.", "The contract is already signed.", "A szerződés már aláírva.", "Il contratto è già firmato.", "契約はすでに署名されています。", "contract_signed", "Контракт уже подписан." },
                    { 409, "Nabídky nalezeny", "Angebote gefunden", "Offers found", "Ajánlatok megtalálva", "Offerte trovate", "オファーが見つかりました", "offers_found", "Предложения найдены" },
                    { 410, "Služba nabídky nebyla nalezena.", "Der Angebotsdienst wurde nicht gefunden.", "The offer service is not found.", "Az ajánlat szolgáltatás nem található.", "Il servizio di offerta non è stato trovato.", "オファーサービスが見つかりません。", "offer_service_not_found", "Услуга предложения не найдена." },
                    { 411, "Událost úspěšně smazána", "Ereignis erfolgreich gelöscht", "Event deleted successfully", "Esemény sikeresen törölve", "Evento eliminato con successo", "イベントの削除に成功しました", "event_deleted", "Событие успешно удалено" },
                    { 412, "Smlouva ještě není podepsána. Použijte API pro odstranění.", "Der Vertrag ist noch nicht unterschrieben. Verwenden Sie die Lösch-API.", "The contract is not signed yet. Use the delete api.", "A szerződés még nincs aláírva. Használja a törlési API-t.", "Il contratto non è ancora firmato. Utilizza l'API di eliminazione.", "契約はまだ署名されていません。削除APIを使用してください。", "contract_not_signed", "Контракт еще не подписан. Используйте API удаления." },
                    { 413, "Recenze již byla přidána.", "Die Bewertung wurde bereits hinzugefügt.", "The review is already added.", "Az értékelés már hozzá lett adva.", "La recensione è già stata aggiunta.", "レビューはすでに追加されています。", "review_already_added", "Отзыв уже добавлен." },
                    { 414, "Hodnocení musí být mezi 1 a 5.", "Bewertung muss zwischen 1 und 5 liegen.", "Rating must be between 1 and 5.", "Az értékelésnek 1 és 5 között kell lennie.", "La valutazione deve essere compresa tra 1 e 5.", "評価は1〜5の間である必要があります。", "rating_range", "Рейтинг должен быть от 1 до 5." },
                    { 415, "Komentář je vyžadován.", "Kommentar ist erforderlich.", "Comment is required.", "Hozzászólás megadása kötelező.", "Il commento è obbligatorio.", "コメントが必要です。", "comment_required", "Требуется комментарий." },
                    { 416, "Komentář musí mít méně než 500 znaků.", "Kommentar muss weniger als 500 Zeichen haben.", "Comment must be less than 500 characters.", "A hozzászólás legfeljebb 500 karakter lehet.", "Il commento deve contenere meno di 500 caratteri.", "コメントは500文字未満である必要があります。", "comment_length", "Комментарий должен содержать менее 500 символов." },
                    { 417, "Nová recenze", "Neue Bewertung", "New Review", "Új értékelés", "Nuova recensione", "新しいレビュー", "new_review", "Новый отзыв" },
                    { 418, "Klient", "Der Kunde", "The client", "Az ügyfél", "Il cliente", "クライアント", "client_review", "Клиент" },
                    { 419, "přidal", "hat eine", "has added a", "hozzáadott egy", "ha aggiunto una", "が追加しました", "added_review", "добавил" },
                    { 420, "hvězdičkovou recenzi pro událost", "Sterne-Bewertung für das Ereignis", "star review for the event", "csillagos értékelést az eseményhez", "recensione a stelle per l'evento", "イベントの星評価", "star_review", "звездный отзыв о событии" },
                    { 421, "řekl:", "sagte:", "said:", "mondta:", "ha detto:", "言いました：", "review_comment", "сказал:" },
                    { 422, "Recenze úspěšně přidána", "Bewertung erfolgreich hinzugefügt", "Review added successfully", "Értékelés sikeresen hozzáadva", "Recensione aggiunta con successo", "レビューの追加に成功しました", "review_added", "Отзыв успешно добавлен" },
                    { 423, "Žádost o zrušení již byla odeslána.", "Die Stornierungsanfrage wurde bereits gesendet.", "The cancel request is already sent.", "A lemondási kérelem már el lett küldve.", "La richiesta di annullamento è già stata inviata.", "キャンセルリクエストはすでに送信されています。", "cancel_request_sent", "Запрос на отмену уже отправлен." },
                    { 424, "Žádost o zrušení již byla odeslána a ještě nevypršela.", "Die Stornierungsanfrage wurde bereits gesendet und ist noch nicht abgelaufen.", "The cancel request is already sent and not expired yet.", "A lemondási kérelem már el lett küldve és még nem járt le.", "La richiesta di annullamento è già stata inviata e non è ancora scaduta.", "キャンセルリクエストはすでに送信されており、まだ期限切れではありません。", "cancel_request_not_expired", "Запрос на отмену уже отправлен и еще не истек." },
                    { 425, "Žádost o zrušení", "Stornierungsanfrage", "Cancel Request", "Lemondási kérelem", "Richiesta di annullamento", "キャンセルリクエスト", "cancel_request", "Запрос на отмену" },
                    { 426, "Klient", "Der Kunde", "The client", "Az ügyfél", "Il cliente", "クライアント", "client_cancel", "Клиент" },
                    { 427, "požádal o zrušení události", "hat beantragt, die Veranstaltung zu stornieren", "has requested to cancel the event", "kérte az esemény lemondását", "ha richiesto di annullare l'evento", "イベントのキャンセルをリクエストしました", "requested_cancel", "запросил отмену события" },
                    { 428, "Žádost o zrušení úspěšně odeslána", "Stornierungsanfrage erfolgreich gesendet", "Cancel request sent successfully", "Lemondási kérelem sikeresen elküldve", "Richiesta di annullamento inviata con successo", "キャンセルリクエストの送信に成功しました", "cancel_request_sent_success", "Запрос на отмену успешно отправлен" },
                    { 429, "Fakturační údaje jsou vyžadovány.", "Rechnungsinformationen sind erforderlich.", "Billing information is required.", "Számlázási információk megadása kötelező.", "Le informazioni di fatturazione sono obbligatorie.", "請求情報が必要です。", "billing_info_required", "Требуется платежная информация." },
                    { 430, "Nejste oprávněni generovat PDF pro tuto událost.", "Sie sind nicht berechtigt, ein PDF für dieses Ereignis zu generieren.", "You are not authorized to generate a PDF for this event.", "Nincs jogosultsága PDF generálására ehhez az eseményhez.", "Non sei autorizzato a generare un PDF per questo evento.", "このイベントのPDFを生成する権限がありません。", "pdf_not_authorized", "Вы не авторизованы для создания PDF для этого события." },
                    { 431, "Událost ještě není zaplacena.", "Die Veranstaltung ist noch nicht bezahlt.", "The event is not paid yet.", "Az esemény még nincs kifizetve.", "L'evento non è ancora stato pagato.", "イベントはまだ支払われていません。", "event_not_paid", "Событие еще не оплачено." },
                    { 432, "Chyba při generování PDF.", "Fehler beim Generieren des PDFs.", "Error while generating PDF.", "Hiba a PDF generálása során.", "Errore durante la generazione del PDF.", "PDFの生成中にエラーが発生しました。", "pdf_error", "Ошибка при создании PDF." },
                    { 433, "E-mail úspěšně odeslán", "E-Mail erfolgreich gesendet", "Email sent successfully", "E-mail sikeresen elküldve", "Email inviata con successo", "メールの送信に成功しました", "email_sent", "Электронное письмо успешно отправлено" },
                    { 434, "Nepodařilo se odeslat zprávu. Zkuste to prosím později.", "Nachricht konnte nicht gesendet werden. Bitte versuchen Sie es später erneut.", "Failed to send message. Please try again later.", "Nem sikerült elküldeni az üzenetet. Kérjük, próbálja újra később.", "Impossibile inviare il messaggio. Riprova più tardi.", "メッセージの送信に失敗しました。後でもう一度お試しください。", "message_failed", "Не удалось отправить сообщение. Пожалуйста, повторите попытку позже." },
                    { 435, "Propojené účty úspěšně načteny.", "Verknüpfte Konten erfolgreich abgerufen.", "Linked accounts retrieved successfully.", "Összekapcsolt fiókok sikeresen lekérve.", "Account collegati recuperati con successo.", "リンクされたアカウントの取得に成功しました。", "linked_accounts_retrieved", "Связанные учетные записи успешно получены." },
                    { 436, "Chyba při odstraňování propojeného účtu Google.", "Fehler beim Entfernen des verknüpften Google-Kontos.", "Error removing linked Google account.", "Hiba az összekapcsolt Google-fiók eltávolítása során.", "Errore durante la rimozione dell'account Google collegato.", "リンクされたGoogleアカウントの削除中にエラーが発生しました。", "google_remove_error", "Ошибка при удалении связанной учетной записи Google." },
                    { 437, "Chyba při odstraňování propojeného účtu Facebook.", "Fehler beim Entfernen des verknüpften Facebook-Kontos.", "Error removing linked Facebook account.", "Hiba az összekapcsolt Facebook-fiók eltávolítása során.", "Errore durante la rimozione dell'account Facebook collegato.", "リンクされたFacebookアカウントの削除中にエラーが発生しました。", "facebook_remove_error", "Ошибка при удалении связанной учетной записи Facebook." },
                    { 438, "Chyba při odstraňování propojeného účtu Microsoft.", "Fehler beim Entfernen des verknüpften Microsoft-Kontos.", "Error removing linked Microsoft account.", "Hiba az összekapcsolt Microsoft-fiók eltávolítása során.", "Errore durante la rimozione dell'account Microsoft collegato.", "リンクされたMicrosoftアカウントの削除中にエラーが発生しました。", "microsoft_remove_error", "Ошибка при удалении связанной учетной записи Microsoft." },
                    { 439, "Propojený účet Google úspěšně odstraněn.", "Verknüpftes Google-Konto erfolgreich entfernt.", "Linked Google account removed successfully.", "Összekapcsolt Google-fiók sikeresen eltávolítva.", "Account Google collegato rimosso con successo.", "リンクされたGoogleアカウントの削除に成功しました。", "google_removed", "Связанная учетная запись Google успешно удалена." },
                    { 440, "Propojený účet Facebook úspěšně odstraněn.", "Verknüpftes Facebook-Konto erfolgreich entfernt.", "Linked Facebook account removed successfully.", "Összekapcsolt Facebook-fiók sikeresen eltávolítva.", "Account Facebook collegato rimosso con successo.", "リンクされたFacebookアカウントの削除に成功しました。", "facebook_removed", "Связанная учетная запись Facebook успешно удалена." },
                    { 441, "Propojený účet Microsoft úspěšně odstraněn.", "Verknüpftes Microsoft-Konto erfolgreich entfernt.", "Linked Microsoft account removed successfully.", "Összekapcsolt Microsoft-fiók sikeresen eltávolítva.", "Account Microsoft collegato rimosso con successo.", "リンクされたMicrosoftアカウントの削除に成功しました。", "microsoft_removed", "Связанная учетная запись Microsoft успешно удалена." },
                    { 442, "Neplatný token", "Ungültiges Token", "Invalid token", "Érvénytelen token", "Token non valido", "無効なトークン", "invalid_token", "Недействительный токен" },
                    { 443, "ID uživatele nenalezeno.", "Benutzer-ID nicht gefunden.", "User ID not found.", "Felhasználó azonosító nem található.", "ID utente non trovato.", "ユーザーIDが見つかりません。", "user_id_not_found", "ID пользователя не найден." },
                    { 444, "Neplatný poskytovatel.", "Ungültiger Anbieter.", "Invalid provider.", "Érvénytelen szolgáltató.", "Provider non valido.", "無効なプロバイダー。", "invalid_provider", "Недействительный провайдер." },
                    { 445, "Účet Google již propojen.", "Google-Konto bereits verknüpft.", "Google account already linked.", "Google-fiók már összekapcsolva.", "Account Google già collegato.", "Googleアカウントはすでにリンクされています。", "google_already_linked", "Учетная запись Google уже связана." },
                    { 446, "Účet Facebook již propojen.", "Facebook-Konto bereits verknüpft.", "Facebook account already linked.", "Facebook-fiók már összekapcsolva.", "Account Facebook già collegato.", "Facebookアカウントはすでにリンクされています。", "facebook_already_linked", "Учетная запись Facebook уже связана." },
                    { 447, "Účet Microsoft již propojen.", "Microsoft-Konto bereits verknüpft.", "Microsoft account already linked.", "Microsoft-fiók már összekapcsolva.", "Account Microsoft già collegato.", "Microsoftアカウントはすでにリンクされています。", "microsoft_already_linked", "Учетная запись Microsoft уже связана." },
                    { 448, "Chyba při načítání propojeného účtu Google.", "Fehler beim Abrufen des verknüpften Google-Kontos.", "Error retrieving linked Google account.", "Hiba az összekapcsolt Google-fiók lekérése során.", "Errore durante il recupero dell'account Google collegato.", "リンクされたGoogleアカウントの取得中にエラーが発生しました。", "google_retrieve_error", "Ошибка при получении связанной учетной записи Google." },
                    { 449, "Chyba při načítání propojeného účtu Facebook.", "Fehler beim Abrufen des verknüpften Facebook-Kontos.", "Error retrieving linked Facebook account.", "Hiba az összekapcsolt Facebook-fiók lekérése során.", "Errore durante il recupero dell'account Facebook collegato.", "リンクされたFacebookアカウントの取得中にエラーが発生しました。", "facebook_retrieve_error", "Ошибка при получении связанной учетной записи Facebook." },
                    { 450, "Chyba při načítání propojeného účtu Microsoft.", "Fehler beim Abrufen des verknüpften Microsoft-Kontos.", "Error retrieving linked Microsoft account.", "Hiba az összekapcsolt Microsoft-fiók lekérése során.", "Errore durante il recupero dell'account Microsoft collegato.", "リンクされたMicrosoftアカウントの取得中にエラーが発生しました。", "microsoft_retrieve_error", "Ошибка при получении связанной учетной записи Microsoft." },
                    { 451, "Tento účet Google je již propojen s jiným uživatelem.", "Dieses Google-Konto ist bereits mit einem anderen Benutzer verknüpft.", "This Google account is already linked to another user.", "Ez a Google-fiók már egy másik felhasználóhoz van kapcsolva.", "Questo account Google è già collegato a un altro utente.", "このGoogleアカウントはすでに別のユーザーにリンクされています。", "google_linked_another", "Эта учетная запись Google уже связана с другим пользователем." },
                    { 452, "Tento účet Facebook je již propojen s jiným uživatelem.", "Dieses Facebook-Konto ist bereits mit einem anderen Benutzer verknüpft.", "This Facebook account is already linked to another user.", "Ez a Facebook-fiók már egy másik felhasználóhoz van kapcsolva.", "Questo account Facebook è già collegato a un altro utente.", "このFacebookアカウントはすでに別のユーザーにリンクされています。", "facebook_linked_another", "Эта учетная запись Facebook уже связана с другим пользователем." },
                    { 453, "Tento účet Microsoft je již propojen s jiným uživatelem.", "Dieses Microsoft-Konto ist bereits mit einem anderen Benutzer verknüpft.", "This Microsoft account is already linked to another user.", "Ez a Microsoft-fiók már egy másik felhasználóhoz van kapcsolva.", "Questo account Microsoft è già collegato a un altro utente.", "このMicrosoftアカウントはすでに別のユーザーにリンクされています。", "microsoft_linked_another", "Эта учетная запись Microsoft уже связана с другим пользователем." },
                    { 454, "Chyba při propojování účtu Google.", "Fehler beim Verknüpfen des Google-Kontos.", "Error linking Google account.", "Hiba a Google-fiók összekapcsolása során.", "Errore durante il collegamento dell'account Google.", "Googleアカウントのリンク中にエラーが発生しました。", "google_link_error", "Ошибка при связывании учетной записи Google." },
                    { 455, "Chyba při propojování účtu Facebook.", "Fehler beim Verknüpfen des Facebook-Kontos.", "Error linking Facebook account.", "Hiba a Facebook-fiók összekapcsolása során.", "Errore durante il collegamento dell'account Facebook.", "Facebookアカウントのリンク中にエラーが発生しました。", "facebook_link_error", "Ошибка при связывании учетной записи Facebook." },
                    { 456, "Chyba při propojování účtu Microsoft.", "Fehler beim Verknüpfen des Microsoft-Kontos.", "Error linking Microsoft account.", "Hiba a Microsoft-fiók összekapcsolása során.", "Errore durante il collegamento dell'account Microsoft.", "Microsoftアカウントのリンク中にエラーが発生しました。", "microsoft_link_error", "Ошибка при связывании учетной записи Microsoft." },
                    { 457, "Účet Google úspěšně propojen.", "Google-Konto erfolgreich verknüpft.", "Google account linked successfully.", "Google-fiók sikeresen összekapcsolva.", "Account Google collegato con successo.", "Googleアカウントのリンクに成功しました。", "google_linked", "Учетная запись Google успешно связана." },
                    { 458, "Účet Facebook úspěšně propojen.", "Facebook-Konto erfolgreich verknüpft.", "Facebook account linked successfully.", "Facebook-fiók sikeresen összekapcsolva.", "Account Facebook collegato con successo.", "Facebookアカウントのリンクに成功しました。", "facebook_linked", "Учетная запись Facebook успешно связана." },
                    { 459, "Účet Microsoft úspěšně propojen.", "Microsoft-Konto erfolgreich verknüpft.", "Microsoft account linked successfully.", "Microsoft-fiók sikeresen összekapcsolva.", "Account Microsoft collegato con successo.", "Microsoftアカウントのリンクに成功しました。", "microsoft_linked", "Учетная запись Microsoft успешно связана." },
                    { 460, "Data profilu organizátora", "Organisatorprofildaten", "Organizer profile data", "Szervező profil adatok", "Dati del profilo dell'organizzatore", "主催者プロフィールデータ", "organizer_profile_data", "Данные профиля организатора" },
                    { 461, "Uživatel není organizátor.", "Der Benutzer ist kein Organisator.", "The user is not an organizer.", "A felhasználó nem szervező.", "L'utente non è un organizzatore.", "ユーザーは主催者ではありません。", "not_organizer", "Пользователь не является организатором." },
                    { 462, "Organizátor nebyl nalezen.", "Der Organisator wurde nicht gefunden.", "The organizer was not found.", "A szervező nem található.", "L'organizzatore non è stato trovato.", "主催者が見つかりませんでした。", "organizer_not_found", "Организатор не найден." },
                    { 463, "Neplatná data typu události. Vyplňte prosím všechna povinná pole.", "Ungültige Ereignistypdaten. Bitte geben Sie alle erforderlichen Felder an.", "Invalid event type data. Please provide all required fields.", "Érvénytelen eseménytípus adatok. Kérjük, adja meg az összes kötelező mezőt.", "Dati del tipo di evento non validi. Fornisci tutti i campi richiesti.", "無効なイベントタイプデータ。必須フィールドをすべて入力してください。", "invalid_event_type_fields", "Недействительные данные типа события. Пожалуйста, укажите все необходимые поля." },
                    { 464, "Neplatná data typu události. Typ události musí být mezi 3 a 50 znaky.", "Ungültige Ereignistypdaten. Der Ereignistyp muss zwischen 3 und 50 Zeichen lang sein.", "Invalid event type data. The event type must be between 3 and 50 characters.", "Érvénytelen eseménytípus adatok. Az eseménytípusnak 3 és 50 karakter között kell lennie.", "Dati del tipo di evento non validi. Il tipo di evento deve essere compreso tra 3 e 50 caratteri.", "無効なイベントタイプデータ。イベントタイプは3〜50文字の間である必要があります。", "invalid_event_type_length", "Недействительные данные типа события. Тип события должен содержать от 3 до 50 символов." },
                    { 465, "Neplatná data typu události. Typ události musí obsahovat alespoň jedno písmeno.", "Ungültige Ereignistypdaten. Der Ereignistyp muss mindestens einen Buchstaben enthalten.", "Invalid event type data. The event type must contain at least one letter.", "Érvénytelen eseménytípus adatok. Az eseménytípusnak tartalmaznia kell legalább egy betűt.", "Dati del tipo di evento non validi. Il tipo di evento deve contenere almeno una lettera.", "無効なイベントタイプデータ。イベントタイプには少なくとも1つの文字が含まれている必要があります。", "invalid_event_type_content", "Недействительные данные типа события. Тип события должен содержать хотя бы одну букву." },
                    { 466, "Profil organizátora úspěšně aktualizován", "Organisatorprofil erfolgreich aktualisiert", "Organizer profile updated successfully", "Szervező profil sikeresen frissítve", "Profilo dell'organizzatore aggiornato con successo", "主催者プロフィールの更新に成功しました", "organizer_profile_updated", "Профиль организатора успешно обновлен" },
                    { 467, "Organizátor má události s neplatným stavem smlouvy. Zkontrolujte databázi.", "Der Organisator hat Ereignisse mit ungültigem Vertragsstatus. Überprüfen Sie die Datenbank.", "The organizer has events with invalid contract status. Check database.", "A szervezőnek érvénytelen szerződési állapotú eseményei vannak. Ellenőrizze az adatbázist.", "L'organizzatore ha eventi con stato del contratto non valido. Controlla il database.", "主催者には無効な契約ステータスのイベントがあります。データベースを確認してください。", "invalid_contract_status", "У организатора есть события с недействительным статусом контракта. Проверьте базу данных." },
                    { 468, "Data událostí organizátora", "Organisatorereignisdaten", "Organizer events data", "Szervező események adatai", "Dati degli eventi dell'organizzatore", "主催者イベントデータ", "organizer_events_data", "Данные о событиях организатора" },
                    { 469, "Událost nebyla nalezena.", "Die Veranstaltung wurde nicht gefunden.", "The event was not found.", "Az esemény nem található.", "L'evento non è stato trovato.", "イベントが見つかりませんでした。", "event_not_found", "Событие не найдено." },
                    { 470, "Událost je již zaplacena.", "Die Veranstaltung ist bereits bezahlt.", "The event is already paid.", "Az esemény már ki van fizetve.", "L'evento è già pagato.", "イベントはすでに支払われています。", "event_already_paid", "Событие уже оплачено." },
                    { 471, "Událost zaplacena", "Veranstaltung bezahlt", "Event paid", "Esemény kifizetve", "Evento pagato", "イベント支払済み", "event_paid", "Событие оплачено" },
                    { 472, "Událost", "Die Veranstaltung", "The event", "Az esemény", "L'evento", "イベント", "event_paid_message", "Событие" },
                    { 473, "byla zaplacena organizátorem", "wurde vom Organisator bezahlt", "has been paid by the organizer", "ki lett fizetve a szervező által", "è stato pagato dall'organizzatore", "は主催者によって支払われました", "paid_by_organizer", "было оплачено организатором" },
                    { 474, "Fakturu si můžete stáhnout z webových stránek EventMaster.", "Sie können die Rechnung von der EventMaster-Website herunterladen.", "You can download the invoice from the EventMaster website.", "A számlát letöltheti az EventMaster weboldaláról.", "Puoi scaricare la fattura dal sito web EventMaster.", "EventMasterウェブサイトから請求書をダウンロードできます。", "invoice_download", "Вы можете скачать счет с сайта EventMaster." },
                    { 475, "Stav události nebyl nalezen.", "Der Ereigniszustand wurde nicht gefunden.", "The eventstate was not found.", "Az esemény állapot nem található.", "Lo stato dell'evento non è stato trovato.", "イベント状態が見つかりませんでした。", "eventstate_not_found", "Состояние события не найдено." },
                    { 476, "Stav události úspěšně změněn", "Ereigniszustand erfolgreich geändert", "Event state changed successfully", "Esemény állapot sikeresen megváltoztatva", "Stato dell'evento cambiato con successo", "イベント状態の変更に成功しました", "event_state_changed", "Состояние события успешно изменено" },
                    { 477, "Událost zrušena", "Veranstaltung storniert", "Event canceled", "Esemény lemondva", "Evento annullato", "イベントがキャンセルされました", "event_canceled", "Событие отменено" },
                    { 478, "Vaše žádost o zrušení události", "Ihre Stornierungsanfrage für die Veranstaltung", "Your cancel request for the event", "Az Ön lemondási kérelme az eseményre", "La tua richiesta di annullamento per l'evento", "イベントのキャンセルリクエスト", "cancel_request_accepted", "Ваш запрос на отмену события" },
                    { 479, "byla přijata organizátorem", "wurde vom Organisator akzeptiert", "has been accepted by the organizer", "elfogadásra került a szervező által", "è stata accettata dall'organizzatore", "は主催者によって承認されました", "accepted_by_organizer", "был принят организатором" },
                    { 480, "Podrobnosti můžete zkontrolovat na webových stránkách EventMaster.", "Sie können die Details auf der EventMaster-Website überprüfen.", "You can check the details from the EventMaster website.", "A részleteket megtekintheti az EventMaster weboldalán.", "Puoi controllare i dettagli dal sito web EventMaster.", "EventMasterウェブサイトで詳細を確認できます。", "check_event_details", "Вы можете проверить детали на сайте EventMaster." },
                    { 481, "Událost úspěšně zrušena", "Veranstaltung erfolgreich storniert", "Event canceled successfully", "Esemény sikeresen lemondva", "Evento annullato con successo", "イベントのキャンセルに成功しました", "event_canceled_success", "Событие успешно отменено" },
                    { 482, "Zrušení události odmítnuto", "Ereignisstornierung abgelehnt", "Event cancel declined", "Esemény lemondása elutasítva", "Annullamento evento rifiutato", "イベントキャンセルが拒否されました", "event_cancel_declined", "Отмена события отклонена" },
                    { 483, "Vaše žádost o zrušení události", "Ihre Stornierungsanfrage für die Veranstaltung", "Your cancel request for the event", "Az Ön lemondási kérelme az eseményre", "La tua richiesta di annullamento per l'evento", "イベントのキャンセルリクエスト", "cancel_request_declined", "Ваш запрос на отмену события" },
                    { 484, "byla odmítnuta organizátorem", "wurde vom Organisator abgelehnt", "has been declined by the organizer", "elutasításra került a szervező által", "è stata rifiutata dall'organizzatore", "は主催者によって拒否されました", "declined_by_organizer", "был отклонен организатором" },
                    { 485, "Později budete moci požádat znovu. Podrobnosti můžete zkontrolovat na webových stránkách EventMaster.", "Sie können später erneut anfragen. Sie können die Details auf der EventMaster-Website überprüfen.", "You will be able to request again later. You can check the details from the EventMaster website.", "Később újra kérelmezheti. A részleteket megtekintheti az EventMaster weboldalán.", "Potrai richiedere di nuovo più tardi. Puoi controllare i dettagli dal sito web EventMaster.", "後で再度リクエストできるようになります。EventMasterウェブサイトで詳細を確認できます。", "request_again_later", "Вы сможете запросить снова позже. Вы можете проверить детали на сайте EventMaster." },
                    { 486, "Zrušení události úspěšně odmítnuto", "Ereignisstornierung erfolgreich abgelehnt", "Event cancel declined successfully", "Esemény lemondás elutasítása sikeres", "Annullamento evento rifiutato con successo", "イベントキャンセルの拒否に成功しました", "event_cancel_declined_success", "Отмена события успешно отклонена" },
                    { 487, "Místo nebylo nalezeno.", "Der Ort wurde nicht gefunden.", "The location was not found.", "A helyszín nem található.", "La posizione non è stata trovata.", "場所が見つかりませんでした。", "location_not_found", "Местоположение не найдено." },
                    { 488, "Datum a místo události úspěšně aktualizovány", "Ereignisdatum und -ort erfolgreich aktualisiert", "Event date and location updated successfully", "Esemény dátum és helyszín sikeresen frissítve", "Data e posizione dell'evento aggiornate con successo", "イベントの日付と場所の更新に成功しました", "event_date_location_updated", "Дата и место события успешно обновлены" },
                    { 489, "Neplatná data o poloze. Vyplňte prosím všechna povinná pole.", "Ungültige Ortsdaten. Bitte geben Sie alle erforderlichen Felder an.", "Invalid location data. Please provide all required fields.", "Érvénytelen helyszín adatok. Kérjük, adja meg az összes kötelező mezőt.", "Dati sulla posizione non validi. Fornisci tutti i campi richiesti.", "無効な場所データ。必須フィールドをすべて入力してください。", "invalid_location_data", "Недействительные данные о местоположении. Пожалуйста, укажите все необходимые поля." },
                    { 490, "Místo úspěšně přidáno", "Ort erfolgreich hinzugefügt", "Location added successfully", "Helyszín sikeresen hozzáadva", "Posizione aggiunta con successo", "場所の追加に成功しました", "location_added", "Местоположение успешно добавлено" },
                    { 491, "Neplatná data nabídky. Zadejte alespoň jeden údaj o službě.", "Ungültige Angebotsdaten. Bitte geben Sie mindestens einen Dienstdatensatz an.", "Invalid offer data. Please provide at least one service data.", "Érvénytelen ajánlat adatok. Kérjük, adjon meg legalább egy szolgáltatás adatot.", "Dati dell'offerta non validi. Fornisci almeno un dato di servizio.", "無効なオファーデータ。少なくとも1つのサービスデータを提供してください。", "invalid_offer_data_service", "Недействительные данные предложения. Пожалуйста, укажите хотя бы одни данные услуги." },
                    { 492, "Neplatná data nabídky. Data služby musí být jedinečná.", "Ungültige Angebotsdaten. Die Dienstdaten müssen eindeutig sein.", "Invalid offer data. The service data must be unique.", "Érvénytelen ajánlat adatok. A szolgáltatás adatoknak egyedinek kell lenniük.", "Dati dell'offerta non validi. I dati del servizio devono essere unici.", "無効なオファーデータ。サービスデータは一意である必要があります。", "invalid_offer_data_unique", "Недействительные данные предложения. Данные услуги должны быть уникальными." },
                    { 493, "Neplatná data nabídky. Cena musí být větší nebo rovna nule.", "Ungültige Angebotsdaten. Der Preis muss größer oder gleich Null sein.", "Invalid offer data. The price must be greater than or equal to zero.", "Érvénytelen ajánlat adatok. Az árnak nagyobbnak vagy egyenlőnek kell lennie nullával.", "Dati dell'offerta non validi. Il prezzo deve essere maggiore o uguale a zero.", "無効なオファーデータ。価格はゼロ以上である必要があります。", "invalid_offer_data_price", "Недействительные данные предложения. Цена должна быть больше или равна нулю." },
                    { 494, "Nalezena duplicitní data dárků. Zadejte prosím jedinečná data dárků.", "Doppelte Geschenkdaten gefunden. Bitte geben Sie eindeutige Geschenkdaten an.", "Duplicate gift data found. Please provide unique gift data.", "Ismétlődő ajándék adatok találhatók. Kérjük, adjon meg egyedi ajándék adatokat.", "Trovati dati regalo duplicati. Fornisci dati regalo unici.", "重複したギフトデータが見つかりました。一意のギフトデータを提供してください。", "duplicate_gift_data", "Найдены дублированные данные подарка. Пожалуйста, укажите уникальные данные подарка." },
                    { 495, "Neplatná data nabídky. Datum musí být větší nebo rovno aktuálnímu datu.", "Ungültige Angebotsdaten. Das Datum muss größer oder gleich dem aktuellen Datum sein.", "Invalid offer data. The date must be greater than or equal to the current date.", "Érvénytelen ajánlat adatok. A dátumnak nagyobbnak vagy egyenlőnek kell lennie az aktuális dátummal.", "Dati dell'offerta non validi. La data deve essere maggiore o uguale alla data corrente.", "無効なオファーデータ。日付は現在の日付以上である必要があります。", "invalid_offer_data_date", "Недействительные данные предложения. Дата должна быть больше или равна текущей дате." },
                    { 496, "Nabídka přidána", "Angebot hinzugefügt", "Offer added", "Ajánlat hozzáadva", "Offerta aggiunta", "オファーが追加されました", "offer_added", "Предложение добавлено" },
                    { 497, "Nabídka na akci", "Das Angebot für die Veranstaltung", "The offer for the event", "Az ajánlat az eseményhez", "L'offerta per l'evento", "イベントのオファー", "offer_added_for_event", "Предложение для события" },
                    { 498, "byla přidána", "wurde hinzugefügt von", "has been added by", "hozzá lett adva általa:", "è stata aggiunta da", "が追加されました：", "added_by", "было добавлено" },
                    { 499, "Další podrobnosti naleznete ve svém účtu.", "Bitte überprüfen Sie Ihr Konto für weitere Details.", "Please check your account for more details.", "Kérjük, ellenőrizze fiókját a további részletekért.", "Controlla il tuo account per maggiori dettagli.", "詳細については、アカウントを確認してください。", "check_account_details", "Пожалуйста, проверьте свой аккаунт для получения дополнительных сведений." },
                    { 500, "Nabídka úspěšně přidána", "Angebot erfolgreich hinzugefügt", "Offer added successfully", "Ajánlat sikeresen hozzáadva", "Offerta aggiunta con successo", "オファーの追加に成功しました", "offer_added_success", "Предложение успешно добавлено" },
                    { 501, "Nabídka úspěšně smazána", "Angebot erfolgreich gelöscht", "Offer deleted successfully", "Ajánlat sikeresen törölve", "Offerta eliminata con successo", "オファーの削除に成功しました", "offer_deleted", "Предложение успешно удалено" },
                    { 502, "Neplatná data souboru. Zadejte soubor.", "Ungültige Dateidaten. Bitte geben Sie eine Datei an.", "Invalid file data. Please provide a file.", "Érvénytelen fájl adatok. Kérjük, adjon meg egy fájlt.", "Dati file non validi. Fornisci un file.", "無効なファイルデータ。ファイルを提供してください。", "invalid_file_data", "Недействительные данные файла. Пожалуйста, укажите файл." },
                    { 503, "Neplatná data souboru. Velikost souboru musí být menší než 10 MB.", "Ungültige Dateidaten. Die Dateigröße muss kleiner als 10 MB sein.", "Invalid file data. The file size must be less than 10MB.", "Érvénytelen fájl adatok. A fájl méretének kisebbnek kell lennie 10 MB-nál.", "Dati file non validi. La dimensione del file deve essere inferiore a 10 MB.", "無効なファイルデータ。ファイルサイズは10MB未満である必要があります。", "invalid_file_size", "Недействительные данные файла. Размер файла должен быть менее 10 МБ." },
                    { 504, "Neplatná data souboru. Soubor musí být PDF.", "Ungültige Dateidaten. Die Datei muss ein PDF sein.", "Invalid file data. The file must be a PDF.", "Érvénytelen fájl adatok. A fájlnak PDF-nek kell lennie.", "Dati file non validi. Il file deve essere un PDF.", "無効なファイルデータ。ファイルはPDFである必要があります。", "invalid_file_type", "Недействительные данные файла. Файл должен быть в формате PDF." },
                    { 505, "Neplatná data souboru. Soubor musí mít příponu PDF.", "Ungültige Dateidaten. Die Datei muss eine PDF-Erweiterung haben.", "Invalid file data. The file must have a PDF extension.", "Érvénytelen fájl adatok. A fájlnak PDF kiterjesztéssel kell rendelkeznie.", "Dati file non validi. Il file deve avere un'estensione PDF.", "無効なファイルデータ。ファイルにはPDF拡張子が必要です。", "invalid_file_extension", "Недействительные данные файла. Файл должен иметь расширение PDF." },
                    { 506, "Neplatná data souboru. Soubor již existuje.", "Ungültige Dateidaten. Die Datei existiert bereits.", "Invalid file data. The file already exists.", "Érvénytelen fájl adatok. A fájl már létezik.", "Dati file non validi. Il file esiste già.", "無効なファイルデータ。ファイルはすでに存在します。", "invalid_file_exists", "Недействительные данные файла. Файл уже существует." },
                    { 507, "Neplatná data souboru. Soubor se nepodařilo nahrát.", "Ungültige Dateidaten. Die Datei konnte nicht hochgeladen werden.", "Invalid file data. The file could not be uploaded.", "Érvénytelen fájl adatok. A fájlt nem sikerült feltölteni.", "Dati file non validi. Impossibile caricare il file.", "無効なファイルデータ。ファイルをアップロードできませんでした。", "invalid_file_upload", "Недействительные данные файла. Не удалось загрузить файл." },
                    { 508, "PDF faktury úspěšně nahráno", "Rechnungs-PDF erfolgreich hochgeladen", "Invoice PDF uploaded successfully", "Számla PDF sikeresen feltöltve", "PDF della fattura caricato con successo", "請求書PDFのアップロードに成功しました", "invoice_pdf_uploaded", "PDF-файл счета успешно загружен" },
                    { 509, "PDF faktury nebylo nalezeno. Nejprve nahrajte PDF faktury.", "Das Rechnungs-PDF wurde nicht gefunden. Laden Sie zuerst das Rechnungs-PDF hoch.", "The invoice PDF was not found. Upload the invoice PDF first.", "A számla PDF nem található. Először töltse fel a számla PDF-et.", "Il PDF della fattura non è stato trovato. Carica prima il PDF della fattura.", "請求書PDFが見つかりませんでした。まず請求書PDFをアップロードしてください。", "invoice_pdf_not_found", "PDF-файл счета не найден. Сначала загрузите PDF-файл счета." },
                    { 510, "Organizátoři úspěšně načteni", "Organisatoren erfolgreich abgerufen", "Organizers successfully retrieved", "Szervezők sikeresen lekérve", "Organizzatori recuperati con successo", "主催者の取得に成功しました", "organizers_retrieved", "Организаторы успешно получены" },
                    { 511, "Organizátor nemá avatar.", "Der Organisator hat keinen Avatar.", "The organizer has no avatar.", "A szervezőnek nincs profilképe.", "L'organizzatore non ha un avatar.", "主催者はアバターを持っていません。", "organizer_no_avatar", "У организатора нет аватара." },
                    { 512, "Avatar organizátora nebyl nalezen.", "Das Avatar des Organisators wurde nicht gefunden.", "The organizer's avatar was not found.", "A szervező profilképe nem található.", "L'avatar dell'organizzatore non è stato trovato.", "主催者のアバターが見つかりませんでした。", "organizer_avatar_not_found", "Аватар организатора не найден." },
                    { 513, "Neplatný ověřovací kód", "Ungültiger Bestätigungscode", "Invalid verification code", "Érvénytelen ellenőrző kód", "Codice di verifica non valido", "無効な確認コード", "invalid_verification_code_2fa", "Недействительный проверочный код" },
                    { 514, "Nepodařilo se vygenerovat kódy pro obnovení", "Fehler beim Generieren von Wiederherstellungscodes", "Failed to generate recovery codes", "Nem sikerült a helyreállítási kódok generálása", "Impossibile generare i codici di recupero", "リカバリーコードの生成に失敗しました", "recovery_codes_generation_failed", "Не удалось сгенерировать коды восстановления" },
                    { 515, "Dvoufaktorová autentizace není pro tohoto uživatele povolena", "Die Zwei-Faktor-Authentifizierung ist für diesen Benutzer nicht aktiviert", "Two-factor authentication is not enabled for this user", "A kétfaktoros hitelesítés nincs engedélyezve ennél a felhasználónál", "L'autenticazione a due fattori non è abilitata per questo utente", "このユーザーには二要素認証が有効になっていません", "2fa_not_enabled", "Двухфакторная аутентификация не включена для этого пользователя" },
                    { 516, "Heslo je vyžadováno", "Passwort ist erforderlich", "Password is required", "Jelszó megadása kötelező", "La password è obbligatoria", "パスワードが必要です", "password_required", "Требуется пароль" },
                    { 517, "Dvoufaktorová autentizace byla vypnuta", "Die Zwei-Faktor-Authentifizierung wurde deaktiviert", "Two-factor authentication has been disabled", "A kétfaktoros hitelesítés kikapcsolva", "L'autenticazione a due fattori è stata disabilitata", "二要素認証が無効になりました", "2fa_disabled", "Двухфакторная аутентификация отключена" },
                    { 518, "Uživatel nemá žádná data 2FA.", "Benutzer hat keine 2FA-Daten.", "User has no 2FA data.", "A felhasználónak nincs 2FA adata.", "L'utente non ha dati 2FA.", "ユーザーには2FAデータがありません。", "no_2fa_data", "У пользователя нет данных 2FA." },
                    { 519, "Data uživatelského profilu", "Benutzerprofildaten", "User profile data", "Felhasználói profil adatok", "Dati del profilo utente", "ユーザープロフィールデータ", "user_profile_data", "Данные профиля пользователя" },
                    { 520, "Nebyl nahrán žádný soubor.", "Es wurde keine Datei hochgeladen.", "No file was uploaded.", "Nem történt fájl feltöltés.", "Nessun file è stato caricato.", "ファイルがアップロードされませんでした。", "no_file_uploaded", "Файл не был загружен." },
                    { 521, "Neplatný typ souboru. Povoleny jsou pouze soubory JPG, JPEG a PNG.", "Ungültiger Dateityp. Nur JPG-, JPEG- und PNG-Dateien sind erlaubt.", "Invalid file type. Only JPG, JPEG and PNG files are allowed.", "Érvénytelen fájl típus. Csak JPG, JPEG és PNG fájlok engedélyezettek.", "Tipo di file non valido. Sono consentiti solo file JPG, JPEG e PNG.", "無効なファイルタイプ。JPG、JPEG、PNGファイルのみが許可されています。", "invalid_file_type_image", "Недопустимый тип файла. Разрешены только файлы JPG, JPEG и PNG." },
                    { 522, "Velikost souboru je příliš velká! Maximální velikost souboru je 2 MB.", "Die Dateigröße ist zu groß! Die maximale Dateigröße beträgt 2 MB.", "File size is too large! Maximum file size is 2MB.", "A fájl mérete túl nagy! A maximális fájlméret 2MB.", "La dimensione del file è troppo grande! La dimensione massima del file è di 2 MB.", "ファイルサイズが大きすぎます！最大ファイルサイズは2MBです。", "file_too_large", "Размер файла слишком большой! Максимальный размер файла - 2 МБ." },
                    { 523, "Rozměry obrázku jsou příliš velké! Maximální rozměry jsou 512x512 pixelů.", "Die Bildabmessungen sind zu groß! Die maximalen Abmessungen betragen 512x512 Pixel.", "Image dimensions are too large! Maximum dimensions are 512x512 pixels.", "A kép méretei túl nagyok! A maximális méretek 512x512 pixel.", "Le dimensioni dell'immagine sono troppo grandi! Le dimensioni massime sono 512x512 pixel.", "画像サイズが大きすぎます！最大サイズは512x512ピクセルです。", "image_too_large", "Размеры изображения слишком большие! Максимальные размеры - 512x512 пикселей." },
                    { 524, "Chyba při zpracování obrázku.", "Fehler bei der Bildverarbeitung.", "Error while processing image.", "Hiba a kép feldolgozása során.", "Errore durante l'elaborazione dell'immagine.", "画像処理中にエラーが発生しました。", "image_processing_error", "Ошибка при обработке изображения." },
                    { 525, "Chyba při aktualizaci avataru uživatele.", "Fehler beim Aktualisieren des Benutzeravatars.", "Error while updating user avatar.", "Hiba a felhasználói profilkép frissítése során.", "Errore durante l'aggiornamento dell'avatar dell'utente.", "ユーザーアバターの更新中にエラーが発生しました。", "avatar_update_error", "Ошибка при обновлении аватара пользователя." },
                    { 526, "Všechna pole musí obsahovat platnou hodnotu.", "Alle Felder müssen einen gültigen Wert enthalten.", "All fields must contain a valid value.", "Minden mezőnek érvényes értéket kell tartalmaznia.", "Tutti i campi devono contenere un valore valido.", "すべてのフィールドには有効な値が含まれている必要があります。", "valid_values_required", "Все поля должны содержать допустимое значение." },
                    { 527, "Staré heslo a nové heslo nemohou být stejné.", "Altes Passwort und neues Passwort dürfen nicht gleich sein.", "Old password and new password cannot be the same.", "A régi jelszó és az új jelszó nem lehet ugyanaz.", "La vecchia password e la nuova password non possono essere uguali.", "古いパスワードと新しいパスワードは同じにできません。", "passwords_cannot_match", "Старый пароль и новый пароль не могут совпадать." },
                    { 528, "Heslo musí mít délku mezi 6 a 20 znaky.", "Das Passwort muss zwischen 6 und 20 Zeichen lang sein.", "Password must be between 6 and 20 characters long.", "A jelszónak 6 és 20 karakter között kell lennie.", "La password deve essere compresa tra 6 e 20 caratteri.", "パスワードは6〜20文字である必要があります。", "password_length", "Пароль должен содержать от 6 до 20 символов." },
                    { 529, "Neplatné staré heslo", "Ungültiges altes Passwort", "Invalid old password", "Érvénytelen régi jelszó", "Vecchia password non valida", "古いパスワードが無効です", "invalid_old_password", "Неверный старый пароль" },
                    { 530, "Heslo úspěšně aktualizováno", "Passwort erfolgreich aktualisiert", "Password updated successfully", "Jelszó sikeresen frissítve", "Password aggiornata con successo", "パスワードが正常に更新されました", "password_update_success", "Пароль успешно обновлен" },
                    { 531, "Aktualizace hesla se nezdařila", "Passwortaktualisierung fehlgeschlagen", "Password update failed", "Jelszó frissítése sikertelen", "Aggiornamento password fallito", "パスワードの更新に失敗しました", "password_update_failed", "Не удалось обновить пароль" },
                    { 532, "Máte aktivní události. Zrušte je před smazáním profilu.", "Sie haben aktive Ereignisse. Bitte stornieren Sie diese, bevor Sie Ihr Profil löschen.", "You have active events. Please cancel them before deleting your profile.", "Vannak aktív eseményei. Kérjük, mondja le őket a profil törlése előtt.", "Hai eventi attivi. Annullali prima di eliminare il tuo profilo.", "アクティブなイベントがあります。プロフィールを削除する前にキャンセルしてください。", "active_events", "У вас есть активные события. Пожалуйста, отмените их перед удалением своего профиля." },
                    { 533, "Uživatelský profil úspěšně smazán", "Benutzerprofil erfolgreich gelöscht", "User profile deleted successfully", "Felhasználói profil sikeresen törölve", "Profilo utente eliminato con successo", "ユーザープロフィールが正常に削除されました", "user_profile_deleted", "Профиль пользователя успешно удален" },
                    { 534, "Typy událostí úspěšně načteny", "Ereignistypen erfolgreich abgerufen", "Event types successfully retrieved", "Eseménytípusok sikeresen lekérve", "Tipi di evento recuperati con successo", "イベントタイプの取得に成功しました", "event_types_retrieved", "Типы событий успешно получены" },
                    { 535, "Nebyly nalezeny žádné typy událostí.", "Keine Ereignistypen gefunden.", "No event types found.", "Nem találhatók eseménytípusok.", "Nessun tipo di evento trovato.", "イベントタイプが見つかりません。", "no_event_types", "Типы событий не найдены." },
                    { 536, "Místa úspěšně načtena", "Orte erfolgreich abgerufen", "Locations successfully retrieved", "Helyszínek sikeresen lekérve", "Posizioni recuperate con successo", "場所の取得に成功しました", "locations_retrieved", "Местоположения успешно получены" },
                    { 537, "Žádná místa nebyla nalezena.", "Keine Standorte gefunden.", "No locations found.", "Nem találhatók helyszínek.", "Nessuna posizione trovata.", "場所が見つかりません。", "no_locations", "Местоположения не найдены." },
                    { 538, "Došlo k neočekávané chybě!", "Ein unerwarteter Fehler ist aufgetreten!", "An unexpected error occurred!", "Váratlan hiba történt!", "Si è verificato un errore imprevisto!", "予期しないエラーが発生しました！", "unexpected_error", "Произошла непредвиденная ошибка!" },
                    { 539, "Přihlášení úspěšné!", "Erfolgreich angemeldet!", "Logged in successfully!", "Sikeres bejelentkezés!", "Accesso effettuato con successo!", "ログインに成功しました！", "login_success_exclamation", "Вход выполнен успешно!" },
                    { 540, "Uživatelské jméno je již obsazeno.", "Benutzername ist bereits vergeben.", "Username is already taken.", "A felhasználónév már foglalt.", "Il nome utente è già stato preso.", "ユーザー名はすでに使用されています。", "username_taken", "Имя пользователя уже занято." },
                    { 541, "Nabídka nebyla nalezena.", "Das Angebot wurde nicht gefunden.", "The offer was not found.", "Az ajánlat nem található.", "L'offerta non è stata trovata.", "オファーが見つかりませんでした。", "offer_not_found", "Предложение не найдено." },
                    { 542, "Nabídka úspěšně přijata", "Angebot erfolgreich angenommen", "Offer accepted successfully", "Ajánlat sikeresen elfogadva", "Offerta accettata con successo", "オファーの受け入れに成功しました", "offer_accepted_success", "Предложение успешно принято" },
                    { 543, "Data událostí organizátora úspěšně načtena!", "Organisator-Ereignisdaten erfolgreich abgerufen!", "Organizer event data fetched successfully!", "Szervező esemény adatok sikeresen lekérve!", "Dati evento dell'organizzatore recuperati con successo!", "主催者イベントデータの取得に成功しました！", "organizer_event_data_fetched", "Данные о событиях организатора успешно получены!" },
                    { 544, "Událost úspěšně zaplacena", "Veranstaltung erfolgreich bezahlt", "Event paid successfully", "Esemény sikeresen kifizetve", "Evento pagato con successo", "イベントの支払いに成功しました", "event_paid_success_exclamation", "Событие успешно оплачено" },
                    { 545, "Typ události nenalezen", "Ereignistyp nicht gefunden", "Event type not found", "Eseménytípus nem található", "Tipo di evento non trovato", "イベントタイプが見つかりません", "event_type_not_found", "Тип события не найден" },
                    { 546, "Slovník úspěšně načten", "Wörterbuch erfolgreich geladen", "Dictionary loaded successfully", "Szótár sikeresen betöltve", "Dizionario caricato con successo", "辞書が正常に読み込まれました", "dictionary_loaded", "Словарь успешно загружен" },
                    { 547, "Jazyk je vyžadován", "Sprache ist erforderlich", "Language is required", "Nyelv megadása kötelező", "La lingua è obbligatoria", "言語が必要です", "language_required", "Требуется указать язык" },
                    { 548, "Neplatný kód jazyka", "Ungültiger Sprachcode", "Invalid language code", "Érvénytelen nyelvi kód", "Codice lingua non valido", "無効な言語コード", "invalid_language_code", "Недействительный код языка" },
                    { 549, "Správa zrušení", "Stornierung verwalten", "Manage Cancellation", "Lemondás kezelése", "Gestisci cancellazione", "キャンセルの管理", "manage_cancellation", "Управление отменой" },
                    { 550, "Prosím čekejte", "Bitte warten", "Please wait", "Kérem várjon", "Attendere prego", "お待ちください", "please_wait", "Пожалуйста, подождите" },
                    { 551, "Uložit", "Speichern", "Save", "Mentés", "Salva", "保存", "save", "Сохранить" },
                    { 552, "osob", "Personen", "people", "fő", "persone", "人", "number_of_people", "человек" },
                    { 553, "Telefonní číslo organizátora:", "Telefonnummer des Organisators:", "Organizer's phone number:", "Szervező telefonszáma:", "Numero di telefono dell'organizzatore:", "主催者の電話番号：", "organizer_phone", "Номер телефона организатора:" },
                    { 554, "Zprávy", "Nachrichten", "Messages", "Üzenetek", "Messaggi", "メッセージ", "messages", "Сообщения" },
                    { 555, "Úspěšné smazání", "Erfolgreich gelöscht", "Successful deletion", "Sikeres törlés", "Eliminazione riuscita", "削除に成功しました", "successful_deletion", "Успешное удаление" },
                    { 556, "Můj účet", "Mein Konto", "My Account", "Fiókom", "Il mio account", "マイアカウント", "my_account", "Мой аккаунт" },
                    { 557, "Autentizátor", "Authentifikator", "Authenticator", "Autentikátor", "Autenticatore", "認証アプリ", "authenticator", "Аутентификатор" },
                    { 558, "Místo", "Ort", "Location", "Helyszín", "Luogo", "場所", "place", "Место" },
                    { 559, "Finalizace události úspěšná!", "Veranstaltungsfinalisierung erfolgreich!", "Event finalization successful!", "Esemény véglegesítése sikeres!", "Finalizzazione dell'evento riuscita!", "イベントの確定に成功しました！", "event_finalization_success", "Финализация события успешна!" },
                    { 560, "den", "Tag", "day", "nap", "giorno", "日", "day", "день" },
                    { 561, "Název události", "Veranstaltungsname", "Event name", "Esemény neve", "Nome evento", "イベント名", "event_name_review", "Название события" },
                    { 562, "před % dny", "vor % Tagen", "% days ago", "% napja", "% giorni fa", "%日前", "days_ago", "% дней назад" },
                    { 563, "Názor", "Meinung", "Opinion", "Vélemény", "Opinione", "意見", "review_text", "Мнение" },
                    { 564, "Potvrzení e-mailu", "E-Mail-Bestätigung", "Email Confirmation", "E-mail megerősítés", "Conferma email", "メール確認", "email_confirmation", "Подтверждение электронной почты" },
                    { 565, "Potvrďte prosím svou e-mailovou adresu kliknutím na odkaz níže:", "Bitte bestätigen Sie Ihre E-Mail-Adresse, indem Sie auf den unten stehenden Link klicken:", "Please confirm your email address by clicking the link below:", "Kérjük, erősítse meg e-mail címét az alábbi linkre kattintva:", "Conferma il tuo indirizzo email facendo clic sul link qui sotto:", "以下のリンクをクリックして、メールアドレスを確認してください：", "confirm_email_instructions", "Пожалуйста, подтвердите свой адрес электронной почты, нажав на ссылку ниже:" },
                    { 566, "Potvrdit e-mail", "E-Mail bestätigen", "Confirm Email", "E-mail megerősítése", "Conferma email", "メールを確認する", "confirm_email_button", "Подтвердить электронную почту" },
                    { 567, "E-FAKTURA", "E-RECHNUNG", "E-INVOICE", "E-SZÁMLA", "FATTURA ELETTRONICA", "電子請求書", "e_invoice", "ЭЛЕКТРОННЫЙ СЧЕТ" },
                    { 568, "POPIS", "BESCHREIBUNG", "DESCRIPTION", "MEGNEVEZÉS", "DESCRIZIONE", "説明", "description_pdf", "ОПИСАНИЕ" },
                    { 569, "ČISTÁ CENA", "NETTOPREIS", "NET PRICE", "NETTÓ ÁR", "PREZZO NETTO", "純価格", "net_price", "ЧИСТАЯ ЦЕНА" },
                    { 570, "DPH", "MWST", "VAT", "ÁFA", "IVA", "消費税", "vat", "НДС" },
                    { 571, "HODNOTA DPH", "MWST-WERT", "VAT VALUE", "ÁFAÉRTÉK", "VALORE IVA", "消費税額", "vat_value", "ЗНАЧЕНИЕ НДС" },
                    { 572, "HRUBÁ CENA", "BRUTTOPREIS", "GROSS PRICE", "BRUTTÓ ÁR", "PREZZO LORDO", "総額", "gross_price", "ВАЛОВАЯ ЦЕНА" },
                    { 573, "Poznámka", "Anmerkung", "Note", "Megjegyzés", "Nota", "備考", "note", "Примечание" },
                    { 574, "CELKEM", "GESAMT", "TOTAL", "ÖSSZESEN", "TOTALE", "合計", "total", "ИТОГО" },
                    { 575, "Zákazník", "Kunde", "Customer", "Vevő", "Cliente", "顧客", "customer_pdf", "Покупатель" },
                    { 576, "Vystavitel faktury", "Rechnungssteller", "Invoice Issuer", "Számla Kibocsátó", "Emittente fattura", "請求書発行者", "invoice_issuer", "Поставщик счета" },
                    { 577, "Platba", "Zahlung", "Payment", "Fizetés", "Pagamento", "支払い", "payment", "Оплата" },
                    { 578, "Banka", "Bank", "Bank", "Bank", "Banca", "銀行", "bank", "Банк" },
                    { 579, "Číslo účtu", "Kontonummer", "Account Number", "Számlaszám", "Numero conto", "口座番号", "account_number", "Номер счета" },
                    { 580, "DIČ", "Steuernummer", "Tax ID", "Adószám", "Codice fiscale", "税識別番号", "tax_id", "ИНН" },
                    { 581, "Způsob", "Methode", "Method", "Mód", "Metodo", "方法", "method", "Метод" },
                    { 582, "Datum plnění", "Erfüllungsdatum", "Date of Fulfillment", "Teljesítés dátuma", "Data di adempimento", "履行日", "date_of_fulfillment", "Дата исполнения" },
                    { 583, "Bankovní převod", "Überweisung", "Bank Transfer", "Átutalás", "Bonifico bancario", "銀行振込", "bank_transfer_pdf", "Банковский перевод" },
                    { 584, "Datum", "Datum", "Date", "Dátum", "Data", "日付", "date_pdf", "Дата" }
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
                name: "IX_AspNetUsers_OrganizerId",
                table: "AspNetUsers",
                column: "OrganizerId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Billings_UserId",
                table: "Billings",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Chats_ClientId",
                table: "Chats",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Chats_OrganizerId",
                table: "Chats",
                column: "OrganizerId");

            migrationBuilder.CreateIndex(
                name: "IX_Coupons_ClientId",
                table: "Coupons",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_ClientId",
                table: "Events",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_EventTypeId",
                table: "Events",
                column: "EventTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_LocationId",
                table: "Events",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_OrganizerId",
                table: "Events",
                column: "OrganizerId");

            migrationBuilder.CreateIndex(
                name: "IX_EventService_EventId",
                table: "EventService",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_EventService_EventStateId",
                table: "EventService",
                column: "EventStateId");

            migrationBuilder.CreateIndex(
                name: "IX_EventService_ServiceId",
                table: "EventService",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_EventTypeOrganizer_OrganizersId",
                table: "EventTypeOrganizer",
                column: "OrganizersId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ChatId",
                table: "Messages",
                column: "ChatId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SenderId",
                table: "Messages",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferEventService_EventServiceId",
                table: "OfferEventService",
                column: "EventServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferEventService_OfferId",
                table: "OfferEventService",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferGift_OfferId",
                table: "OfferGift",
                column: "OfferId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferGift_ServiceId",
                table: "OfferGift",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_EventId",
                table: "Offers",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_LocationId",
                table: "Offers",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_OrganizerId",
                table: "Offers",
                column: "OrganizerId");

            migrationBuilder.CreateIndex(
                name: "IX_Organizers_UserId",
                table: "Organizers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ClientId",
                table: "Reviews",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_EventId",
                table: "Reviews",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_OrganizerId",
                table: "Reviews",
                column: "OrganizerId");

            migrationBuilder.CreateIndex(
                name: "IX_TwoFAs_UserId",
                table: "TwoFAs",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserExternalLogins_UserId",
                table: "UserExternalLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserExternalLogins_UserId1",
                table: "UserExternalLogins",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_UserSession_UserId",
                table: "UserSession",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Organizers_OrganizerId",
                table: "AspNetUsers",
                column: "OrganizerId",
                principalTable: "Organizers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Organizers_AspNetUsers_UserId",
                table: "Organizers");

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
                name: "Billings");

            migrationBuilder.DropTable(
                name: "Coupons");

            migrationBuilder.DropTable(
                name: "EventTypeOrganizer");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "OfferEventService");

            migrationBuilder.DropTable(
                name: "OfferGift");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Translations");

            migrationBuilder.DropTable(
                name: "TwoFAs");

            migrationBuilder.DropTable(
                name: "UserExternalLogins");

            migrationBuilder.DropTable(
                name: "UserSession");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Chats");

            migrationBuilder.DropTable(
                name: "EventService");

            migrationBuilder.DropTable(
                name: "Offers");

            migrationBuilder.DropTable(
                name: "EventStates");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "EventTypes");

            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Organizers");
        }
    }
}
