using Pizza1000.Core.Validations;

namespace Pizza1000.Core.Entities;

public class Categoria
{
    public const int NomeMaximo = 60;

    public int Id { get; private set; }
    public string Nome { get; private set; }

    public Categoria(string nome)
    {
        Nome = Verificar.TextoObrigatorio(nome, ErrorMessage.Nome, NomeMaximo);
    }
}
