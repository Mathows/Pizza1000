using Microsoft.EntityFrameworkCore;
using Pizza1000.Core.Entities;

namespace Pizza1000.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Pizza> Pizzas => Set<Pizza>();
    public DbSet<Mesa> Mesas => Set<Mesa>();
    public DbSet<Reserva> Reservas => Set<Reserva>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(categoria =>
        {
            categoria.Property(c => c.Nome).HasMaxLength(Categoria.NomeMaximo);
            categoria.HasIndex(c => c.Nome).IsUnique();
        });

        modelBuilder.Entity<Pizza>(pizza =>
        {
            pizza.Property(p => p.Sabor).HasMaxLength(Pizza.SaborMaximo);
            pizza.Property(p => p.Descricao).HasMaxLength(Pizza.DescricaoMaxima);
            pizza.Property(p => p.Ingredientes).HasMaxLength(Pizza.IngredientesMaximo);
            pizza.Property(p => p.Capa).HasMaxLength(Pizza.CapaMaxima);
            pizza.Property(p => p.Preco).HasPrecision(10, 2);
            pizza.HasOne(p => p.Categoria).WithMany().HasForeignKey(p => p.CategoriaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Mesa>(mesa =>
        {
            mesa.Property(m => m.Numero).HasMaxLength(10);
            mesa.Property(m => m.Ambiente).HasMaxLength(60);
            mesa.Property(m => m.Observacao).HasMaxLength(200);
            mesa.HasIndex(m => m.Numero).IsUnique();
        });

        modelBuilder.Entity<Reserva>(reserva =>
        {
            reserva.Property(r => r.CodigoReserva).HasMaxLength(20);
            reserva.Property(r => r.ClienteNome).HasMaxLength(Reserva.NomeMaximo);
            reserva.Property(r => r.ClienteTelefone).HasMaxLength(Reserva.TelefoneMaximo);
            reserva.Property(r => r.ClienteEmail).HasMaxLength(Reserva.EmailMaximo);
            reserva.Property(r => r.Observacoes).HasMaxLength(Reserva.ObservacoesMaximo);
            reserva.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            reserva.HasIndex(r => r.CodigoReserva).IsUnique();
            reserva.HasOne(r => r.Mesa).WithMany().HasForeignKey(r => r.MesaId).OnDelete(DeleteBehavior.Restrict);

            // Última barreira contra reserva dupla: se duas pessoas confirmarem no mesmo instante,
            // o banco aceita só a primeira. As canceladas ficam de fora, para liberar a mesa.
            reserva.HasIndex(r => new { r.MesaId, r.Data, r.Horario })
                .IsUnique()
                .HasFilter("[Status] <> 'Cancelada'");
        });

        DadosIniciais.Adicionar(modelBuilder);
    }
}
