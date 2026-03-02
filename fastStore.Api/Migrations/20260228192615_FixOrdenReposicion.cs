using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fastStore.Api.Migrations
{
    /// <inheritdoc />
    public partial class FixOrdenReposicion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdenReposicion_Productos_ProductoId",
                table: "OrdenReposicion");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrdenReposicion",
                table: "OrdenReposicion");

            migrationBuilder.RenameTable(
                name: "OrdenReposicion",
                newName: "OrdenesReposicion");

            migrationBuilder.RenameIndex(
                name: "IX_OrdenReposicion_ProductoId",
                table: "OrdenesReposicion",
                newName: "IX_OrdenesReposicion_ProductoId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrdenesReposicion",
                table: "OrdenesReposicion",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesReposicion_Productos_ProductoId",
                table: "OrdenesReposicion",
                column: "ProductoId",
                principalTable: "Productos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesReposicion_Productos_ProductoId",
                table: "OrdenesReposicion");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrdenesReposicion",
                table: "OrdenesReposicion");

            migrationBuilder.RenameTable(
                name: "OrdenesReposicion",
                newName: "OrdenReposicion");

            migrationBuilder.RenameIndex(
                name: "IX_OrdenesReposicion_ProductoId",
                table: "OrdenReposicion",
                newName: "IX_OrdenReposicion_ProductoId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrdenReposicion",
                table: "OrdenReposicion",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenReposicion_Productos_ProductoId",
                table: "OrdenReposicion",
                column: "ProductoId",
                principalTable: "Productos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
