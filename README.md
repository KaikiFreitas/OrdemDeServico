# Sistema de Ordem de Serviço – Console

Sistema de gestão de Ordens de Serviço desenvolvido em C# como aplicação de console, com operações de cadastro, edição, exclusão e listagem. Os dados são armazenados em memória durante a execução.

---

## Tecnologias utilizadas

- **Linguagem:** C# com .NET
- **Tipo:** Aplicação de Console
- **Armazenamento:** Dicionário em memória (`Dictionary<int, Ordem>`) usado para simular um banco de dados

---

## Pré-requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) instalado

---

## Como executar

### 1. Clone o repositório

```bash
git clone https://github.com/KaikiFreitas/OrdemDeServico.git
cd seu-repositorio
```

### 2. Execute o projeto

```bash
dotnet run
```

---

## Como usar

### Seleção de Setor

Ao iniciar, o sistema pede para selecionar o setor de trabalho:

```
1 - Contabilidade
2 - Fiscal
3 - Departamento Pessoal
4 - Legalização
5 - Administrativo
```

### Menu Principal

Após selecionar o setor, o menu principal é exibido:

```
1 - Criar Ordem
2 - Editar Ordem
3 - Listar Ordem
4 - Excluir Ordem
0 - Sair
```

### Criar Ordem

Preencha todos os campos solicitados. Campos obrigatórios:

- Responsável pela Execução
- Código da Empresa
- Nome do Contato
- Telefone ou Email (ao menos um)
- Tipo de Serviço
- Forma de Pagamento

Formatos esperados:

- **Datas:** `dd/MM/yyyy` — exemplo: `25/12/2025`
- **Valores:** número decimal — exemplo: `1500` ou `1500,50`

### Editar Ordem

O sistema lista as ordens cadastradas. Digite o ID da ordem que deseja editar e preencha os novos campos. Se a validação falhar, a ordem original é restaurada automaticamente.

### Listar Ordens

Exibe todas as ordens cadastradas com todos os campos.

### Excluir Ordem

Digite o ID da ordem. O sistema exibe os dados e pede confirmação antes de excluir.

---

## Estrutura do projeto

```
├── Program.cs                  # Ponto de entrada da aplicação
├── OrdemServicoModels.cs       # Modelo Ordem e Enum Setor
├── OrdemServicoService.cs      # Validações de dados
├── Operacoes.cs                # Operações no dicionário em memória
└── OrdemInterface.cs           # Menu e interface com o usuário
```

---

## Validações implementadas

- Campos obrigatórios não podem estar vazios
- Telefone deve ter ao menos 10 dígitos
- Email deve conter `@` e `.`
- Prazo de abertura não pode ser maior que o prazo de entrega
- Valor do serviço não pode ser negativo
- Valor do desconto não pode ser maior que o valor do serviço

---

## Observações

- Os dados são armazenados **apenas em memória** — ao encerrar o programa os dados são perdidos
- O ID é gerado automaticamente e incrementado a cada nova ordem cadastrada
- Digite `0` no menu principal para encerrar o programa
