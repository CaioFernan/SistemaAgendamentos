# Sistema de Agendamentos para Barbearia

Aplicação web para agendar horários em uma barbearia, feita com C# e ASP.NET Core MVC.

É um projeto de estudo e portfólio. O objetivo é construir um sistema de ponta a ponta, passando por front-end, back-end e banco de dados.

> **Status: em desenvolvimento.** O fluxo principal de agendamento já funciona. Os dados ainda ficam em memória e são apagados quando a aplicação é encerrada.

## Funcionalidades

- Listagem dos serviços, com preço e duração
- Listagem dos barbeiros ativos
- Agendamento com escolha de serviço, barbeiro, data e horário
- Identificação do cliente pelo CPF: se já existe, o cadastro é reaproveitado; se não existe, é criado durante o agendamento
- Listagem dos agendamentos com os nomes do cliente, do serviço e do barbeiro

## Tecnologias

- C# e .NET 10
- ASP.NET Core MVC
- Razor Views e HTML
- LINQ
- Git e GitHub

## Como executar

Você precisa do [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) e do Git.

```bash
git clone https://github.com/CaioFernan/SistemaAgendamentos.git
cd SistemaAgendamentos
dotnet run
```

Depois, abra <http://localhost:5162> no navegador.

| Página | Endereço |
| --- | --- |
| Serviços | `/Servico` |
| Barbeiros | `/Barbeiro` |
| Novo agendamento | `/Agendamento/Create` |
| Lista de agendamentos | `/Agendamento` |

## Estrutura do projeto

```text
SistemaAgendamentos/
├── Controllers/   # Recebem as requisições e escolhem a resposta
├── Models/        # Agendamento, Barbeiro, Cliente e Servico
├── Views/         # Páginas exibidas no navegador
├── wwwroot/       # Arquivos estáticos (CSS e JavaScript)
└── Program.cs     # Configuração e inicialização da aplicação
```

## Próximos passos

- [ ] Validar os dados do formulário de agendamento
- [ ] Impedir dois agendamentos no mesmo horário com o mesmo barbeiro
- [ ] Criar a tela de clientes
- [ ] Salvar os dados em um banco SQL Server com Entity Framework Core
- [ ] Melhorar o visual das páginas

## Autor

Desenvolvido por **Caio** · [GitHub](https://github.com/CaioFernan)
