using System.ComponentModel.DataAnnotations;

namespace Pizzaria1000.Models;

public class PizzaModel
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório")]
    public string Sabor { get; set; } = string.Empty;

    [Required(ErrorMessage = "A capa obrigatória")]
    public string Capa { get; set; } = string.Empty;

    [Required(ErrorMessage = "A descrição é obrigatória")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "O preço é obrigatório")]
    public double Preco { get; set; }
}
