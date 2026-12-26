using Pizza1000.Core.Exceptions;
using Pizza1000.Core.Validations;

namespace Pizza1000.Api.Fotos;

public class ArmazenamentoDeFotos
{
    public const long TamanhoMaximo = 5 * 1024 * 1024;

    private readonly string _pasta;

    public ArmazenamentoDeFotos(string pasta)
    {
        _pasta = pasta;
    }

    public async Task<string> SalvarAsync(IFormFile? foto)
    {
        if (foto is null || foto.Length == 0)
            throw new DominioException(ErrorMessage.Capa);

        if (foto.Length > TamanhoMaximo)
            throw new DominioException("A foto deve ter no máximo 5 MB");

        await using var origem = foto.OpenReadStream();
        var inicio = new byte[12];
        var lidos = await origem.ReadAtLeastAsync(inicio, inicio.Length, throwOnEndOfStream: false);
        var extensao = DescobrirExtensao(inicio.AsSpan(0, lidos))
            ?? throw new DominioException("Envie uma foto em PNG, JPG ou WebP");

        // O nome enviado pelo usuário é descartado: ele poderia conter caminhos ou repetir outro arquivo
        var nome = $"{Guid.NewGuid():N}{extensao}";
        origem.Position = 0;
        await using var destino = File.Create(Path.Combine(_pasta, nome));
        await origem.CopyToAsync(destino);
        return nome;
    }

    // As fotos iniciais ficam no site ("assets/..."), então só apaga o que foi enviado pelo painel
    public void Remover(string capa)
    {
        if (capa.Contains('/') || capa.Contains('\\'))
            return;

        File.Delete(Path.Combine(_pasta, capa));
    }

    // Confere os primeiros bytes, porque a extensão do arquivo pode mentir
    private static string? DescobrirExtensao(ReadOnlySpan<byte> inicio)
    {
        if (inicio.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }))
            return ".png";

        if (inicio.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }))
            return ".jpg";

        if (inicio.Length >= 12 && inicio.StartsWith("RIFF"u8) && inicio[8..12].SequenceEqual("WEBP"u8))
            return ".webp";

        return null;
    }
}
