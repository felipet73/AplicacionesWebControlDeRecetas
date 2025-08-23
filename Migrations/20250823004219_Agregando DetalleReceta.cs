using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AplicacionesWebControlDeRecetas.Migrations
{
    /// <inheritdoc />
    public partial class AgregandoDetalleReceta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recetas_Ingredientes_IngredientesModelId",
                table: "Recetas");

            migrationBuilder.DropIndex(
                name: "IX_Recetas_IngredientesModelId",
                table: "Recetas");

            migrationBuilder.DropColumn(
                name: "IngredientesModelId",
                table: "Recetas");

            migrationBuilder.AlterColumn<int>(
                name: "Cantidad",
                table: "Ingredientes",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<int>(
                name: "RecetasModelId",
                table: "Ingredientes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ingredientes_RecetasModelId",
                table: "Ingredientes",
                column: "RecetasModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingredientes_Recetas_RecetasModelId",
                table: "Ingredientes",
                column: "RecetasModelId",
                principalTable: "Recetas",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingredientes_Recetas_RecetasModelId",
                table: "Ingredientes");

            migrationBuilder.DropIndex(
                name: "IX_Ingredientes_RecetasModelId",
                table: "Ingredientes");

            migrationBuilder.DropColumn(
                name: "RecetasModelId",
                table: "Ingredientes");

            migrationBuilder.AddColumn<int>(
                name: "IngredientesModelId",
                table: "Recetas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<decimal>(
                name: "Cantidad",
                table: "Ingredientes",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Recetas_IngredientesModelId",
                table: "Recetas",
                column: "IngredientesModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Recetas_Ingredientes_IngredientesModelId",
                table: "Recetas",
                column: "IngredientesModelId",
                principalTable: "Ingredientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
