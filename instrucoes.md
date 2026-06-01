# Guia do Professor — Construindo a biblioteca LebenBank.Core

Este guia conduz a turma na construção **incremental** da biblioteca de classes `LebenBank.Core`, partindo do conceito mais simples (um Objeto de Valor imutável) até a arquitetura final, organizada por módulos e livre de exceções no domínio.

A ideia é **não entregar o código pronto**. A cada etapa introduzimos um conceito de Orientação a Objetos / Clean Code, o aluno implementa, e só então avançamos. Cada etapa fecha com um *checkpoint* verificável.

> Convenção do projeto: o domínio **não usa exceções para regras de negócio** — usa o padrão de **Notificações** (ver Etapa 3). As exceções ficam restritas aos Objetos de Valor, para garantir que um valor inválido nunca exista.

---

## Mapa do destino (estágio final)

```
LebenBank.Core/
├── Compartilhado/
│   ├── EntidadeBase.cs              (Id + Notificações)
│   ├── Excecoes/
│   │   └── DadosInvalidosException.cs
│   └── ObjetosDeValor/
│       ├── Cpf.cs   Cnpj.cs   Endereco.cs   Contato.cs
└── Modulos/
    ├── Clientes/Entidades/          Cliente, PessoaFisica, PessoaJuridica
    ├── Contas/
    │   ├── Entidades/               Conta, ContaCorrente, ContaPoupanca, ContaSalario
    │   └── ObjetosDeValor/          Transacao
    ├── Emprestimos/
    │   ├── Entidades/               Emprestimo, EmprestimoPessoal, EmprestimoConsignado
    │   └── ObjetosDeValor/          ParcelaEmprestimo, ResultadoEmprestimo
    └── Investimentos/
        ├── Entidades/               Investimento, CDB, Poupanca, TesouroDireto
        ├── Interfaces/              IRendavel, ITributavel
        └── ObjetosDeValor/          ResultadoInvestimento
```

A ordem de construção abaixo **não** segue a ordem das pastas — segue a ordem de dificuldade conceitual.

---

## Etapa 0 — Preparação do projeto

**Objetivo:** ter uma class library compilando e a estrutura de pastas por módulo.

**Conduza:**

1. Criar a solução e o projeto de biblioteca de classes (`LebenBank.Core`).
2. Habilitar `Nullable` e `ImplicitUsings` no `.csproj`.
3. Criar as pastas `Compartilhado` e `Modulos` (uma subpasta por módulo).

**Discussão:** por que organizar **por módulo/feature** e não por tipo técnico (uma pasta só de "Entidades" para tudo)? Coesão e baixo acoplamento.

**Checkpoint:** o projeto compila vazio.

---

## Etapa 1 — Objetos de Valor e imutabilidade

**Conceitos:** encapsulamento, imutabilidade, igualdade por valor (`record`), invariante garantida na construção.

**Conduza, nesta ordem:** `Cpf` → `Cnpj` → `Endereco` → `Contato`.

1. Começar pelo `Cpf`: um `record` com a propriedade `Numero` somente-leitura e validação **no construtor**.
2. Introduzir `DadosInvalidosException` (em `Compartilhado/Excecoes`): se o dado é inválido, o objeto **não pode existir** → lançamos exceção.
3. Implementar o dígito verificador como métodos `private static` (mostra que regra interna não vaza para fora).
4. Repetir o raciocínio para `Cnpj`, `Endereco` (UF, CEP) e `Contato` (telefone, e-mail com regex).

**Discussão:** por que um Objeto de Valor é imutável e comparado por valor (dois CPFs com o mesmo número são "iguais")? Por que validar no construtor em vez de depois?

**Pergunta para a turma:** se o CPF garante validade na construção, por que mais à frente as *Entidades* vão usar um caminho diferente (notificações)?

**Checkpoint:** criar um `Cpf` inválido lança `DadosInvalidosException`; dois `Cpf` iguais são considerados iguais.

---

## Etapa 2 — Primeira hierarquia: Cliente

**Conceitos:** abstração, herança, polimorfismo, composição.

**Conduza:**

1. Criar a classe **abstrata** `Cliente` com os atributos comuns (`Nome`, `Endereco`, `Contato`, `DataCadastro`). Repare na **composição** com os Objetos de Valor da Etapa 1.
2. Declarar membros **abstratos** `DocumentoIdentificacao` e `Tipo` — o contrato que cada filho preenche (polimorfismo).
3. Criar `PessoaFisica` (CPF + data de nascimento + `Idade`) e `PessoaJuridica` (CNPJ + data de fundação + `RazaoSocial`).

**Discussão:** por que `Cliente` é abstrata (não faz sentido instanciar "um cliente genérico")? Como `DocumentoIdentificacao` demonstra polimorfismo?

**Checkpoint:** uma lista `List<Cliente>` consegue tratar PF e PJ uniformemente, e cada uma devolve seu documento formatado.

> Neste ponto a validação de `Cliente` ainda pode estar lançando exceção. É proposital — vamos refatorar na próxima etapa.

---

## Etapa 3 — EntidadeBase e o padrão de Notificações

**Conceitos:** identidade de entidade (vs. valor), acúmulo de erros sem interromper o fluxo, "domínio sem exceções".

**Conduza:**

1. Criar `EntidadeBase` em `Compartilhado`:
   - `Id` atribuído automaticamente no construtor (`Guid.NewGuid()`), somente-leitura.
   - Lista interna de notificações, exposta como `IReadOnlyCollection<string>`.
   - `Valido => !Notificacoes.Any()`, `AdicionarNotificacao`, `LimparNotificacoes`, `ObterMensagemDeErros`.
2. Fazer `Cliente : EntidadeBase`.
3. **Refatorar** as validações de `Cliente`/`PessoaFisica`/`PessoaJuridica`: onde havia `throw`, passar a **registrar notificação** e seguir.

**Discussão (a mais importante do curso):**

- Por que uma **entidade** tem identidade (`Id`) e um **valor** não?
- Por que regra de negócio violada **não** deve ser exceção? (fluxo de controle, custo, coletar *vários* erros de uma vez para mostrar ao usuário).
- Por que os Objetos de Valor **continuam** com exceção? (a invariante deles é "nunca existir inválido"; já a entidade pode existir temporariamente inválida e ser corrigida).

**Checkpoint:** criar um cliente com nome vazio **não quebra** o programa — o objeto nasce com `Valido == false` e a notificação correspondente.

---

## Etapa 4 — Conta: comportamento rico e Template Method

**Conceitos:** encapsulamento forte, comportamento que protege invariantes, Template Method, polimorfismo de regra.

**Conduza:**

1. Criar o Objeto de Valor `Transacao` (com o `enum TipoTransacao`) — histórico imutável.
2. Criar a classe abstrata `Conta : EntidadeBase`:
   - `Saldo` com campo **privado**; só muda por `Depositar`, `Sacar`, `Transferir`.
   - Cada operação valida e, se a regra falha, **notifica e não executa** (não lança).
   - `ContaEstaAtiva()` como guarda que retorna `bool` + notificação.
   - `ValidarSaque(decimal)` **abstrato** → é o "passo variável" do Template Method.
3. Criar as três contas: `ContaCorrente` (cheque especial), `ContaPoupanca` (sem saldo negativo + `AplicarRendimento`), `ContaSalario` (limite de saques/mês).

**Discussão:** por que `Saldo` não tem `set` público? O que o Template Method (`Sacar` fixo, `ValidarSaque` polimórfico) evita de duplicação?

**Checkpoint:** sacar acima do limite **não** altera o saldo e gera notificação; transferir entre duas contas registra duas `Transacao` coerentes.

---

## Etapa 5 — Empréstimo: Template Method completo + DTOs de resultado

**Conceitos:** Template Method com gancho sobrescrevível, separação entre entidade e resultado (records DTO), polimorfismo de parâmetros (taxa).

**Conduza:**

1. Criar os records `ParcelaEmprestimo` e `ResultadoEmprestimo` (saída imutável da simulação).
2. Criar a abstrata `Emprestimo : EntidadeBase`:
   - `Simular(contas)` é o algoritmo fixo: valida → calcula taxa → monta plano (Price).
   - `ValidarElegibilidade` é **virtual** (regra base: ao menos uma conta ativa) e retorna `bool` + notificação.
   - `Simular` retorna `null` quando a entidade é inválida ou inelegível.
3. `EmprestimoPessoal` (só muda a taxa) e `EmprestimoConsignado` (sobrescreve `ValidarElegibilidade`: exige PF + conta salário).

**Discussão:** por que o resultado é um `record` separado e não propriedades mutáveis na entidade? Como `EmprestimoConsignado` estende a validação chamando `base` (reuso + extensão)?

**Checkpoint:** consignado para PJ retorna `null` e gera a notificação correta; pessoal para cliente elegível devolve um plano com parcelas somando o total.

---

## Etapa 6 — Investimento: interfaces segregadas (ISP)

**Conceitos:** Interface Segregation Principle, polimorfismo via interface, comportamento opcional.

**Conduza:**

1. Criar `IRendavel` (`CalcularRendimentoBruto`) e `ITributavel` (`CalcularImposto`).
2. Criar a abstrata `Investimento : EntidadeBase, IRendavel` com `Simular()` (Template Method): bruto → imposto → líquido, devolvendo `ResultadoInvestimento`.
3. `CalcularImposto` da base só cobra imposto **se** o tipo for `ITributavel` (caso contrário, isento).
4. Criar `CDB` e `TesouroDireto` (ambos `ITributavel`, tabela regressiva de IR) e `Poupanca` (**não** implementa `ITributavel` → isenta).

**Discussão:** por que separar "rende" de "é tributado" em duas interfaces, em vez de uma só? (a Poupança rende mas não é tributada). Como isso ilustra o "I" do SOLID?

**Checkpoint:** a simulação da Poupança tem imposto zero; a do CDB aplica a alíquota conforme o prazo.

---

## Etapa 7 — Revisão de Clean Code e fechamento

**Conceitos:** código autoexplicativo, consistência, SRP, OCP.

**Conduza uma revisão final com a turma:**

- **Comentários:** o código final **não tem comentários** — os nomes e a estrutura explicam a intenção. Discuta quando um comentário é sintoma de código pouco claro.
- **Consistência do padrão:** toda regra de negócio do domínio usa notificações; toda invariante de valor usa exceção. Procurem inconsistências.
- **SRP/OCP:** cada classe tem uma responsabilidade; novas contas/empréstimos/investimentos entram por **extensão** (nova subclasse), sem alterar a base.
- **Encapsulamento:** nenhum estado crítico (saldo, notificações, id) tem `set` público.

**Checkpoint final:** a turma consegue adicionar uma **nova modalidade** (ex.: `LCI` isenta de IR, ou `ContaDigital`) criando **apenas uma nova classe**, sem tocar nas bases.

---

## Sugestão de avaliação

Peça a cada aluno que implemente, do zero e em uma branch própria, **uma** nova subclasse em qualquer módulo, com testes manuais demonstrando:

1. um caso válido (operação ocorre),
2. um caso inválido (gera notificação, **sem** exceção),
3. e, se for Objeto de Valor, um caso que **lança** `DadosInvalidosException`.

Isso evidencia se o aluno entendeu a distinção central do projeto: **entidade notifica, valor recusa-se a existir.**
