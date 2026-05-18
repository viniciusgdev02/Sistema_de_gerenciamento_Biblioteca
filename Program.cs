using SistemaGerenciamento.Models;
using SistemaGerenciamento.Repositories;

namespace SistemaGerenciamento;


/// /// Ponto de entrada do sistema. Contém o menu principal e os sub-menus
/// de cada entidade, delegando toda a persistência aos repositórios.

class Program
{
    private static readonly AlunoRepository      _alunoRepo      = new();
    private static readonly FuncionarioRepository _funcionarioRepo = new();
    private static readonly LivroRepository       _livroRepo       = new();

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "Sistema de Gerenciamento - Biblioteca";

        bool executando = true;
        while (executando)
        {
            ExibirMenuPrincipal();
            string opcao = Console.ReadLine()?.Trim() ?? "";

            switch (opcao)
            {
                case "1": MenuAlunos();       break;
                case "2": MenuFuncionarios(); break;
                case "3": MenuLivros();       break;
                case "0": executando = false; break;
                default:  MensagemOpcaoInvalida(); break;
            }
        }

        Console.WriteLine("\nSistema encerrado. Até logo!");
    }

    // ── Menus

    private static void ExibirMenuPrincipal()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════╗");
        Console.WriteLine("║   SISTEMA DE GERENCIAMENTO           ║");
        Console.WriteLine("║         Biblioteca SENAI             ║");
        Console.WriteLine("╠══════════════════════════════════════╣");
        Console.WriteLine("║  1. Gerenciar Alunos                 ║");
        Console.WriteLine("║  2. Gerenciar Funcionários           ║");
        Console.WriteLine("║  3. Gerenciar Livros                 ║");
        Console.WriteLine("║  0. Sair                             ║");
        Console.WriteLine("╚══════════════════════════════════════╝");
        Console.Write("Escolha uma opção: ");
    }

    // ── Menu Alunos

    private static void MenuAlunos()
    {
        bool voltar = false;
        while (!voltar)
        {
            Console.Clear();
            Console.WriteLine("=== GERENCIAR ALUNOS ===");
            Console.WriteLine("1. Listar todos");
            Console.WriteLine("2. Buscar por ID");
            Console.WriteLine("3. Cadastrar novo");
            Console.WriteLine("4. Atualizar");
            Console.WriteLine("5. Excluir");
            Console.WriteLine("0. Voltar");
            Console.Write("Opção: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": ListarAlunos();      break;
                case "2": BuscarAlunoPorId();  break;
                case "3": CadastrarAluno();    break;
                case "4": AtualizarAluno();    break;
                case "5": ExcluirAluno();      break;
                case "0": voltar = true;       break;
                default:  MensagemOpcaoInvalida(); break;
            }
        }
    }

    private static void ListarAlunos()
    {
        var alunos = _alunoRepo.BuscarTodos();
        Console.Clear();
        Console.WriteLine("=== LISTA DE ALUNOS ===\n");

        if (alunos.Count == 0)
            Console.WriteLine("Nenhum aluno cadastrado.");
        else
            alunos.ForEach(a => Console.WriteLine(a.ExibirInformacoes()));

        Pausar();
    }

    private static void BuscarAlunoPorId()
    {
        Console.Write("\nInforme o ID do aluno: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido."); Pausar(); return;
        }

        var aluno = _alunoRepo.BuscarPorId(id);
        Console.WriteLine(aluno is not null
            ? $"\n{aluno.ExibirInformacoes()}"
            : "\nAluno não encontrado.");
        Pausar();
    }

    private static void CadastrarAluno()
    {
        Console.Clear();
        Console.WriteLine("=== CADASTRAR ALUNO ===\n");
        try
        {
            Console.Write("Nome:       "); string nome       = Console.ReadLine()!;
            Console.Write("CPF:        "); string cpf        = Console.ReadLine()!;
            Console.Write("E-mail:     "); string email      = Console.ReadLine()!;
            Console.Write("Matrícula:  "); string matricula  = Console.ReadLine()!;
            Console.Write("Curso:      "); string curso      = Console.ReadLine()!;

            var aluno = new Aluno(nome, cpf, email, matricula, curso);
            _alunoRepo.Inserir(aluno);
            Console.WriteLine($"\n✔ Aluno cadastrado com ID {aluno.Id}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n✘ Erro: {ex.Message}");
        }
        Pausar();
    }

    private static void AtualizarAluno()
    {
        Console.Write("\nInforme o ID do aluno a atualizar: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { MensagemIdInvalido(); return; }

        var aluno = _alunoRepo.BuscarPorId(id);
        if (aluno is null) { Console.WriteLine("Aluno não encontrado."); Pausar(); return; }

        Console.WriteLine($"\nDados atuais: {aluno.ExibirInformacoes()}");
        Console.WriteLine("(Deixe em branco para manter o valor atual)\n");

        try
        {
            Console.Write($"Nome [{aluno.Nome}]: ");
            string? nome = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nome)) aluno.Nome = nome;

            Console.Write($"CPF [{aluno.Cpf}]: ");
            string? cpf = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(cpf)) aluno.Cpf = cpf;

            Console.Write($"E-mail [{aluno.Email}]: ");
            string? email = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(email)) aluno.Email = email;

            Console.Write($"Matrícula [{aluno.Matricula}]: ");
            string? matricula = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(matricula)) aluno.Matricula = matricula;

            Console.Write($"Curso [{aluno.Curso}]: ");
            string? curso = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(curso)) aluno.Curso = curso;

            _alunoRepo.Atualizar(aluno);
            Console.WriteLine("\n✔ Aluno atualizado com sucesso.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n✘ Erro: {ex.Message}");
        }
        Pausar();
    }

    private static void ExcluirAluno()
    {
        Console.Write("\nInforme o ID do aluno a excluir: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { MensagemIdInvalido(); return; }

        var aluno = _alunoRepo.BuscarPorId(id);
        if (aluno is null) { Console.WriteLine("Aluno não encontrado."); Pausar(); return; }

        Console.WriteLine($"\n{aluno.ExibirInformacoes()}");
        Console.Write("Confirmar exclusão? (s/N): ");
        if (Console.ReadLine()?.Trim().ToLower() == "s")
        {
            _alunoRepo.Deletar(id);
            Console.WriteLine("✔ Aluno excluído.");
        }
        else
        {
            Console.WriteLine("Operação cancelada.");
        }
        Pausar();
    }

    // ── Menu Funcionários 

    private static void MenuFuncionarios()
    {
        bool voltar = false;
        while (!voltar)
        {
            Console.Clear();
            Console.WriteLine("=== GERENCIAR FUNCIONÁRIOS ===");
            Console.WriteLine("1. Listar todos");
            Console.WriteLine("2. Buscar por ID");
            Console.WriteLine("3. Cadastrar novo");
            Console.WriteLine("4. Atualizar");
            Console.WriteLine("5. Excluir");
            Console.WriteLine("0. Voltar");
            Console.Write("Opção: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": ListarFuncionarios();      break;
                case "2": BuscarFuncionarioPorId();  break;
                case "3": CadastrarFuncionario();    break;
                case "4": AtualizarFuncionario();    break;
                case "5": ExcluirFuncionario();      break;
                case "0": voltar = true;             break;
                default:  MensagemOpcaoInvalida();   break;
            }
        }
    }

    private static void ListarFuncionarios()
    {
        var lista = _funcionarioRepo.BuscarTodos();
        Console.Clear();
        Console.WriteLine("=== LISTA DE FUNCIONÁRIOS ===\n");

        if (lista.Count == 0)
            Console.WriteLine("Nenhum funcionário cadastrado.");
        else
            lista.ForEach(f => Console.WriteLine(f.ExibirInformacoes()));

        Pausar();
    }

    private static void BuscarFuncionarioPorId()
    {
        Console.Write("\nInforme o ID do funcionário: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { MensagemIdInvalido(); return; }

        var func = _funcionarioRepo.BuscarPorId(id);
        Console.WriteLine(func is not null
            ? $"\n{func.ExibirInformacoes()}"
            : "\nFuncionário não encontrado.");
        Pausar();
    }

    private static void CadastrarFuncionario()
    {
        Console.Clear();
        Console.WriteLine("=== CADASTRAR FUNCIONÁRIO ===\n");
        try
        {
            Console.Write("Nome:     "); string nome  = Console.ReadLine()!;
            Console.Write("CPF:      "); string cpf   = Console.ReadLine()!;
            Console.Write("E-mail:   "); string email = Console.ReadLine()!;
            Console.Write("Cargo:    "); string cargo = Console.ReadLine()!;
            Console.Write("Salário:  R$ ");

            if (!decimal.TryParse(Console.ReadLine()?.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out decimal salario))
                throw new ArgumentException("Salário inválido.");

            var func = new Funcionario(nome, cpf, email, cargo, salario);
            _funcionarioRepo.Inserir(func);
            Console.WriteLine($"\n✔ Funcionário cadastrado com ID {func.Id}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n✘ Erro: {ex.Message}");
        }
        Pausar();
    }

    private static void AtualizarFuncionario()
    {
        Console.Write("\nInforme o ID do funcionário a atualizar: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { MensagemIdInvalido(); return; }

        var func = _funcionarioRepo.BuscarPorId(id);
        if (func is null) { Console.WriteLine("Funcionário não encontrado."); Pausar(); return; }

        Console.WriteLine($"\nDados atuais: {func.ExibirInformacoes()}");
        Console.WriteLine("(Deixe em branco para manter o valor atual)\n");

        try
        {
            Console.Write($"Nome [{func.Nome}]: ");
            string? nome = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nome)) func.Nome = nome;

            Console.Write($"CPF [{func.Cpf}]: ");
            string? cpf = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(cpf)) func.Cpf = cpf;

            Console.Write($"E-mail [{func.Email}]: ");
            string? email = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(email)) func.Email = email;

            Console.Write($"Cargo [{func.Cargo}]: ");
            string? cargo = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(cargo)) func.Cargo = cargo;

            Console.Write($"Salário [R$ {func.Salario:F2}]: R$ ");
            string? salStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(salStr))
            {
                if (!decimal.TryParse(salStr.Replace(',', '.'),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out decimal salario))
                    throw new ArgumentException("Salário inválido.");
                func.Salario = salario;
            }

            _funcionarioRepo.Atualizar(func);
            Console.WriteLine("\n✔ Funcionário atualizado com sucesso.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n✘ Erro: {ex.Message}");
        }
        Pausar();
    }

    private static void ExcluirFuncionario()
    {
        Console.Write("\nInforme o ID do funcionário a excluir: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { MensagemIdInvalido(); return; }

        var func = _funcionarioRepo.BuscarPorId(id);
        if (func is null) { Console.WriteLine("Funcionário não encontrado."); Pausar(); return; }

        Console.WriteLine($"\n{func.ExibirInformacoes()}");
        Console.Write("Confirmar exclusão? (s/N): ");
        if (Console.ReadLine()?.Trim().ToLower() == "s")
        {
            _funcionarioRepo.Deletar(id);
            Console.WriteLine("✔ Funcionário excluído.");
        }
        else
        {
            Console.WriteLine("Operação cancelada.");
        }
        Pausar();
    }

    // ── Menu Livros

    private static void MenuLivros()
    {
        bool voltar = false;
        while (!voltar)
        {
            Console.Clear();
            Console.WriteLine("=== GERENCIAR LIVROS ===");
            Console.WriteLine("1. Listar todos");
            Console.WriteLine("2. Buscar por ID");
            Console.WriteLine("3. Cadastrar novo");
            Console.WriteLine("4. Atualizar");
            Console.WriteLine("5. Excluir");
            Console.WriteLine("6. Emprestar / Devolver livro");
            Console.WriteLine("0. Voltar");
            Console.Write("Opção: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": ListarLivros();             break;
                case "2": BuscarLivroPorId();         break;
                case "3": CadastrarLivro();           break;
                case "4": AtualizarLivro();           break;
                case "5": ExcluirLivro();             break;
                case "6": AlterarDisponibilidade();   break;
                case "0": voltar = true;              break;
                default:  MensagemOpcaoInvalida();    break;
            }
        }
    }

    private static void ListarLivros()
    {
        var lista = _livroRepo.BuscarTodos();
        Console.Clear();
        Console.WriteLine("=== ACERVO DE LIVROS ===\n");

        if (lista.Count == 0)
            Console.WriteLine("Nenhum livro cadastrado.");
        else
            lista.ForEach(l => Console.WriteLine(l));

        Pausar();
    }

    private static void BuscarLivroPorId()
    {
        Console.Write("\nInforme o ID do livro: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { MensagemIdInvalido(); return; }

        var livro = _livroRepo.BuscarPorId(id);
        Console.WriteLine(livro is not null ? $"\n{livro}" : "\nLivro não encontrado.");
        Pausar();
    }

    private static void CadastrarLivro()
    {
        Console.Clear();
        Console.WriteLine("=== CADASTRAR LIVRO ===\n");
        try
        {
            Console.Write("Título: "); string titulo = Console.ReadLine()!;
            Console.Write("Autor:  "); string autor  = Console.ReadLine()!;
            Console.Write("ISBN:   "); string isbn   = Console.ReadLine()!;

            var livro = new Livro(titulo, autor, isbn);
            _livroRepo.Inserir(livro);
            Console.WriteLine($"\n✔ Livro cadastrado com ID {livro.Id}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n✘ Erro: {ex.Message}");
        }
        Pausar();
    }

    private static void AtualizarLivro()
    {
        Console.Write("\nInforme o ID do livro a atualizar: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { MensagemIdInvalido(); return; }

        var livro = _livroRepo.BuscarPorId(id);
        if (livro is null) { Console.WriteLine("Livro não encontrado."); Pausar(); return; }

        Console.WriteLine($"\nDados atuais: {livro}");
        Console.WriteLine("(Deixe em branco para manter o valor atual)\n");

        try
        {
            Console.Write($"Título [{livro.Titulo}]: ");
            string? titulo = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(titulo)) livro.Titulo = titulo;

            Console.Write($"Autor [{livro.Autor}]: ");
            string? autor = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(autor)) livro.Autor = autor;

            Console.Write($"ISBN [{livro.Isbn}]: ");
            string? isbn = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(isbn)) livro.Isbn = isbn;

            _livroRepo.Atualizar(livro);
            Console.WriteLine("\n✔ Livro atualizado com sucesso.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n✘ Erro: {ex.Message}");
        }
        Pausar();
    }

    private static void ExcluirLivro()
    {
        Console.Write("\nInforme o ID do livro a excluir: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { MensagemIdInvalido(); return; }

        var livro = _livroRepo.BuscarPorId(id);
        if (livro is null) { Console.WriteLine("Livro não encontrado."); Pausar(); return; }

        Console.WriteLine($"\n{livro}");
        Console.Write("Confirmar exclusão? (s/N): ");
        if (Console.ReadLine()?.Trim().ToLower() == "s")
        {
            _livroRepo.Deletar(id);
            Console.WriteLine("✔ Livro excluído.");
        }
        else
        {
            Console.WriteLine("Operação cancelada.");
        }
        Pausar();
    }

    private static void AlterarDisponibilidade()
    {
        Console.Write("\nInforme o ID do livro: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { MensagemIdInvalido(); return; }

        var livro = _livroRepo.BuscarPorId(id);
        if (livro is null) { Console.WriteLine("Livro não encontrado."); Pausar(); return; }

        Console.WriteLine($"\n{livro}");

        bool novoStatus = !livro.Disponivel;
        string acao = novoStatus ? "devolver" : "emprestar";

        Console.Write($"Deseja {acao} este livro? (s/N): ");
        if (Console.ReadLine()?.Trim().ToLower() == "s")
        {
            _livroRepo.AlterarDisponibilidade(id, novoStatus);
            Console.WriteLine($"✔ Livro marcado como {(novoStatus ? "disponível" : "emprestado")}.");
        }
        else
        {
            Console.WriteLine("Operação cancelada.");
        }
        Pausar();
    }

    // ── Utilitários

    private static void Pausar()
    {
        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey(intercept: true);
    }

    private static void MensagemOpcaoInvalida()
    {
        Console.WriteLine("Opção inválida. Tente novamente.");
        Pausar();
    }

    private static void MensagemIdInvalido()
    {
        Console.WriteLine("ID inválido. Digite um número inteiro.");
        Pausar();
    }
}
