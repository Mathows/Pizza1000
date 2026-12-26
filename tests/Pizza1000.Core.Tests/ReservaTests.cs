using Pizza1000.Core.Entities;
using Pizza1000.Core.Enums;
using Pizza1000.Core.Exceptions;

namespace Pizza1000.Core.Tests;

public class ReservaTests
{
    private static readonly Mesa MesaParaQuatro = new("03", "Varanda", 4, "");
    private static readonly DateOnly Terca = new(2027, 1, 5);
    private static readonly DateTime Agora = new(2027, 1, 5, 12, 0, 0);

    private static Reserva CriarReserva(DateOnly? data = null, string horario = "19:30", int pessoas = 2,
        string? nome = "Ana", string? telefone = "(11) 90000-0000", string? email = "ana@example.com", DateTime? agora = null)
    {
        return new Reserva("P1000-1234", MesaParaQuatro, data ?? Terca, TimeOnly.Parse(horario), pessoas,
            nome, telefone, email, null, agora ?? Agora);
    }

    [Fact]
    public void Reserva_valida_nasce_confirmada()
    {
        Assert.Equal(StatusReserva.Confirmada, CriarReserva().Status);
    }

    [Fact]
    public void Nao_abre_as_segundas()
    {
        var erro = Assert.Throws<DominioException>(() => CriarReserva(data: new DateOnly(2027, 1, 11)));
        Assert.Contains("segundas", erro.Message);
    }

    [Theory]
    [InlineData("18:00")]
    [InlineData("19:31")]
    [InlineData("22:30")]
    public void Horario_fora_da_lista_e_recusado(string horario)
    {
        Assert.Throws<DominioException>(() => CriarReserva(horario: horario));
    }

    [Fact]
    public void Nao_aceita_horario_que_ja_passou()
    {
        Assert.Throws<DominioException>(() => CriarReserva(agora: new DateTime(2027, 1, 5, 19, 30, 0)));
        Assert.Throws<DominioException>(() => CriarReserva(agora: new DateTime(2027, 1, 6, 9, 0, 0)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void Quantidade_de_pessoas_respeita_a_mesa(int pessoas)
    {
        Assert.Throws<DominioException>(() => CriarReserva(pessoas: pessoas));
    }

    [Fact]
    public void Dados_do_cliente_sao_obrigatorios()
    {
        Assert.Throws<DominioException>(() => CriarReserva(nome: " "));
        Assert.Throws<DominioException>(() => CriarReserva(telefone: null));
        Assert.Throws<DominioException>(() => CriarReserva(email: "sem-arroba"));
    }

    [Fact]
    public void Cancelar_muda_o_status()
    {
        var reserva = CriarReserva();

        reserva.Cancelar();

        Assert.Equal(StatusReserva.Cancelada, reserva.Status);
    }
}
