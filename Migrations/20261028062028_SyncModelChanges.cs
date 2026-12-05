using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClothERP.Migrations
{
    /// <inheritdoc />
    public partial class SyncModelChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$auHSSWPQG6L7ZuhBWe65SepT593lIrnCTr.vIe6FpvK6jv.v.2qbi");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$ikuHKyVt4KXOD7dETEu4BO.n7PS1fxCJ7rnscpcSUJ4CfxBwz1xlq");
        }
    }
}
