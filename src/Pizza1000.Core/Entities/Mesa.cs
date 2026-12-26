using Pizza1000.Core.Exceptions;
using Pizza1000.Core.Validations;

namespace Pizza1000.Core.Entities;

public class Mesa
{
    public int Id { get; private set; }
    public string Numero { get; private set; }
    public string Ambiente { get; private set; }
    public int Capacidade { get; private set; }
    public string Observacao { get; private set; }

    public Mesa(string numero, string ambiente, int capacidade, string observacao)
    {
        Numero = Verificar.TextoObrigatorio(numero, "O número da mesa é obrigatório", 10);
        Ambiente = Verificar.TextoObrigatorio(ambiente, "O ambiente é obrigatório", 60);
        Observacao = Verificar.TextoOpcional(observacao);

        if (capacidade < 1)
            throw new DominioException("A mesa precisa ter pelo menos um lugar");

        Capacidade = capacidade;
    }

    public void VerificarCapacidade(int pessoas)
    {
        if (pessoas < 1)
            throw new DominioException(ErrorMessage.Pessoas);

        if (pessoas > Capacidade)
            throw new DominioException($"A mesa {Numero} comporta até {Capacidade} pessoas");
    }
}
