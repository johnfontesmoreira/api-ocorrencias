# API de ocorrências operacionais

Projeto de estudo em C# e ASP.NET Core com dados fictícios. Uma equipe de operações precisa registrar uma divergência e recuperar o relato pelo identificador. O registro guarda a referência fictícia, a descrição e o horário em UTC.

## Execução local

Com o SDK .NET 10:

```sh
dotnet run --urls http://localhost:5071
```

Envie um POST para `/ocorrencias` com `Content-Type: application/json` e o corpo:

```json
{"referencia":"SIM-001","descricao":"Valor diferente entre as duas fontes de teste."}
```

O POST devolve HTTP 201 e o endereço no cabeçalho `Location`. Consulte esse endereço com GET. Uma entrada inválida devolve HTTP 400 e um identificador desconhecido devolve HTTP 404.

## Próximas entregas

1. Persistir registros e automatizar os testes HTTP. A versão atual armazena os registros em memória.
2. Abrir um pull request para cada evolução e registrar decisões e resultados dos testes.
3. Configurar um pipeline no Harness que execute build e testes a cada mudança.
4. Fazer um deploy de demonstração na AWS e documentar como reproduzi-lo e remover os recursos.

Acompanhar, em uma simulação, quanto tempo leva para registrar e recuperar uma ocorrência. Usar o resultado para decidir se a próxima melhoria deve ser busca por referência ou acompanhamento de status.
