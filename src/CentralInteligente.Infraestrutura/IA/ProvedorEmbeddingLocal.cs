using CentralInteligente.Aplicacao.IA;

namespace CentralInteligente.Infraestrutura.IA;

public sealed class ProvedorEmbeddingLocal : IProvedorEmbedding
{
    public Task<float[]> GerarAsync(string texto, CancellationToken cancellationToken = default)
    {
        var vetor = new float[ProvedorEmbeddingGemini.Dimensoes];
        var termos = texto
            .ToLowerInvariant()
            .Split([' ', ',', '.', '?', '!', ';', ':', '-', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length >= 3);

        foreach (var termo in termos)
        {
            var indice = Math.Abs(HashDeterministico(termo)) % vetor.Length;
            vetor[indice] += 1f;
        }

        // Normalização L2 (garante vetor unitário para Distância de Cosseno)
        var norma = MathF.Sqrt(vetor.Sum(v => v * v));
        if (norma > 0)
        {
            for (var i = 0; i < vetor.Length; i++)
                vetor[i] /= norma;
        }
        else
        {
            vetor[0] = 1f;
        }

        return Task.FromResult(vetor);
    }

    private static int HashDeterministico(string texto)
    {
        unchecked
        {
            var hash = 23;
            foreach (var c in texto)
                hash = (hash * 31) + c;
            return hash;
        }
    }
}