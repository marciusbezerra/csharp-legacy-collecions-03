# C# Legacy Collections 03

Coleção de 5 projetos antigos em C# voltados a temas mais conceituais: cultura de thread, `async/await`, reprodução de video em WPF e exemplos de serviços com WCF. Em vez de produtos prontos, esta pasta guarda pequenos recortes técnicos de uma fase em que essas APIs ainda eram assunto relativamente novo para muita gente.

![Resumo dos projetos](./readme.png)

## Visão geral

| Projeto | Ano | Tipo | Destaques de época |
| --- | --- | --- | --- |
| `WcfServicos` | 2009 | WCF Service + cliente WinForms | Serviço de endereço por CEP com contrato, `DataContract` e consumo via `Service Reference` |
| `VideoComWPF` | 2010 | WPF / .NET 3.5 | Player simples com `MediaElement` e comandos de abrir, tocar, pausar e navegar |
| `WFCCriandoConsumindo` | 2012 | Console + WCF self-host | Criação e consumo de serviço com `ServiceHost` e contrato de cliente |
| `UsoAwait` | 2013 | WinForms / .NET 4.5 | Demonstra `async/await` com atualização de UI e execução paralela de tarefas |
| `UsingDefaultThreadCurrentCulture` | 2014 | Console / .NET 4.5.1 | Mostra o efeito de `DefaultThreadCurrentCulture` entre threads e tasks |

## Contexto

Se a coleção `02` parecia um laboratório de integrações e frameworks, a `03` parece um laboratório de plataforma .NET. Os exemplos daqui registram bem uma fase de transição: WCF ainda era padrão de comunicação em muitos cenários, WPF seguia como vitrine de desktop mais rico e `async/await` estava se consolidando como forma moderna de lidar com concorrência.

O interesse histórico esta justamente nesse recorte de aprendizado e adoção de recursos do framework.

## Projetos

### WcfServicos

- Nome para busca: `WcfServicos`, `BuscaEndereco`, `Endereçamento`
- Ano-base identificado: `2009`
- Pasta: `WcfServicos/`
- Solução dividida em serviço WCF hospedado em aplicação web e cliente WinForms que consome o endpoint.
- O contrato expõe `GetEnderecoByCep`, retornando um objeto `Endereco` com `DataContract` e `DataMember`.
- É um exemplo bem tipico de WCF do período: contrato explicito, `Service Reference` gerada automaticamente e troca de objetos serializados.

### VideoComWPF

- Nome para busca: `VideoComWPF`
- Ano-base identificado: `2010`
- Pasta: `VideoComWPF/`
- Player de video simples em WPF usando `MediaElement`.
- Permite abrir arquivo local e controlar reprodução com botoes de tocar, parar, avançar e retornar.
- Representa bem a fase em que WPF era visto como a alternativa mais moderna ao WinForms para interfaces desktop com recursos multimídia.

### WFCCriandoConsumindo

- Nome para busca: `WFCCriandoConsumindo`, `WFCServerExemplo`
- Ano-base identificado: `2012`
- Pasta: `WFCCriandoConsumindo/`
- Exemplo de serviço WCF self-hosted em console com `ServiceHost`.
- O serviço gerencia uma pequena lista em memoria de clientes, permitindo criar, buscar por nome e listar todos.
- É um bom retrato de experimento de comunicação entre aplicações sem depender de IIS, algo bastante comum em estudos de WCF.

### UsoAwait

- Nome para busca: `UsoAwait`
- Ano-base identificado: `2013`
- Pasta: `UsoAwait/`
- Exemplo WinForms que usa `async/await` para executar duas tarefas paralelas sem travar a interface.
- Cada tarefa atualiza uma `ProgressBar` por `BeginInvoke`, ilustrando um padrão muito comum na fase inicial de migração de código síncrono para assíncrono no desktop.
- O projeto mostra um momento histórico interessante: quando `async/await` ainda era novidade suficiente para merecer exemplos isolados.

### UsingDefaultThreadCurrentCulture

- Nome para busca: `UsingDefaultThreadCurrentCulture`
- Ano-base identificado: `2014`
- Pasta: `UsingDefaultThreadCurrentCulture/`
- Exemplo de console comparando `Thread.CurrentCulture` com `CultureInfo.DefaultThreadCurrentCulture`.
- O foco é mostrar a diferença entre afetar apenas a thread atual e propagar cultura para outras threads e tasks da aplicação.
- É um exemplo pequeno, mas tecnicamente util, porque trata de localização e formatação em cenários concorrentes.

## Observações de legado

- A coleção mistura WCF clássico, WPF, WinForms assíncrono e exemplos de console orientados a comportamento do runtime.
- Ha muito material gerado automaticamente pelo Visual Studio, como `Service Reference`, `wsdl`, `xsd` e configurações de host.
- Os arquivos `*.user` e `*.DotSettings.user` foram removidos desta coleção por serem apenas preferencias locais de IDE.

## Estrutura

```text
.
|-- UsingDefaultThreadCurrentCulture
|-- UsoAwait
|-- VideoComWPF
|-- WcfServicos
|-- WFCCriandoConsumindo
`-- readme.png
```

## Nota final

Esta coleção ajuda a contextualizar exemplos antigos de plataforma .NET que, isolados, pareceriam apenas testes soltos.
