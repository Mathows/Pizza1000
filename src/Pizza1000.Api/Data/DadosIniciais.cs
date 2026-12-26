using Microsoft.EntityFrameworkCore;
using Pizza1000.Core.Entities;

namespace Pizza1000.Api.Data;

public static class DadosIniciais
{
    public static void Adicionar(ModelBuilder modelBuilder)
    {
        // Objetos anônimos porque o Id das entidades é "private set"
        modelBuilder.Entity<Categoria>().HasData(
            new { Id = 1, Nome = "Clássicas" },
            new { Id = 2, Nome = "Autorais" });

        modelBuilder.Entity<Pizza>().HasData(
            new
            {
                Id = 1,
                Sabor = "Marguerita da Fornalha",
                CategoriaId = 1,
                Descricao = "Molho de tomates pelados italianos, fior di latte fresca, folhas de manjericão e azeite extravirgem sobre massa de 48 horas.",
                Ingredientes = "Tomates pelados, Fior di latte, Manjericão fresco, Azeite extravirgem",
                Preco = 58m,
                Capa = "assets/img/pizzas/marguerita-fornalha.webp"
            },
            new
            {
                Id = 2,
                Sabor = "Marinara de Alho Assado",
                CategoriaId = 1,
                Descricao = "Tomates San Marzano britados na mão, lâminas de alho confitado na lenha, orégano fresco e manjericão.",
                Ingredientes = "Tomates San Marzano, Alho confitado, Orégano fresco, Manjericão",
                Preco = 54m,
                Capa = "assets/img/pizzas/tomate-manjericao.webp"
            },
            new
            {
                Id = 3,
                Sabor = "Calabresa Curada e Cebola Roxa",
                CategoriaId = 1,
                Descricao = "Linguiça calabresa artesanal curada, cebola roxa fatiada fina, azeitonas pretas e fior di latte derretida.",
                Ingredientes = "Calabresa curada, Cebola roxa, Azeitonas pretas, Fior di latte",
                Preco = 64m,
                Capa = "assets/img/pizzas/calabresa-curada.webp"
            },
            new
            {
                Id = 4,
                Sabor = "Portuguesa de Forno",
                CategoriaId = 1,
                Descricao = "Presunto cozido artesanal, ovos caipiras, cebola, ervilhas frescas, azeitonas pretas e muçarela.",
                Ingredientes = "Presunto artesanal, Ovos caipiras, Cebola e ervilhas, Azeitonas pretas, Muçarela",
                Preco = 66m,
                Capa = "assets/img/pizzas/portuguesa-forno.webp"
            },
            new
            {
                Id = 5,
                Sabor = "Frango Assado com Catupiry",
                CategoriaId = 1,
                Descricao = "Peito de frango assado na lenha e desfiado na casa, requeijão cremoso original e toque de milho tostado.",
                Ingredientes = "Frango assado na lenha, Catupiry original, Milho tostado, Muçarela",
                Preco = 64m,
                Capa = "assets/img/pizzas/frango-catupiry.webp"
            },
            new
            {
                Id = 6,
                Sabor = "Cogumelos na Brasa",
                CategoriaId = 2,
                Descricao = "Shiitake e portobello salteados no calor da fornalha, fior di latte, tomilho fresco e alho negro.",
                Ingredientes = "Shiitake e portobello, Fior di latte, Tomilho fresco, Alho negro",
                Preco = 72m,
                Capa = "assets/img/pizzas/cogumelos-brasa.webp"
            },
            new
            {
                Id = 7,
                Sabor = "Quatro Queijos Artesanais",
                CategoriaId = 2,
                Descricao = "Fior di latte, gorgonzola doce, lascas de parmesão maturado 12 meses e nozes tostadas na borda.",
                Ingredientes = "Fior di latte, Gorgonzola doce, Parmesão 12 meses, Nozes tostadas",
                Preco = 74m,
                Capa = "assets/img/pizzas/quatro-queijos.webp"
            });

        modelBuilder.Entity<Mesa>().HasData(
            new { Id = 1, Numero = "01", Ambiente = "Perto do Forno", Capacidade = 2, Observacao = "De frente para a boca do forno" },
            new { Id = 2, Numero = "02", Ambiente = "Perto do Forno", Capacidade = 2, Observacao = "Lateral quente da fornalha" },
            new { Id = 3, Numero = "03", Ambiente = "Perto do Forno", Capacidade = 4, Observacao = "Bancada de pedra com vista ao preparo" },
            new { Id = 4, Numero = "04", Ambiente = "Perto do Forno", Capacidade = 4, Observacao = "Próxima à mesa de finalização" },
            new { Id = 5, Numero = "05", Ambiente = "Salão Principal", Capacidade = 2, Observacao = "Canto reservado sob luz baixa" },
            new { Id = 6, Numero = "06", Ambiente = "Salão Principal", Capacidade = 4, Observacao = "Centro do salão em madeira maciça" },
            new { Id = 7, Numero = "07", Ambiente = "Salão Principal", Capacidade = 4, Observacao = "Junto à adega de vinhos" },
            new { Id = 8, Numero = "08", Ambiente = "Salão Principal", Capacidade = 6, Observacao = "Mesa ampla para grupos e famílias" },
            new { Id = 9, Numero = "09", Ambiente = "Varanda", Capacidade = 2, Observacao = "Beiral aberto para a rua" },
            new { Id = 10, Numero = "10", Ambiente = "Varanda", Capacidade = 2, Observacao = "Parapeito com iluminação quente" },
            new { Id = 11, Numero = "11", Ambiente = "Varanda", Capacidade = 4, Observacao = "Área coberta da varanda" },
            new { Id = 12, Numero = "12", Ambiente = "Varanda", Capacidade = 6, Observacao = "Mesa comprida para confraternizações" });
    }
}
