using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261222102648_AddRefreshTokenAndRestrictDeleteBehavior : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Bookings_Guests_GuestId",
            table: "Bookings");

        migrationBuilder.DropForeignKey(
            name: "FK_Bookings_Rooms_RoomId",
            table: "Bookings");

        migrationBuilder.DropForeignKey(
            name: "FK_Rooms_Hotels_HotelId",
            table: "Rooms");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Room_SleepingPlaces",
            table: "Rooms");

        migrationBuilder.AddColumn<string>(
            name: "RefreshToken",
            table: "Users",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "RefreshTokenExpiresAt",
            table: "Users",
            type: "datetime2",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "HotelId1",
            table: "Rooms",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "GuestId1",
            table: "Bookings",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "RoomId1",
            table: "Bookings",
            type: "int",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Rooms_HotelId1",
            table: "Rooms",
            column: "HotelId1");

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_GuestId1",
            table: "Bookings",
            column: "GuestId1");

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_RoomId1",
            table: "Bookings",
            column: "RoomId1");

        migrationBuilder.AddForeignKey(
            name: "FK_Bookings_Guests_GuestId",
            table: "Bookings",
            column: "GuestId",
            principalTable: "Guests",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Bookings_Guests_GuestId1",
            table: "Bookings",
            column: "GuestId1",
            principalTable: "Guests",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Bookings_Rooms_RoomId",
            table: "Bookings",
            column: "RoomId",
            principalTable: "Rooms",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Bookings_Rooms_RoomId1",
            table: "Bookings",
            column: "RoomId1",
            principalTable: "Rooms",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Rooms_Hotels_HotelId",
            table: "Rooms",
            column: "HotelId",
            principalTable: "Hotels",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Rooms_Hotels_HotelId1",
            table: "Rooms",
            column: "HotelId1",
            principalTable: "Hotels",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Bookings_Guests_GuestId",
            table: "Bookings");

        migrationBuilder.DropForeignKey(
            name: "FK_Bookings_Guests_GuestId1",
            table: "Bookings");

        migrationBuilder.DropForeignKey(
            name: "FK_Bookings_Rooms_RoomId",
            table: "Bookings");

        migrationBuilder.DropForeignKey(
            name: "FK_Bookings_Rooms_RoomId1",
            table: "Bookings");

        migrationBuilder.DropForeignKey(
            name: "FK_Rooms_Hotels_HotelId",
            table: "Rooms");

        migrationBuilder.DropForeignKey(
            name: "FK_Rooms_Hotels_HotelId1",
            table: "Rooms");

        migrationBuilder.DropIndex(
            name: "IX_Rooms_HotelId1",
            table: "Rooms");

        migrationBuilder.DropIndex(
            name: "IX_Bookings_GuestId1",
            table: "Bookings");

        migrationBuilder.DropIndex(
            name: "IX_Bookings_RoomId1",
            table: "Bookings");

        migrationBuilder.DropColumn(
            name: "RefreshToken",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "RefreshTokenExpiresAt",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "HotelId1",
            table: "Rooms");

        migrationBuilder.DropColumn(
            name: "GuestId1",
            table: "Bookings");

        migrationBuilder.DropColumn(
            name: "RoomId1",
            table: "Bookings");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Room_SleepingPlaces",
            table: "Rooms",
            sql: "[SleepingPlaces] >= 1 AND [SleepingPlaces] <= 10");

        migrationBuilder.AddForeignKey(
            name: "FK_Bookings_Guests_GuestId",
            table: "Bookings",
            column: "GuestId",
            principalTable: "Guests",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Bookings_Rooms_RoomId",
            table: "Bookings",
            column: "RoomId",
            principalTable: "Rooms",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Rooms_Hotels_HotelId",
            table: "Rooms",
            column: "HotelId",
            principalTable: "Hotels",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
