using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Pizza1000.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Mesas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Ambiente = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Capacidade = table.Column<int>(type: "int", nullable: false),
                    Observacao = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mesas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pizzas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sabor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Preco = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CategoriaId = table.Column<int>(type: "int", nullable: false),
                    Ingredientes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Capa = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pizzas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pizzas_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reservas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodigoReserva = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MesaId = table.Column<int>(type: "int", nullable: false),
                    Data = table.Column<DateOnly>(type: "date", nullable: false),
                    Horario = table.Column<TimeOnly>(type: "time", nullable: false),
                    Pessoas = table.Column<int>(type: "int", nullable: false),
                    ClienteNome = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    ClienteTelefone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ClienteEmail = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Observacoes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CriadaEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservas_Mesas_MesaId",
                        column: x => x.MesaId,
                        principalTable: "Mesas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Id", "Nome" },
                values: new object[,]
                {
                    { 1, "Clássicas" },
                    { 2, "Autorais" }
                });

            migrationBuilder.InsertData(
                table: "Mesas",
                columns: new[] { "Id", "Ambiente", "Capacidade", "Numero", "Observacao" },
                values: new object[,]
                {
                    { 1, "Perto do Forno", 2, "01", "De frente para a boca do forno" },
                    { 2, "Perto do Forno", 2, "02", "Lateral quente da fornalha" },
                    { 3, "Perto do Forno", 4, "03", "Bancada de pedra com vista ao preparo" },
                    { 4, "Perto do Forno", 4, "04", "Próxima à mesa de finalização" },
                    { 5, "Salão Principal", 2, "05", "Canto reservado sob luz baixa" },
                    { 6, "Salão Principal", 4, "06", "Centro do salão em madeira maciça" },
                    { 7, "Salão Principal", 4, "07", "Junto à adega de vinhos" },
                    { 8, "Salão Principal", 6, "08", "Mesa ampla para grupos e famílias" },
                    { 9, "Varanda", 2, "09", "Beiral aberto para a rua" },
                    { 10, "Varanda", 2, "10", "Parapeito com iluminação quente" },
                    { 11, "Varanda", 4, "11", "Área coberta da varanda" },
                    { 12, "Varanda", 6, "12", "Mesa comprida para confraternizações" }
                });

            migrationBuilder.InsertData(
                table: "Pizzas",
                columns: new[] { "Id", "Capa", "CategoriaId", "Descricao", "Ingredientes", "Preco", "Sabor" },
                values: new object[,]
                {
                    { 1, "assets/img/pizzas/marguerita-fornalha.webp", 1, "Molho de tomates pelados italianos, fior di latte fresca, folhas de manjericão e azeite extravirgem sobre massa de 48 horas.", "Tomates pelados, Fior di latte, Manjericão fresco, Azeite extravirgem", 58m, "Marguerita da Fornalha" },
                    { 2, "assets/img/pizzas/tomate-manjericao.webp", 1, "Tomates San Marzano britados na mão, lâminas de alho confitado na lenha, orégano fresco e manjericão.", "Tomates San Marzano, Alho confitado, Orégano fresco, Manjericão", 54m, "Marinara de Alho Assado" },
                    { 3, "assets/img/pizzas/calabresa-curada.webp", 1, "Linguiça calabresa artesanal curada, cebola roxa fatiada fina, azeitonas pretas e fior di latte derretida.", "Calabresa curada, Cebola roxa, Azeitonas pretas, Fior di latte", 64m, "Calabresa Curada e Cebola Roxa" },
                    { 4, "assets/img/pizzas/portuguesa-forno.webp", 1, "Presunto cozido artesanal, ovos caipiras, cebola, ervilhas frescas, azeitonas pretas e muçarela.", "Presunto artesanal, Ovos caipiras, Cebola e ervilhas, Azeitonas pretas, Muçarela", 66m, "Portuguesa de Forno" },
                    { 5, "assets/img/pizzas/frango-catupiry.webp", 1, "Peito de frango assado na lenha e desfiado na casa, requeijão cremoso original e toque de milho tostado.", "Frango assado na lenha, Catupiry original, Milho tostado, Muçarela", 64m, "Frango Assado com Catupiry" },
                    { 6, "assets/img/pizzas/cogumelos-brasa.webp", 2, "Shiitake e portobello salteados no calor da fornalha, fior di latte, tomilho fresco e alho negro.", "Shiitake e portobello, Fior di latte, Tomilho fresco, Alho negro", 72m, "Cogumelos na Brasa" },
                    { 7, "assets/img/pizzas/quatro-queijos.webp", 2, "Fior di latte, gorgonzola doce, lascas de parmesão maturado 12 meses e nozes tostadas na borda.", "Fior di latte, Gorgonzola doce, Parmesão 12 meses, Nozes tostadas", 74m, "Quatro Queijos Artesanais" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_Nome",
                table: "Categorias",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mesas_Numero",
                table: "Mesas",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pizzas_CategoriaId",
                table: "Pizzas",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_CodigoReserva",
                table: "Reservas",
                column: "CodigoReserva",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservas_MesaId_Data_Horario",
                table: "Reservas",
                columns: new[] { "MesaId", "Data", "Horario" },
                unique: true,
                filter: "[Status] <> 'Cancelada'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pizzas");

            migrationBuilder.DropTable(
                name: "Reservas");

            migrationBuilder.DropTable(
                name: "Categorias");

            migrationBuilder.DropTable(
                name: "Mesas");
        }
    }
}
