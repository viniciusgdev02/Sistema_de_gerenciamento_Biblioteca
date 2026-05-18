# 📚 Sistema de Gerenciamento — Biblioteca SENAI

Sistema de gerenciamento de biblioteca desenvolvido em **C# (.NET 8)** com banco de dados **MySQL**, aplicando os pilares da Orientação a Objetos: **herança**, **polimorfismo** e **encapsulamento**.

---

## 📐 Diagrama de Classes

```
              ┌────────────────────────┐
              │       Pessoa           │  << abstract >>
              ├────────────────────────┤
              │ - _nome   : string     │
              │ - _cpf    : string     │
              │ - _email  : string     │
              ├────────────────────────┤
              │ + Id      : int        │
              │ + Nome    : string     │
              │ + Cpf     : string     │
              │ + Email   : string     │
              │ + ExibirInformacoes()* │  ← polimorfismo
              └──────────┬─────────────┘
                         │ herança
           ┌─────────────┴──────────────┐
           ▼                            ▼
┌─────────────────────┐    ┌──────────────────────────┐
│       Aluno         │    │       Funcionario         │
├─────────────────────┤    ├──────────────────────────┤
│ - _matricula:string │    │ - _cargo   : string      │
│ - _curso    :string │    │ - _salario : decimal     │
├─────────────────────┤    ├──────────────────────────┤
│ + ExibirInformacoes │    │ + ExibirInformacoes()     │
└─────────────────────┘    └──────────────────────────┘

┌─────────────────────────────┐
│         Livro               │
├─────────────────────────────┤
│ - _titulo     : string      │
│ - _autor      : string      │
│ - _isbn       : string      │
│ + Disponivel  : bool        │
└─────────────────────────────┘
```

---

## 🗂️ Estrutura do Projeto

```
SistemaGerenciamento/
├── Program.cs                     # Menu principal e fluxo de interação
├── SistemaGerenciamento.csproj    # Dependências do projeto
├── .env.example                   # Exemplo de variáveis de ambiente
├── .gitignore
│
├── models/
│   ├── Pessoa.cs                  # Classe base abstrata (herança + polimorfismo)
│   ├── Aluno.cs                   # Subclasse de Pessoa
│   ├── Funcionario.cs             # Subclasse de Pessoa
│   └── Livro.cs                   # Entidade independente
│
├── repositories/
│   ├── IRepository.cs             # Interface genérica de CRUD
│   ├── AlunoRepository.cs         # Acesso a dados de Alunos
│   ├── FuncionarioRepository.cs   # Acesso a dados de Funcionários
│   └── LivroRepository.cs         # Acesso a dados de Livros
│
├── config/
│   └── DatabaseConfig.cs          # Fábrica de conexões MySQL
│
└── database/
    └── schema.sql                 # DDL + dados de exemplo
```

---

## ⚙️ Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- MySQL 8.x (ou MariaDB)

---

## 🚀 Como rodar

### 1. Clone o repositório

```bash
git clone https://github.com/seu-usuario/sistema-gerenciamento.git
cd sistema-gerenciamento/SistemaGerenciamento
```

### 2. Configure as variáveis de ambiente

```bash
cp .env.example .env
# Edite o arquivo .env com suas credenciais MySQL
```

### 3. Crie o banco de dados

```bash
mysql -u root -p < database/schema.sql
```

### 4. Restaure os pacotes e execute

```bash
dotnet restore
dotnet run
```

---

## 🏛️ Conceitos de OO aplicados

| Pilar | Onde foi aplicado |
|---|---|
| **Encapsulamento** | Todos os atributos das classes são `private`, expostos via propriedades com validação no `set` |
| **Herança** | `Aluno` e `Funcionario` herdam de `Pessoa`, reaproveitando `Nome`, `Cpf` e `Email` |
| **Polimorfismo** | Ambas as subclasses sobrescrevem `ExibirInformacoes()`, retornando representações distintas |

---

## 🔒 Segurança

- Todas as queries usam **prepared statements** (`@parametro`) — sem concatenação de strings, sem SQL Injection.
- Credenciais ficam no `.env` local, **nunca no repositório**.

---

## 🌿 Convenção de commits Git

```
feat:  nova funcionalidade
fix:   correção de bug
docs:  mudanças na documentação
style: formatação sem mudança de lógica
refactor: refatoração sem nova funcionalidade
```

---

## 👥 Autores

- Integrante 1 — branch `feature/models`
- Integrante 2 — branch `feature/repositories`
