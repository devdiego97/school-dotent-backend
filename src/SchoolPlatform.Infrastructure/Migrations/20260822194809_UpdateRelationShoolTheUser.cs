using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRelationShoolTheUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SchoolId1",
                table: "users",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_SchoolId1",
                table: "users",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_schools_id_admin",
                table: "schools",
                column: "id_admin",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_schools_users_id_admin",
                table: "schools",
                column: "id_admin",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_users_schools_SchoolId1",
                table: "users",
                column: "SchoolId1",
                principalTable: "schools",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_schools_users_id_admin",
                table: "schools");

            migrationBuilder.DropForeignKey(
                name: "FK_users_schools_SchoolId1",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_SchoolId1",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_schools_id_admin",
                table: "schools");

            migrationBuilder.DropColumn(
                name: "SchoolId1",
                table: "users");
        }
    }
}
