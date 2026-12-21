# WheelsSystem 🚲

Sistema web de aluguel de bicicletas, feito em C# com ASP.NET Core Razor Pages e SQLite.

Os aluguéis e pagamentos são **simulados**: nenhuma cobrança real é feita.

![Página inicial com as bicicletas disponíveis](docs/images/home.png)

## Contexto acadêmico

Projeto individual desenvolvido no segundo semestre do curso de **Análise e Desenvolvimento de Sistemas** do **Instituto Infnet**, em 2026, para a disciplina **Projeto de Bloco - Desenvolvimento Back-end**.

## Funcionalidades

- **Catálogo:** lista de bicicletas com imagem, preço da diária e status.
- **Aluguel:** períodos de 1, 3, 7 ou 15 dias, com o valor total calculado na tela.
- **Controle de disponibilidade:** uma bicicleta alugada só pode ser alugada de novo depois da devolução.
- **Devolução:** resumo com o valor final e multa fixa de R$ 50,00 em caso de atraso.
- **Histórico:** todos os aluguéis, em andamento e concluídos.
- **Gerenciamento de bicicletas:** criar, listar, editar e excluir (CRUD).

| Aluguel | Devolução com atraso |
|---|---|
| ![Tela de aluguel](docs/images/aluguel.png) | ![Tela de devolução com multa](docs/images/devolucao.png) |

![Histórico de aluguéis](docs/images/historico.png)

## Tecnologias

- C# e .NET 9
- ASP.NET Core Razor Pages
- Entity Framework Core (com migrations)
- SQLite
- Bootstrap e JavaScript

## Como rodar

Pré-requisito: [SDK do .NET 9](https://dotnet.microsoft.com/download/dotnet/9.0).

```bash
git clone https://github.com/danknupp/WheelsSystem.git
cd WheelsSystem/WheelsSystem
dotnet run --launch-profile http
```

Depois, acesse <http://localhost:5172>. O banco de dados é criado na primeira execução, já com três bicicletas de exemplo.

## Estrutura

```
WheelsSystem/
├── Data/         # Contexto do Entity Framework
├── Migrations/   # Histórico do esquema do banco
├── Models/       # Entidades e regras de aluguel (SistemaAluguel)
├── Pages/        # Páginas Razor (catálogo, aluguel, devolução, histórico e CRUD)
└── wwwroot/      # CSS, JavaScript e imagens
```

## Limitações e próximos passos

- Não há login: qualquer visitante acessa o gerenciamento de bicicletas.
- Incluir testes automatizados para as regras de aluguel e multa.

## Créditos

Fotos das bicicletas: [Pexels](https://www.pexels.com).

## Autor

Daniel ([@danknupp](https://github.com/danknupp))
