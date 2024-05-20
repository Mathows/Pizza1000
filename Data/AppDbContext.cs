using Microsoft.EntityFrameworkCore;
using Pizzaria1000.Models;

namespace Pizzaria1000.Data;

public class AppDbContext : DbContext
{

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<PizzaModel> Pizzas { get; set; }
}