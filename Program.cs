using System.Collections.Concurrent;

var app = WebApplication.CreateBuilder(args).Build();
var ocorrencias = new ConcurrentDictionary<Guid, Ocorrencia>();

app.MapPost("/ocorrencias", (NovaOcorrencia entrada) =>
{
    var referencia = entrada.Referencia?.Trim();
    var descricao = entrada.Descricao?.Trim();
    if (string.IsNullOrEmpty(referencia) || referencia.Length > 80 ||
        string.IsNullOrEmpty(descricao) || descricao.Length > 500)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["ocorrencia"] = ["Informe referência (até 80 caracteres) e descrição (até 500 caracteres)."]
        });
    }

    var ocorrencia = new Ocorrencia(Guid.NewGuid(), referencia, descricao, DateTimeOffset.UtcNow);
    ocorrencias[ocorrencia.Id] = ocorrencia;
    return Results.Created($"/ocorrencias/{ocorrencia.Id}", ocorrencia);
});

app.MapGet("/ocorrencias/{id:guid}", (Guid id) =>
    ocorrencias.TryGetValue(id, out var ocorrencia)
        ? Results.Ok(ocorrencia)
        : Results.NotFound());

app.Run();

record NovaOcorrencia(string? Referencia, string? Descricao);
record Ocorrencia(Guid Id, string Referencia, string Descricao, DateTimeOffset RegistradaEm);
