using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FormularioFactura.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cardex_Articulos_ArticuloId",
                table: "Cardex");

            migrationBuilder.DropForeignKey(
                name: "FK_Facturas_Nits_NitId",
                table: "Facturas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Nits",
                table: "Nits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Cardex",
                table: "Cardex");

            migrationBuilder.RenameTable(
                name: "Nits",
                newName: "Nit");

            migrationBuilder.RenameTable(
                name: "Cardex",
                newName: "FacturaCardex");

            migrationBuilder.RenameIndex(
                name: "IX_Cardex_ArticuloId",
                table: "FacturaCardex",
                newName: "IX_FacturaCardex_ArticuloId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Nit",
                table: "Nit",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FacturaCardex",
                table: "FacturaCardex",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FacturaCardex_Articulos_ArticuloId",
                table: "FacturaCardex",
                column: "ArticuloId",
                principalTable: "Articulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Facturas_Nit_NitId",
                table: "Facturas",
                column: "NitId",
                principalTable: "Nit",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FacturaCardex_Articulos_ArticuloId",
                table: "FacturaCardex");

            migrationBuilder.DropForeignKey(
                name: "FK_Facturas_Nit_NitId",
                table: "Facturas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Nit",
                table: "Nit");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FacturaCardex",
                table: "FacturaCardex");

            migrationBuilder.RenameTable(
                name: "Nit",
                newName: "Nits");

            migrationBuilder.RenameTable(
                name: "FacturaCardex",
                newName: "Cardex");

            migrationBuilder.RenameIndex(
                name: "IX_FacturaCardex_ArticuloId",
                table: "Cardex",
                newName: "IX_Cardex_ArticuloId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Nits",
                table: "Nits",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cardex",
                table: "Cardex",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Cardex_Articulos_ArticuloId",
                table: "Cardex",
                column: "ArticuloId",
                principalTable: "Articulos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Facturas_Nits_NitId",
                table: "Facturas",
                column: "NitId",
                principalTable: "Nits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
